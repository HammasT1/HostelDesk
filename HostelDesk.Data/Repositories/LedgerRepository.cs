using System.Data;

namespace HostelDesk.Data.Repositories;

public class LedgerRepository(DbSession db)
{
    /* ---------- invoices and shares ---------- */

    public int InsertInvoice(string type, string period, int? studentId, int? roomId, string description,
                             decimal total, string splitMethod, DateTime issuedOn, int createdBy) => db.Scalar<int>("""
        INSERT INTO Invoices (InvoiceType, Period, StudentId, RoomId, Description, Total, SplitMethod, IssuedOn, CreatedBy)
        VALUES (@type, @period, @s, @r, @desc, @total, @split, @on, @by);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """, ("@type", type), ("@period", period), ("@s", studentId), ("@r", roomId), ("@desc", description),
        ("@total", total), ("@split", splitMethod), ("@on", issuedOn), ("@by", createdBy));

    public void InsertShare(int invoiceId, Payer payer, int? days, decimal amount, int createdBy) => db.Execute("""
        INSERT INTO InvoiceShares (InvoiceId, PayerType, PayerId, Days, Amount, CreatedBy) VALUES (@i, @t, @p, @d, @a, @by)
        """, ("@i", invoiceId), ("@t", payer.Type), ("@p", payer.StudentId), ("@d", days), ("@a", amount), ("@by", createdBy));

    /// <summary>Student ids already billed for this type and month.</summary>
    public HashSet<int> BilledStudents(string type, string period) => [.. db.List(
        "SELECT StudentId FROM Invoices WHERE InvoiceType = @t AND Period = @p AND StudentId IS NOT NULL",
        r => r.Get<int>("StudentId"), ("@t", type), ("@p", period))];

    public bool RoomBilled(int roomId, string period) => db.Scalar<int>("""
        SELECT COUNT(*) FROM Invoices WHERE InvoiceType = 'Electricity' AND RoomId = @r AND Period = @p
        """, ("@r", roomId), ("@p", period)) > 0;

    /// <summary>Latest month with a mess invoice, as yyyy-MM.</summary>
    public string? LastMessPeriod() => db.Scalar<string?>("SELECT MAX(Period) FROM Invoices WHERE InvoiceType = 'Mess'");

    private const string ShareSelect = """
        SELECT sh.ShareId, sh.InvoiceId, i.InvoiceType, i.Description, sh.PayerType, sh.PayerId,
               sh.Amount, sh.Discount, sh.Paid, sh.Status
        FROM InvoiceShares sh WITH (UPDLOCK) JOIN Invoices i ON i.InvoiceId = sh.InvoiceId
        """;

    private static Share MapShare(Row r) => new()
    {
        ShareId = r.Get<int>("ShareId"), InvoiceId = r.Get<int>("InvoiceId"), InvoiceType = r.Get<string>("InvoiceType"),
        Description = r.Get<string>("Description"), PayerType = r.Get<PayerType>("PayerType"), PayerId = r.Get<int>("PayerId"),
        Amount = r.Get<decimal>("Amount"), Discount = r.Get<decimal>("Discount"), Paid = r.Get<decimal>("Paid"), Status = r.Get<string>("Status")
    };

    public Share? GetShare(int shareId) => db.First(ShareSelect + " WHERE sh.ShareId = @id", MapShare, ("@id", shareId));

    public List<Share> SharesOf(int invoiceId) =>
        db.List(ShareSelect + " WHERE sh.InvoiceId = @id ORDER BY sh.ShareId", MapShare, ("@id", invoiceId));

    /// <summary>The payer's shares that still owe money, oldest invoice first (BR-03).</summary>
    public List<Share> OpenShares(Payer payer) => db.List(ShareSelect + """
         WHERE sh.PayerType = @t AND sh.PayerId = @p AND sh.Status <> 'Settled'
        ORDER BY i.IssuedOn, sh.ShareId
        """, MapShare, ("@t", payer.Type), ("@p", payer.StudentId));

    public void UpdateShare(int shareId, decimal paid, decimal discount, string status) => db.Execute("""
        UPDATE InvoiceShares SET Paid = @paid, Discount = @disc, Status = @st WHERE ShareId = @id
        """, ("@paid", paid), ("@disc", discount), ("@st", status), ("@id", shareId));

