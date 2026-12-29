using System.Data;

namespace HostelDesk.Business;

public sealed class AuditService(Database db, Session session)
{
    public DataTable List()
    {
        session.Require(Role.Admin);
        using var uow = db.Read();
        return uow.Audit.List();
    }
}
