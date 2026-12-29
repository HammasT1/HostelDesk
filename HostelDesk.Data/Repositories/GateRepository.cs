using System.Data;

namespace HostelDesk.Data.Repositories;

public class GateRepository(DbSession db)
{
    private static GatePass Map(Row r) => new()
    {
        PassId = r.Get<int>("PassId"), StudentId = r.Get<int>("StudentId"), StudentName = r.Get<string>("Name"),
        PassType = r.Get<string>("PassType"), ExpectedReturn = r.Get<DateTime>("ExpectedReturn"),
        ExitTime = r.Get<DateTime?>("ExitTime"), ReturnTime = r.Get<DateTime?>("ReturnTime")
    };

    public GatePass? Get(int passId) => db.First("""
        SELECT p.*, s.Name FROM GatePasses p WITH (UPDLOCK) JOIN Students s ON s.StudentId = p.StudentId WHERE p.PassId = @id
        """, Map, ("@id", passId));

    /// <summary>True when the student is outside or holds a pass that can still be used.</summary>
    public bool HasOpenPass(int studentId, DateTime now) => db.Scalar<int>("""
        SELECT COUNT(*) FROM GatePasses
        WHERE StudentId = @s AND ReturnTime IS NULL AND (ExitTime IS NOT NULL OR ExpectedReturn > @now)
        """, ("@s", studentId), ("@now", now)) > 0;

    public bool IsOutside(int studentId) => db.Scalar<int>("""
        SELECT COUNT(*) FROM GatePasses WHERE StudentId = @s AND ExitTime IS NOT NULL AND ReturnTime IS NULL
        """, ("@s", studentId)) > 0;

    public void Insert(int studentId, string passType, string destination, DateTime expectedReturn, int createdBy) => db.Execute("""
        INSERT INTO GatePasses (StudentId, PassType, Destination, ExpectedReturn, CreatedBy) VALUES (@s, @t, @d, @e, @by)
        """, ("@s", studentId), ("@t", passType), ("@d", destination), ("@e", expectedReturn), ("@by", createdBy));

    /// <summary>Returns false if the exit was already logged: an entry is written once and never edited (FR-GP-06).</summary>
    public bool LogExit(int passId, DateTime time) => db.Execute(
        "UPDATE GatePasses SET ExitTime = @t WHERE PassId = @id AND ExitTime IS NULL", ("@t", time), ("@id", passId)) == 1;

    public bool LogReturn(int passId, DateTime time, bool isLate) => db.Execute("""
        UPDATE GatePasses SET ReturnTime = @t, IsLate = @late WHERE PassId = @id AND ExitTime IS NOT NULL AND ReturnTime IS NULL
        """, ("@t", time), ("@late", isLate), ("@id", passId)) == 1;

    public DataTable List(DateTime now) => db.Table("""
        SELECT p.PassId, s.RegNo AS [Reg No], s.Name, p.PassType AS Type, p.Destination,
               p.ExpectedReturn AS [Expected Return], p.ExitTime AS [Exit], p.ReturnTime AS [Return],
               CASE WHEN p.ReturnTime IS NOT NULL AND p.IsLate = 1 THEN 'Returned late'
                    WHEN p.ReturnTime IS NOT NULL THEN 'Returned'
                    WHEN p.ExitTime IS NOT NULL AND p.ExpectedReturn < @now THEN 'Overdue'
                    WHEN p.ExitTime IS NOT NULL THEN 'Outside'
                    WHEN p.ExpectedReturn <= @now THEN 'Expired'
                    ELSE 'Ready' END AS Status
        FROM GatePasses p JOIN Students s ON s.StudentId = p.StudentId
        ORDER BY p.PassId DESC
        """, ("@now", now));

    public DataTable ReadyToExit(DateTime now) => db.Table("""
        SELECT p.PassId, s.RegNo AS [Reg No], s.Name, p.PassType AS Type, p.Destination, p.ExpectedReturn AS [Expected Return]
        FROM GatePasses p JOIN Students s ON s.StudentId = p.StudentId
        WHERE p.ExitTime IS NULL AND p.ExpectedReturn > @now
        ORDER BY s.RegNo
        """, ("@now", now));

    public DataTable Outside(DateTime now) => db.Table("""
        SELECT p.PassId, s.RegNo AS [Reg No], s.Name, s.Phone, p.PassType AS Type, p.Destination,
               p.ExitTime AS [Exit], p.ExpectedReturn AS [Expected Return],
               CASE WHEN p.ExpectedReturn < @now THEN 'Overdue' ELSE 'On time' END AS Status
        FROM GatePasses p JOIN Students s ON s.StudentId = p.StudentId
        WHERE p.ExitTime IS NOT NULL AND p.ReturnTime IS NULL
        ORDER BY p.ExpectedReturn
        """, ("@now", now));

    /* ---------- fines ---------- */

    public Fine? GetFine(int fineId) => db.First("""
        SELECT f.*, s.Name FROM Fines f JOIN Students s ON s.StudentId = f.StudentId WHERE f.FineId = @id
        """, r => new Fine
        {
            FineId = r.Get<int>("FineId"), StudentId = r.Get<int>("StudentId"), StudentName = r.Get<string>("Name"),
            InvoiceId = r.Get<int>("InvoiceId"), Amount = r.Get<decimal>("Amount"), Reason = r.Get<string>("Reason"), Status = r.Get<string>("Status")
        }, ("@id", fineId));

    public DataTable FineList() => db.Table("""
        SELECT f.FineId, s.RegNo AS [Reg No], s.Name, f.Amount, f.Reason, f.Status,
               i.Status AS [Bill Status], f.CreatedAt AS [Imposed At]
        FROM Fines f JOIN Students s ON s.StudentId = f.StudentId JOIN Invoices i ON i.InvoiceId = f.InvoiceId
        ORDER BY f.FineId DESC
        """);

    public bool PassHasFine(int passId) =>
        db.Scalar<int>("SELECT COUNT(*) FROM Fines WHERE PassId = @p", ("@p", passId)) > 0;

    public void InsertFine(int studentId, int? passId, int invoiceId, decimal amount, string reason, int createdBy) => db.Execute("""
        INSERT INTO Fines (StudentId, PassId, InvoiceId, Amount, Reason, CreatedBy) VALUES (@s, @p, @i, @a, @r, @by)
        """, ("@s", studentId), ("@p", passId), ("@i", invoiceId), ("@a", amount), ("@r", reason), ("@by", createdBy));

    public void MarkWaived(int fineId) => db.Execute("UPDATE Fines SET Status = 'Waived' WHERE FineId = @id", ("@id", fineId));
}