    public void SetInvoiceStatus(int invoiceId, string status) =>
        db.Execute("UPDATE Invoices SET Status = @st WHERE InvoiceId = @id", ("@st", status), ("@id", invoiceId));

    public DataTable InvoiceList() => db.Table("""
        SELECT i.InvoiceId AS [Invoice], i.IssuedOn AS [Issued], i.InvoiceType AS Type, i.Period, i.Description,
               i.Total, SUM(sh.Discount) AS Discount, SUM(sh.Paid) AS Paid,
               i.Total - SUM(sh.Discount) - SUM(sh.Paid) AS Balance, i.SplitMethod AS Split, i.Status
        FROM Invoices i JOIN InvoiceShares sh ON sh.InvoiceId = i.InvoiceId
        GROUP BY i.InvoiceId, i.IssuedOn, i.InvoiceType, i.Period, i.Description, i.Total, i.SplitMethod, i.Status
        ORDER BY i.InvoiceId DESC
        """);

    private const string ShareColumns = """
        SELECT sh.ShareId, sh.InvoiceId AS [Invoice], i.IssuedOn AS [Issued], i.Description, s.Name AS Student, sh.PayerType AS Payer,
               sh.Days, sh.Amount, sh.Discount, sh.Paid, sh.Amount - sh.Discount - sh.Paid AS Balance, sh.Status
        FROM InvoiceShares sh
        JOIN Invoices i ON i.InvoiceId = sh.InvoiceId
        JOIN Students s ON s.StudentId = sh.PayerId
        """;

    public DataTable ShareList(int invoiceId) =>
        db.Table(ShareColumns + " WHERE sh.InvoiceId = @id ORDER BY sh.ShareId", ("@id", invoiceId));

    public DataTable OpenShareList(Payer payer) => db.Table(ShareColumns + """
         WHERE sh.PayerType = @t AND sh.PayerId = @p AND sh.Status <> 'Settled' ORDER BY i.IssuedOn, sh.ShareId
        """, ("@t", payer.Type), ("@p", payer.StudentId));

    /// <summary>Everything still owed for a student, whoever has to pay it.</summary>
    public decimal DuesOf(int studentId) => db.Scalar<decimal>("""
        SELECT ISNULL(SUM(Amount - Discount - Paid), 0) FROM InvoiceShares WHERE PayerId = @s
        """, ("@s", studentId));

    /* ---------- payments ---------- */

    private static Payment MapPayment(Row r) => new()
    {
        PaymentId = r.Get<int>("PaymentId"), Kind = r.Get<string>("Kind"), PayerType = r.Get<PayerType>("PayerType"),
        PayerId = r.Get<int>("PayerId"), Amount = r.Get<decimal>("Amount"), Unapplied = r.Get<decimal>("Unapplied"),
        Method = r.Get<string>("Method"), PaidOn = r.Get<DateTime>("PaidOn"), ReceiptNo = r.Get<string>("ReceiptNo"),
        ReversesPaymentId = r.Get<int?>("ReversesPaymentId"), Remarks = r.Get<string?>("Remarks")
    };

    public int InsertPayment(string kind, Payer payer, decimal amount, decimal unapplied, string method, DateTime paidOn,
                             int? reverses, string? remarks, int createdBy)
    {
        // The table lock makes receipt numbers run in order even with several accountants
        var next = db.Scalar<int>("SELECT ISNULL(MAX(PaymentId), 0) + 1 FROM Payments WITH (TABLOCKX, HOLDLOCK)");
        return db.Scalar<int>("""
            INSERT INTO Payments (Kind, PayerType, PayerId, Amount, Unapplied, Method, PaidOn, ReceiptNo, ReversesPaymentId, Remarks, CreatedBy)
            VALUES (@kind, @t, @p, @amount, @unapplied, @method, @on, @receipt, @rev, @remarks, @by);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """, ("@kind", kind), ("@t", payer.Type), ("@p", payer.StudentId), ("@amount", amount), ("@unapplied", unapplied),
            ("@method", method), ("@on", paidOn), ("@receipt", $"RCP-{next:D6}"), ("@rev", reverses), ("@remarks", remarks), ("@by", createdBy));
    }

