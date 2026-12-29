namespace HostelDesk.Business;

public record PayerAccount(DataTable OpenShares, decimal TotalDue, decimal Credit);

public record Receipt(string ReceiptNo, string Kind, DateTime PaidOn, string Student, string Payer, string Method, decimal Amount, decimal HeldAsCredit, DataTable Lines);

/// <summary>One line of a split before it is saved, so the accountant can check it first.</summary>
public record SharePreview(string Name, int Days, decimal Amount);

/// <summary>Bills, splits, payments and balances (Twist C). The rules themselves are in LedgerEngine.</summary>
public class LedgerService(Database db, Session session, ApprovalService approvals)
{
    public static readonly string[] PaymentMethods = ["Cash", "Bank Transfer", "Cheque"];

    /* ---------- invoices ---------- */

    public DataTable InvoiceList()
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        return uow.Ledger.InvoiceList();
    }

    public DataTable ShareList(int invoiceId)
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        return uow.Ledger.ShareList(invoiceId);
    }

    /// <summary>Shows how a room bill would be divided without saving anything.</summary>
    public List<SharePreview> PreviewRoomBill(int roomId, BillingMonth month, decimal total, bool proRata)
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        return SplitRoom(uow, roomId, month, total, proRata).Select(x => new SharePreview(x.Name, x.Days, x.Amount)).ToList();
    }

    public int CreateRoomBill(int roomId, BillingMonth month, decimal total, bool proRata)
    {
        session.Require(Role.Accountant);
        using var uow = db.Begin();
        var today = uow.Now().Date;
        var room = Rule.Found(uow.Rooms.Get(roomId), "The room");
        Rule.Check(month.LastDay < today, "A room bill can be split only after the month has ended.");
        Rule.Check(!uow.Ledger.RoomBilled(roomId, month.Key), $"Room {room.RoomNo} already has an electricity bill for {month.Label}.");

        var shares = SplitRoom(uow, roomId, month, total, proRata)
            .Select(x => new NewShare(new Payer(PayerType.Student, x.StudentId), x.Amount, x.Days)).ToList();
        var id = LedgerEngine.CreateInvoice(uow, new NewInvoice("Electricity", month, null, roomId,
            $"Electricity {room.RoomNo}, {month.Label}", total, proRata ? SplitMethods.ProRata : SplitMethods.Equal, today, session.UserId, shares));
        uow.Commit();
        return id;
    }

    /// <summary>Everyone who lived in the room that month, with the days stayed read from the allocation history (FR-BL-03).</summary>
    private static List<(int StudentId, string Name, int Days, decimal Amount)> SplitRoom(UnitOfWork uow, int roomId, BillingMonth month, decimal total, bool proRata)
    {
        var residents = uow.Allocations.Overlapping(month.FirstDay, month.LastDay, roomId)
            .GroupBy(a => (a.StudentId, a.StudentName))
            .Select(g => (g.Key.StudentId, g.Key.StudentName,
                          Days: g.Sum(a => SplitCalculator.DaysStayed(a.FromDate, a.ToDate, month.FirstDay, month.LastDay))))
            .ToList();
        Rule.Check(residents.Count > 0, $"Nobody lived in this room in {month.Label}.");

        var amounts = proRata ? SplitCalculator.ByDays(total, residents.Select(r => r.Days).ToList())
                              : SplitCalculator.Equal(total, residents.Count);
        return residents.Select((r, i) => (r.StudentId, r.StudentName, r.Days, amounts[i])).ToList();
    }

    /// <summary>A bill for one student, divided between student, guardian and sponsor (FR-BL-04).</summary>
    public int CreateStudentBill(int studentId, string type, BillingMonth month, string description, decimal total,
                                 decimal studentPct, decimal guardianPct, decimal sponsorPct)
    {
        session.Require(Role.Accountant);
        Rule.Check(type is "Rent" or "Electricity", "Mess bills come from attendance and fines from an approved request.");
        description = Rule.Text(description, "Description", 200);
        Rule.Money(total, "The bill total");
        Rule.Check(studentPct >= 0 && guardianPct >= 0 && sponsorPct >= 0, "A percentage cannot be negative.");

        using var uow = db.Begin();
        var student = Rule.Found(uow.Students.Get(studentId), "The student");
        Rule.Check(sponsorPct == 0 || student.SponsorName is not null, "This student has no sponsor.");
        Rule.Check(type != "Rent" || !uow.Ledger.BilledStudents("Rent", month.Key).Contains(studentId),
            $"{student.Name} already has a rent bill for {month.Label}.");
        var (method, shares) = LedgerEngine.SplitByPayer(studentId, total, studentPct, guardianPct, sponsorPct);
        var id = LedgerEngine.CreateInvoice(uow, new NewInvoice(type, month, studentId, null, description, total, method,
            uow.Now().Date, session.UserId, shares));
        uow.Commit();
        return id;
    }

    /// <summary>
    /// Rent for every resident of a month. A student who stayed only part of the month, or changed
    /// rooms, pays each room's rent for the days spent in it.
    /// </summary>
    public BillingResult GenerateRent(BillingMonth month)
    {
        session.Require(Role.Accountant);
        using var uow = db.Begin();
        var today = uow.Now().Date;
        Rule.Check(month.FirstDay <= today, "Rent for a future month cannot be generated yet.");

        var billed = uow.Ledger.BilledStudents("Rent", month.Key);
        var students = uow.Students.All().ToDictionary(s => s.StudentId);
        int created = 0, skipped = 0, nothing = 0;
        decimal sum = 0;
        foreach (var stays in uow.Allocations.Overlapping(month.FirstDay, month.LastDay).GroupBy(a => a.StudentId))
        {
            if (billed.Contains(stays.Key)) { skipped++; continue; }
            var student = students[stays.Key];
            var rent = Math.Round(stays.Sum(a => a.MonthlyRent
                * SplitCalculator.DaysStayed(a.FromDate, a.ToDate, month.FirstDay, month.LastDay) / month.Days), 0, MidpointRounding.AwayFromZero);
            if (rent <= 0) { nothing++; continue; }
            var (method, shares) = LedgerEngine.SplitByPayer(student.StudentId, rent, student.StudentPct, student.GuardianPct, student.SponsorPct);
            LedgerEngine.CreateInvoice(uow, new NewInvoice("Rent", month, student.StudentId, null,
                $"Room rent {string.Join(" and ", stays.Select(a => a.RoomNo).Distinct())}, {month.Label}", rent, method, today, session.UserId, shares));
            created++;
            sum += rent;
        }
        uow.Commit();
        return new BillingResult(created, sum, skipped, nothing);
    }

    public int RequestDiscount(int shareId, decimal amount, string reason)
    {
        session.Require(Role.Accountant);
        Share share;
        Student student;
        using (var uow = db.Read())
        {
            share = Rule.Found(uow.Ledger.GetShare(shareId), "The share");
            student = uow.Students.Get(share.PayerId)!;
        }
        return approvals.Submit(ActionType.BillDiscount, $"share:{shareId}",
            $"Discount of Rs {amount:N0} on INV-{share.InvoiceId:D6} for {student.Name} ({share.PayerType})",
            new DiscountRequest(shareId, amount, reason.Trim()));
    }

    /* ---------- payments ---------- */

    public DataTable PaymentList()
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        return uow.Ledger.PaymentList();
    }

    public PayerAccount Account(Payer payer)
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        var open = uow.Ledger.OpenShareList(payer);
        return new PayerAccount(open, uow.Ledger.OpenShares(payer).Sum(s => s.Balance), uow.Ledger.CreditOf(payer));
    }

    /// <summary>Records a payment, uses it on the oldest shares and keeps any rest as credit. Returns the payment id.</summary>
    public int RecordPayment(Payer payer, decimal amount, string method, DateTime paidOn)
    {
        session.Require(Role.Accountant);
        Rule.Money(amount);
        Rule.Check(PaymentMethods.Contains(method), "Choose a payment method.");
        using var uow = db.Begin();
        var student = Rule.Found(uow.Students.Get(payer.StudentId), "The student");
        Rule.Check(payer.Type != PayerType.Sponsor || student.SponsorName is not null, "This student has no sponsor.");
        Rule.Check(paidOn.Date <= uow.Now().Date, "The payment date cannot be in the future.");
        var id = LedgerEngine.RecordPayment(uow, payer, amount, method, paidOn.Date, session.UserId);
        uow.Commit();
        return id;
    }

    public Receipt GetReceipt(int paymentId)
    {
        session.Require(Role.Accountant);
        using var uow = db.Read();
        var p = Rule.Found(uow.Ledger.GetPayment(paymentId), "The payment");
        var s = uow.Students.Get(p.PayerId)!;
        var payer = p.PayerType switch
        {
            PayerType.Guardian => $"{s.GuardianName} (guardian)",
            PayerType.Sponsor => $"{s.SponsorName} (sponsor)",
            _ => $"{s.Name} (student)"
        };
        return new Receipt(p.ReceiptNo, p.Kind, p.PaidOn, s.Display, payer, p.Method, p.Amount, p.Unapplied, uow.Ledger.ReceiptLines(paymentId));
    }

    public int RequestReversal(int paymentId, string reason)
    {
        session.Require(Role.Accountant);
        Payment payment;
        using (var uow = db.Read()) payment = Rule.Found(uow.Ledger.GetPayment(paymentId), "The payment");
        return approvals.Submit(ActionType.PaymentReversal, $"payment:{paymentId}",
            $"Reverse payment {payment.ReceiptNo} of Rs {payment.Amount:N0}", new ReversalRequest(paymentId, reason.Trim()));
    }

    public int RequestRefund(Payer payer, decimal amount, string method, string reason)
    {
        session.Require(Role.Accountant);
        Student student;
        using (var uow = db.Read()) student = Rule.Found(uow.Students.Get(payer.StudentId), "The student");
        return approvals.Submit(ActionType.CreditRefund, $"refund:{payer.Type}:{payer.StudentId}",
            $"Refund Rs {amount:N0} of advance credit to {student.Name} ({payer.Type})",
            new RefundRequest(payer.Type, payer.StudentId, amount, method, reason.Trim()));
    }
}
