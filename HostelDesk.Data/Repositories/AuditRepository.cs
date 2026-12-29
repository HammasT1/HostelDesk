using System.Data;

namespace HostelDesk.Data.Repositories;

public class AuditRepository(DbSession db)
{
    public void Write(int? actorId, string action, string details) => db.Execute("""
        INSERT INTO AuditLog (ActorId, Action, Details) VALUES (@actor, @action, @details)
        """, ("@actor", actorId), ("@action", action), ("@details", details));

    public DataTable List() => db.Table("""
        SELECT a.AuditId, a.CreatedAt AS [When], COALESCE(u.Username, 'Public') AS Actor,
               a.Action, a.Details
        FROM AuditLog a LEFT JOIN Users u ON u.UserId = a.ActorId
        ORDER BY a.AuditId DESC
        """);
}
