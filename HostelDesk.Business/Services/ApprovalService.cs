namespace HostelDesk.Business;

public record ActionDetails(PendingAction Action, IReadOnlyList<string> Lines, bool IsOwnRequest);

/// <summary>
/// Maker-checker engine (Twist A). A request changes nothing until a different user with the
/// right role approves it; the change, the status and the history are then saved in one transaction.
/// </summary>
public class ApprovalService(Database db, Session session)
{
    private static readonly Dictionary<ActionType, IActionHandler> Handlers = new IActionHandler[]
    {
        new AllocateHandler(), new TransferHandler(), new VacateHandler(), new OvernightHandler(),
        new FineHandler(), new WaiveFineHandler(), new DiscountHandler(), new ReversalHandler(),
        new RefundHandler(), new RateHandler()
    }.ToDictionary(h => h.Type);

    /// <summary>Lets a unit test break an approval halfway to prove that everything rolls back.</summary>
    internal Action? BeforeCommit { get; set; }

    /// <summary>Saves a request as Pending. Called by the other services, never by a form.</summary>
    internal int Submit(ActionType type, string refKey, string summary, object request)
    {
        using var uow = db.Begin();
        var id = Submit(uow, type, refKey, summary, request);
        uow.Commit();
        return id;
    }

    internal int Submit(UnitOfWork uow, ActionType type, string refKey, string summary, object request)
    {
        var handler = Handlers[type];
        session.Require(handler.Makers);
        var payload = ActionJson.Write(request);
        handler.Validate(uow, payload);
        Rule.Check(!uow.Approvals.HasPending(refKey), "A request for this is already waiting for approval.");
        return uow.Approvals.Insert(type, refKey, summary, payload, session.UserId);
    }

    /// <summary>Pending requests that the user's role may decide (FR-AP-03).</summary>
    public DataTable Inbox()
    {
        session.Require(Role.Warden, Role.Admin);
        using var uow = db.Read();
        var table = uow.Approvals.PendingList();
        foreach (var row in table.Rows.Cast<DataRow>().ToList())
            if (Handlers[Enum.Parse<ActionType>((string)row["Type"])].Checker != session.Role)
                table.Rows.Remove(row);
        table.AcceptChanges();
        return table;
    }

    public ActionDetails Details(int actionId)
    {
        using var uow = db.Read();
        var action = Rule.Found(uow.Approvals.Get(actionId), "The request");
        var handler = Handlers[action.ActionType];
        Rule.Check(action.MakerId == session.UserId || handler.Checker == session.Role, "Your role is not allowed to see this request.");
        return new ActionDetails(action, handler.Describe(uow, action.Payload).ToList(), action.MakerId == session.UserId);
    }

    public void Approve(int actionId)
    {
        using var uow = db.Begin();
        var (action, handler) = LoadForDecision(uow, actionId);
        handler.Validate(uow, action.Payload);                 // the situation may have changed since the request
        handler.Apply(uow, action.Payload, action.MakerId);
        uow.Approvals.SetStatus(actionId, "Approved");
        uow.Approvals.AddHistory(action, session.UserId, "Approved", null);
        BeforeCommit?.Invoke();
        uow.Commit();                                          // FR-AP-06: all of it or nothing
    }

    public void Reject(int actionId, string remarks)
    {
        remarks = Rule.Text(remarks, "Remarks", 500);          // BR-08
        using var uow = db.Begin();
        var (action, _) = LoadForDecision(uow, actionId);
        uow.Approvals.SetStatus(actionId, "Rejected");
        uow.Approvals.AddHistory(action, session.UserId, "Rejected", remarks);
        uow.Commit();
    }

    /// <summary>A maker can take back a request but never edit it (FR-AP-07).</summary>
    public void Cancel(int actionId)
    {
        using var uow = db.Begin();
        var action = Rule.Found(uow.Approvals.Get(actionId), "The request");
        Rule.Check(action.MakerId == session.UserId, "Only the person who made a request can cancel it.");
        Rule.Check(action.Status == "Pending", $"This request is already {action.Status.ToLowerInvariant()}.");
        uow.Approvals.SetStatus(actionId, "Cancelled");
        uow.Commit();
    }

    public DataTable MyRequests()
    {
        using var uow = db.Read();
        return uow.Approvals.RequestsOf(session.UserId);
    }

    public DataTable History()
    {
        session.Require(Role.Warden, Role.Admin);
        using var uow = db.Read();
        return uow.Approvals.History();
    }

    private (PendingAction, IActionHandler) LoadForDecision(UnitOfWork uow, int actionId)
    {
        var action = Rule.Found(uow.Approvals.Get(actionId), "The request");
        var handler = Handlers[action.ActionType];
        session.Require(handler.Checker);
        Rule.Check(action.MakerId != session.UserId, "You cannot decide your own request. Another user has to do it.");   // BR-01
        Rule.Check(action.Status == "Pending", $"This request is already {action.Status.ToLowerInvariant()}.");
        return (action, handler);
    }
}
