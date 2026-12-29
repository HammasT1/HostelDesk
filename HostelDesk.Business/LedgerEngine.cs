namespace HostelDesk.Business;

public record NewShare(Payer Payer, decimal Amount, int? Days = null);

public record NewInvoice(string Type, BillingMonth Month, int? StudentId, int? RoomId, string Description,
                         decimal Total, string SplitMethod, DateTime IssuedOn, int CreatedBy, IReadOnlyList<NewShare> Shares);

/// <summary>
/// The ledger rules (Twist C). Every method works inside the caller's transaction, so an approval
/// and the ledger entries it causes are saved together or not at all (NFR-RE-01).
/// </summary>
internal static class LedgerEngine
{
    public static int CreateInvoice(UnitOfWork uow, NewInvoice invoice)
    {
        Rule.Check(invoice.Shares.Sum(s => s.Amount) == invoice.Total, "The shares do not add up to the bill total.");

        var id = uow.Ledger.InsertInvoice(invoice.Type, invoice.Month.Key, invoice.StudentId, invoice.RoomId, invoice.Description,
            invoice.Total, invoice.SplitMethod, invoice.IssuedOn, invoice.CreatedBy);
        foreach (var share in invoice.Shares)
            uow.Ledger.InsertShare(id, share.Payer, share.Days, share.Amount, invoice.CreatedBy);

        // FR-BL-07: advance credit is used on the next bill without anyone asking
        foreach (var payer in invoice.Shares.Select(s => s.Payer).Distinct())
            if (uow.Ledger.CreditOf(payer) > 0)
                Settle(uow, payer, invoice.CreatedBy);
        return id;
    }

    /// <summary>Divides one student's bill between student, guardian and sponsor by the percentages given.</summary>
    public static (string Method, List<NewShare> Shares) SplitByPayer(int studentId, decimal total, decimal student, decimal guardian, decimal sponsor)
    {
        // The student comes last and therefore takes the rounding difference
        var parts = new[] { (PayerType.Sponsor, sponsor), (PayerType.Guardian, guardian), (PayerType.Student, student) }
            .Where(p => p.Item2 != 0).ToList();
        var amounts = SplitCalculator.ByPercent(total, parts.Select(p => p.Item2).ToList());
        var shares = parts.Select((p, i) => new NewShare(new Payer(p.Item1, studentId), amounts[i])).ToList();
        return (shares.Count > 1 ? SplitMethods.ByPayer : SplitMethods.Single, shares);
    }

    public static int RecordPayment(UnitOfWork uow, Payer payer, decimal amount, string method, DateTime paidOn, int userId)
    {
        // The whole amount starts as "unapplied"; Settle then uses it on the oldest shares.
        // Whatever is still unapplied after that is the payer's advance credit.
        var id = uow.Ledger.InsertPayment("Payment", payer, amount, amount, method, paidOn, null, null, userId);
        Settle(uow, payer, userId);
        return id;
    }

    /// <summary>Uses the payer's unapplied money on their unpaid shares, oldest share first (BR-03, BR-04).</summary>
    public static void Settle(UnitOfWork uow, Payer payer, int userId)
    {
        var shares = new Queue<Share>(uow.Ledger.OpenShares(payer));
        foreach (var payment in uow.Ledger.UnappliedPayments(payer))
        {
            var left = payment.Unapplied;
            while (left > 0 && shares.TryPeek(out var share))
            {
                var part = Math.Min(left, share.Balance);
                uow.Ledger.AddAllocation(payment.PaymentId, share.ShareId, part, userId);
                share.Paid += part;
                left -= part;
                SaveShare(uow, share);
                if (share.Balance == 0) shares.Dequeue();
            }
            if (left != payment.Unapplied) uow.Ledger.SetUnapplied(payment.PaymentId, left);
        }
        uow.Ledger.RefreshCredit(payer, uow.Now());
    }

    /// <summary>Cancels a payment with an opposite entry. The original record stays (BR-09).</summary>
    public static void Reverse(UnitOfWork uow, Payment payment, string reason, int userId)
    {
        CheckReversible(uow, payment);
        var today = uow.Now().Date;
        var reversalId = uow.Ledger.InsertPayment("Reversal", payment.Payer, payment.Amount, 0, payment.Method, today,
            payment.PaymentId, reason, userId);

        foreach (var (shareId, amount) in uow.Ledger.AllocationsOf(payment.PaymentId))
        {
            uow.Ledger.AddAllocation(reversalId, shareId, amount, userId);
            var share = uow.Ledger.GetShare(shareId)!;
            share.Paid -= amount;
            SaveShare(uow, share);
        }
        uow.Ledger.SetUnapplied(payment.PaymentId, 0);
        Settle(uow, payment.Payer, userId);   // other credit of this payer may cover the reopened shares
    }

    public static void CheckReversible(UnitOfWork uow, Payment payment)
    {
        Rule.Check(payment.Kind == "Payment", "Only a payment can be reversed.");
        Rule.Check(!uow.Ledger.IsReversed(payment.PaymentId), "This payment has already been reversed.");
        var used = uow.Ledger.AllocationsOf(payment.PaymentId).Sum(a => a.Amount);
        Rule.Check(used + payment.Unapplied == payment.Amount,
            "Part of this payment was already refunded, so it can no longer be reversed.");
    }

    /// <summary>Pays advance credit back to the payer.</summary>
    public static void Refund(UnitOfWork uow, Payer payer, decimal amount, string method, string reason, int userId)
    {
        Rule.Check(amount <= uow.Ledger.CreditOf(payer), "The refund is larger than the payer's advance credit.");
        var left = amount;
        foreach (var payment in uow.Ledger.UnappliedPayments(payer))
        {
            if (left == 0) break;
            var part = Math.Min(left, payment.Unapplied);
            uow.Ledger.SetUnapplied(payment.PaymentId, payment.Unapplied - part);
            left -= part;
        }
        uow.Ledger.InsertPayment("Refund", payer, amount, 0, method, uow.Now().Date, null, reason, userId);
        uow.Ledger.RefreshCredit(payer, uow.Now());
    }

    public static void Discount(UnitOfWork uow, Share share, decimal amount)
    {
        Rule.Check(amount <= share.Balance, $"The discount is larger than the unpaid balance of Rs {share.Balance:N0}.");
        share.Discount += amount;
        SaveShare(uow, share);
    }

    /// <summary>Stores the share and works out its status and the invoice's status again (FR-BL-08).</summary>
    private static void SaveShare(UnitOfWork uow, Share share)
    {
        share.Status = share.Balance == 0 ? LedgerStatus.Settled
                     : share.Paid > 0 ? LedgerStatus.PartiallyPaid
                     : LedgerStatus.Unpaid;
        uow.Ledger.UpdateShare(share.ShareId, share.Paid, share.Discount, share.Status);

        var all = uow.Ledger.SharesOf(share.InvoiceId);
        uow.Ledger.SetInvoiceStatus(share.InvoiceId,
            all.All(s => s.Status == LedgerStatus.Settled) ? LedgerStatus.Settled
            : all.Any(s => s.Paid > 0 || s.Status == LedgerStatus.Settled) ? LedgerStatus.PartiallyPaid
            : LedgerStatus.Unpaid);
    }
}
