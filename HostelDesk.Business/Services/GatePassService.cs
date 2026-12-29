namespace HostelDesk.Business;

public record ReturnResult(bool IsLate, decimal FineRequested);

/// <summary>Gate-passes, the gate log and fines.</summary>
public class GatePassService(Database db, Session session, ApprovalService approvals, HostelSettings settings)
{
    public DataTable List()
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Gate.List(uow.Now());
    }

    /// <summary>A day pass needs no approval but must end on the same day (FR-GP-01).</summary>
    public void IssueDayPass(int studentId, string destination, DateTime expectedReturn)
    {
        session.Require(Role.Supervisor);
        destination = Rule.Text(destination, "Destination", 200);
        using var uow = db.Begin();
        var now = uow.Now();
        Rule.Check(expectedReturn > now, "The expected return time has already passed.");
        Rule.Check(expectedReturn.Date == now.Date, "A day pass must end today. Use an overnight pass for a longer stay.");
        Rule.Check(uow.Allocations.Active(studentId) is not null, "Only a resident student can get a gate-pass.");
        Rule.Check(!uow.Gate.HasOpenPass(studentId, now), "This student is outside or already has a valid pass.");
        uow.Gate.Insert(studentId, "Day", destination, expectedReturn, session.UserId);
        uow.Commit();
    }

    public int RequestOvernightPass(int studentId, string destination, DateTime expectedReturn)
    {
        session.Require(Role.Supervisor);
        var student = Find(studentId);
        return approvals.Submit(ActionType.OvernightPass, $"overnight:{studentId}",
            $"Overnight pass for {student.Name} ({student.RegNo}) until {expectedReturn:dd MMM yyyy HH:mm}",
            new OvernightRequest(studentId, destination.Trim(), expectedReturn));
    }

    /* ---------- gate ---------- */

    public DataTable ReadyToExit()
    {
        session.Require(Role.GateGuard, Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Gate.ReadyToExit(uow.Now());
    }

    public DataTable Outside()
    {
        session.Require(Role.GateGuard, Role.Supervisor, Role.Warden, Role.Admin);
        using var uow = db.Read();
        return uow.Gate.Outside(uow.Now());
    }

    public void LogExit(int passId)
    {
        session.Require(Role.GateGuard);
        using var uow = db.Begin();
        var now = uow.Now();
        var pass = Rule.Found(uow.Gate.Get(passId), "The pass");
        Rule.Check(pass.ExitTime is null, "This pass has already been used.");
        Rule.Check(pass.ExpectedReturn > now, "This pass has expired. The exit is refused.");
        Rule.Check(!uow.Gate.IsOutside(pass.StudentId), "This student is already outside.");
        Rule.Check(uow.Gate.LogExit(passId, now), "This pass has already been used.");
        uow.Commit();
    }

    /// <summary>Logs the return. A late return also sends a fine request to the Warden (FR-GP-05).</summary>
    public ReturnResult LogReturn(int passId)
    {
        session.Require(Role.GateGuard);
        using var uow = db.Begin();
        var now = uow.Now();
        var pass = Rule.Found(uow.Gate.Get(passId), "The pass");
        Rule.Check(pass.ExitTime is not null, "This student has not left yet.");
        var late = now > pass.ExpectedReturn;                                      // BR-07
        Rule.Check(uow.Gate.LogReturn(passId, now, late), "This return has already been logged.");

        decimal fine = 0;
        if (late)
        {
            var hours = (int)Math.Ceiling((now - pass.ExpectedReturn).TotalHours);
            fine = Math.Min(hours * settings.LateFinePerHour, settings.LateFineMaximum);
            if (fine > 0)
                approvals.Submit(uow, ActionType.ImposeFine, $"pass-fine:{passId}",
                    $"Fine of Rs {fine:N0} for {pass.StudentName}: Late return, {hours} hour(s)",
                    new FineRequest(pass.StudentId, passId, fine, $"Late return, {hours} hour(s)"));
        }
        uow.Commit();
        return new ReturnResult(late, fine);
    }

    /* ---------- fines ---------- */

    public DataTable FineList()
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Gate.FineList();
    }

    public int RequestFine(int studentId, decimal amount, string reason)
    {
        session.Require(Role.Supervisor);
        var student = Find(studentId);
        return approvals.Submit(ActionType.ImposeFine, $"fine-new:{Guid.NewGuid():N}",
            $"Fine of Rs {amount:N0} for {student.Name}: {reason.Trim()}", new FineRequest(studentId, null, amount, reason.Trim()));
    }

    public int RequestWaiver(int fineId, string reason)
    {
        session.Require(Role.Supervisor);
        Fine fine;
        using (var uow = db.Read()) fine = Rule.Found(uow.Gate.GetFine(fineId), "The fine");
        return approvals.Submit(ActionType.WaiveFine, $"fine:{fineId}",
            $"Waive fine of Rs {fine.Amount:N0} for {fine.StudentName}", new WaiveRequest(fineId, reason.Trim()));
    }

    private Student Find(int studentId)
    {
        using var uow = db.Read();
        return Rule.Found(uow.Students.Get(studentId), "The student");
    }
}
