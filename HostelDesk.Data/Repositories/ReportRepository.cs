using System.Data;

namespace HostelDesk.Data.Repositories;

public record StatementEntry(DateTime Date, string Reference, string Description, PayerType Payer, decimal Charge, decimal Credit, string Status);

public class ReportRepository(DbSession db)
{
    /* ---------- dashboard ---------- */

    public (int Beds, int Occupied) Occupancy() => (
        db.Scalar<int>("SELECT ISNULL(SUM(Capacity), 0) FROM Rooms"),
        db.Scalar<int>("SELECT COUNT(*) FROM Allocations WHERE ToDate IS NULL"));

    public decimal TotalDues() => db.Scalar<decimal>("SELECT ISNULL(SUM(Amount - Discount - Paid), 0) FROM InvoiceShares");

    public int StudentsOutside() => db.Scalar<int>("SELECT COUNT(*) FROM GatePasses WHERE ExitTime IS NOT NULL AND ReturnTime IS NULL");

    public int OverdueReturns(DateTime now) => db.Scalar<int>("""
        SELECT COUNT(*) FROM GatePasses WHERE ExitTime IS NOT NULL AND ReturnTime IS NULL AND ExpectedReturn < @now
        """, ("@now", now));

    /* ---------- reports ---------- */

    /// <summary>Everything that ever changed a student's balance, oldest first.</summary>
    public List<StatementEntry> StatementEntries(int studentId, DateTime to) => db.List("""
        SELECT i.IssuedOn AS EntryDate, 1 AS Seq, sh.ShareId AS Id, i.InvoiceId AS DocNo, 'Invoice' AS Kind, i.Description, sh.PayerType,
               sh.Amount AS Charge, sh.Discount AS Credit, sh.Status
        FROM InvoiceShares sh JOIN Invoices i ON i.InvoiceId = sh.InvoiceId
        WHERE sh.PayerId = @s AND i.IssuedOn <= @to
        UNION ALL
        SELECT p.PaidOn, 2, p.PaymentId, p.PaymentId, p.Kind, p.Method, p.PayerType,
               CASE WHEN p.Kind = 'Payment' THEN 0 ELSE p.Amount END,
               CASE WHEN p.Kind = 'Payment' THEN p.Amount ELSE 0 END, ''
        FROM Payments p WHERE p.PayerId = @s AND p.PaidOn <= @to
        ORDER BY EntryDate, Seq, Id
        """, r =>
        {
            var kind = r.Get<string>("Kind");
            var number = r.Get<int>("DocNo");
            var discount = kind == "Invoice" ? r.Get<decimal>("Credit") : 0;
            return new StatementEntry(r.Get<DateTime>("EntryDate"),
                kind == "Invoice" ? $"INV-{number:D6}" : $"RCP-{number:D6}",
                kind == "Invoice" ? r.Get<string>("Description") + (discount > 0 ? $" (discount Rs {discount:N0})" : "")
                                  : $"{kind}, {r.Get<string>("Description")}",
                r.Get<PayerType>("PayerType"), r.Get<decimal>("Charge"), r.Get<decimal>("Credit"), r.Get<string>("Status"));
        }, ("@s", studentId), ("@to", to));

    public DataTable Defaulters(DateTime issuedBefore, DateTime today) => db.Table("""
        SELECT s.RegNo AS [Reg No], s.Name, r.RoomNo AS Room, s.Phone, MIN(i.IssuedOn) AS [Oldest Bill],
               DATEDIFF(DAY, MIN(i.IssuedOn), @today) AS [Days Old], SUM(sh.Amount - sh.Discount - sh.Paid) AS Due
        FROM InvoiceShares sh
        JOIN Invoices i ON i.InvoiceId = sh.InvoiceId
        JOIN Students s ON s.StudentId = sh.PayerId
        LEFT JOIN Allocations a ON a.StudentId = s.StudentId AND a.ToDate IS NULL
        LEFT JOIN Rooms r ON r.RoomId = a.RoomId
        WHERE sh.Status <> 'Settled'
        GROUP BY s.RegNo, s.Name, r.RoomNo, s.Phone
        HAVING MIN(i.IssuedOn) < @before
        ORDER BY MIN(i.IssuedOn)
        """, ("@before", issuedBefore), ("@today", today));

    public DataTable Collection(DateTime from, DateTime to, string? method) => db.Table("""
        SELECT p.PaidOn AS [Date], p.ReceiptNo AS Receipt, s.RegNo AS [Reg No], s.Name AS Student, p.PayerType AS Payer, p.Method, p.Kind,
               CASE WHEN p.Kind = 'Payment' THEN p.Amount ELSE -p.Amount END AS Amount
        FROM Payments p JOIN Students s ON s.StudentId = p.PayerId
        WHERE p.PaidOn BETWEEN @from AND @to AND (@m IS NULL OR p.Method = @m)
        ORDER BY p.PaidOn, p.PaymentId
        """, ("@from", from), ("@to", to), ("@m", method));

    public DataTable GateActivity(DateTime from, DateTime toExclusive) => db.Table("""
        SELECT p.CreatedAt AS [Issued], s.RegNo AS [Reg No], s.Name, p.PassType AS Type, p.Destination,
               p.ExpectedReturn AS [Expected Return], p.ExitTime AS [Exit], p.ReturnTime AS [Return],
               CASE WHEN p.IsLate = 1 THEN 'Yes' ELSE '' END AS Late
        FROM GatePasses p JOIN Students s ON s.StudentId = p.StudentId
        WHERE p.CreatedAt >= @from AND p.CreatedAt < @to
        ORDER BY p.CreatedAt
        """, ("@from", from), ("@to", toExclusive));
}