    public Payment? GetPayment(int id) =>
        db.First("SELECT * FROM Payments WHERE PaymentId = @id", MapPayment, ("@id", id));

    /// <summary>Payments with money left over, oldest first. Together they are the payer's advance credit.</summary>
    public List<Payment> UnappliedPayments(Payer payer) => db.List("""
        SELECT * FROM Payments WITH (UPDLOCK) WHERE PayerType = @t AND PayerId = @p AND Unapplied > 0 ORDER BY PaymentId
        """, MapPayment, ("@t", payer.Type), ("@p", payer.StudentId));

    public void SetUnapplied(int paymentId, decimal unapplied) =>
        db.Execute("UPDATE Payments SET Unapplied = @u WHERE PaymentId = @id", ("@u", unapplied), ("@id", paymentId));

    public bool IsReversed(int paymentId) =>
        db.Scalar<int>("SELECT COUNT(*) FROM Payments WHERE ReversesPaymentId = @id", ("@id", paymentId)) > 0;

    public void AddAllocation(int paymentId, int shareId, decimal amount, int createdBy) => db.Execute("""
        INSERT INTO PaymentAllocations (PaymentId, ShareId, Amount, CreatedBy) VALUES (@p, @s, @a, @by)
        """, ("@p", paymentId), ("@s", shareId), ("@a", amount), ("@by", createdBy));

    /// <summary>How a payment was used: amount per share.</summary>
    public List<(int ShareId, decimal Amount)> AllocationsOf(int paymentId) => db.List("""
        SELECT ShareId, SUM(Amount) AS Amount FROM PaymentAllocations WHERE PaymentId = @id GROUP BY ShareId ORDER BY ShareId
        """, r => (r.Get<int>("ShareId"), r.Get<decimal>("Amount")), ("@id", paymentId));

    public DataTable ReceiptLines(int paymentId) => db.Table("""
        SELECT i.InvoiceId AS [Invoice], i.Description, SUM(pa.Amount) AS Amount
        FROM PaymentAllocations pa
        JOIN InvoiceShares sh ON sh.ShareId = pa.ShareId
        JOIN Invoices i ON i.InvoiceId = sh.InvoiceId
        WHERE pa.PaymentId = @id GROUP BY i.InvoiceId, i.Description ORDER BY i.InvoiceId
        """, ("@id", paymentId));

    public DataTable PaymentList() => db.Table("""
        SELECT p.PaymentId, p.ReceiptNo AS [Receipt], p.PaidOn AS [Date], p.Kind, s.RegNo AS [Reg No], s.Name AS Student,
               p.PayerType AS Payer, p.Amount, p.Unapplied AS [Held as Credit], p.Method,
               CASE WHEN r.PaymentId IS NOT NULL THEN 'Reversed' ELSE '' END AS Note, u.FullName AS [Recorded By]
        FROM Payments p
        JOIN Students s ON s.StudentId = p.PayerId
        JOIN Users u ON u.UserId = p.CreatedBy
        LEFT JOIN Payments r ON r.ReversesPaymentId = p.PaymentId
        ORDER BY p.PaymentId DESC
        """);

    /* ---------- advance credit ---------- */

    public decimal CreditOf(Payer payer) => db.Scalar<decimal>("""
        SELECT ISNULL(SUM(Balance), 0) FROM StudentCredit WHERE PayerType = @t AND PayerId = @p
        """, ("@t", payer.Type), ("@p", payer.StudentId));

    /// <summary>Writes the payer's credit balance again from the payments themselves, so the two can never differ.</summary>
    public void RefreshCredit(Payer payer, DateTime now)
    {
        var balance = db.Scalar<decimal>("SELECT ISNULL(SUM(Unapplied), 0) FROM Payments WHERE PayerType = @t AND PayerId = @p",
            ("@t", payer.Type), ("@p", payer.StudentId));
        var args = new (string, object?)[] { ("@t", payer.Type), ("@p", payer.StudentId), ("@b", balance), ("@now", now) };
        if (db.Execute("UPDATE StudentCredit SET Balance = @b, UpdatedAt = @now WHERE PayerType = @t AND PayerId = @p", args) == 0)
            db.Execute("INSERT INTO StudentCredit (PayerType, PayerId, Balance, UpdatedAt) VALUES (@t, @p, @b, @now)", args);
    }
}
