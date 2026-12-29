using System.Data;

namespace HostelDesk.Data.Repositories;

public class ApprovalRepository(DbSession db)
{
    public int Insert(ActionType type, string refKey, string summary, string payload, int makerId) => db.Scalar<int>("""
        INSERT INTO PendingActions (ActionType, RefKey, Summary, Payload, MakerId) VALUES (@t, @k, @s, @p, @m);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """, ("@t", type), ("@k", refKey), ("@s", summary), ("@p", payload), ("@m", makerId));

    public PendingAction? Get(int actionId) => db.First("""
        SELECT a.*, u.FullName FROM PendingActions a WITH (UPDLOCK) JOIN Users u ON u.UserId = a.MakerId WHERE a.ActionId = @id
        """, r => new PendingAction
        {
            ActionId = r.Get<int>("ActionId"), ActionType = r.Get<ActionType>("ActionType"), RefKey = r.Get<string>("RefKey"),
            Summary = r.Get<string>("Summary"), Payload = r.Get<string>("Payload"), MakerId = r.Get<int>("MakerId"),
            MakerName = r.Get<string>("FullName"), CreatedAt = r.Get<DateTime>("CreatedAt"), Status = r.Get<string>("Status")
        }, ("@id", actionId));

    public bool HasPending(string refKey) =>
        db.Scalar<int>("SELECT COUNT(*) FROM PendingActions WHERE RefKey = @k AND Status = 'Pending'", ("@k", refKey)) > 0;

    public void SetStatus(int actionId, string status) =>
        db.Execute("UPDATE PendingActions SET Status = @s WHERE ActionId = @id AND Status = 'Pending'", ("@s", status), ("@id", actionId));

    public void AddHistory(PendingAction action, int checkerId, string decision, string? remarks) => db.Execute("""
        INSERT INTO ApprovalHistory (ActionId, MakerId, CheckerId, Decision, Remarks) VALUES (@a, @m, @c, @d, @r)
        """, ("@a", action.ActionId), ("@m", action.MakerId), ("@c", checkerId), ("@d", decision), ("@r", remarks));

    /// <summary>Everything still waiting. The service picks out what each role may decide.</summary>
    public DataTable PendingList() => db.Table("""
        SELECT a.ActionId, a.ActionType AS [Type], a.Summary AS Request, u.FullName AS [Requested By], a.CreatedAt AS [Requested At], a.MakerId
        FROM PendingActions a JOIN Users u ON u.UserId = a.MakerId
        WHERE a.Status = 'Pending' ORDER BY a.ActionId
        """);

    public DataTable RequestsOf(int makerId) => db.Table("""
        SELECT a.ActionId, a.CreatedAt AS [Requested At], a.Summary AS Request, a.Status, h.Remarks, c.FullName AS [Decided By]
        FROM PendingActions a
        LEFT JOIN ApprovalHistory h ON h.ActionId = a.ActionId
        LEFT JOIN Users c ON c.UserId = h.CheckerId
        WHERE a.MakerId = @m ORDER BY a.ActionId DESC
        """, ("@m", makerId));

    public DataTable History() => db.Table("""
        SELECT h.HistoryId, h.DecidedAt AS [Decided At], a.ActionType AS [Type], a.Summary AS Request, m.FullName AS Maker,
               c.FullName AS Checker, h.Decision, h.Remarks
        FROM ApprovalHistory h
        JOIN PendingActions a ON a.ActionId = h.ActionId
        JOIN Users m ON m.UserId = h.MakerId
        JOIN Users c ON c.UserId = h.CheckerId
        ORDER BY h.HistoryId DESC
        """);
}
