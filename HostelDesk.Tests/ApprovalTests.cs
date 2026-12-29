namespace HostelDesk.Tests;

[TestClass]
public class ApprovalTests : TestBase
{
    [TestMethod]
    public void Request_Changes_Nothing_Until_Approved()
    {
        int s = NewStudent(), room = NewRoom(1);
        var request = LogIn(Role.Supervisor).Allocations.RequestAllocation(s, room, Today);
        Assert.IsNull(Ask(u => u.Allocations.Active(s)));

        LogIn(Role.Warden).Approvals.Approve(request);
        Assert.AreEqual(room, Ask(u => u.Allocations.Active(s))!.RoomId);
        Assert.AreEqual("Approved", StatusOf(request));
    }

    [TestMethod]
    public void Maker_Cannot_Approve_Own_Request()   // BR-01, service layer
    {
        var maker = NewUser(Role.Supervisor);
        var request = For(maker).Allocations.RequestAllocation(NewStudent(), NewRoom(1), Today);
        maker.Role = Role.Warden;   // promoted while the request was waiting

        StringAssert.Contains(Refused(() => For(maker).Approvals.Approve(request)), "your own request");
        Assert.AreEqual("Pending", StatusOf(request));
    }

    [TestMethod]
    public void Database_Also_Refuses_Self_Approval()   // CHECK (CheckerId <> MakerId)
    {
        var maker = NewUser(Role.Supervisor);
        var request = For(maker).Allocations.RequestAllocation(NewStudent(), NewRoom(1), Today);
        using var uow = Db.Begin();
        var action = uow.Approvals.Get(request)!;
        Assert.ThrowsException<DataRuleException>(() => uow.Approvals.AddHistory(action, maker.UserId, "Approved", null));
    }

    [TestMethod]
    public void Error_Halfway_Rolls_Everything_Back()   // FR-AP-06
    {
        int s = NewStudent(), roomA = NewRoom(1), roomB = NewRoom(1);
        Stay(s, roomA, Today.AddDays(-20));
        var request = LogIn(Role.Supervisor).Allocations.RequestTransfer(s, roomB, Today);
        var warden = LogIn(Role.Warden);

        // The old stay is closed, the new one opened and the history written; then the power fails
        warden.Approvals.BeforeCommit = () => throw new InvalidOperationException("Power failure");
        Assert.ThrowsException<InvalidOperationException>(() => warden.Approvals.Approve(request));

        Assert.AreEqual(roomA, Ask(u => u.Allocations.Active(s))!.RoomId);
        Assert.AreEqual("Pending", StatusOf(request));
        warden.Approvals.BeforeCommit = null;
        warden.Approvals.Approve(request);   // and it still works afterwards
        Assert.AreEqual(roomB, Ask(u => u.Allocations.Active(s))!.RoomId);
    }

    [TestMethod]
    public void Last_Bed_Cannot_Be_Given_Twice()   // BR-05
    {
        var room = NewRoom(1);
        var supervisor = LogIn(Role.Supervisor);
        var first = supervisor.Allocations.RequestAllocation(NewStudent(), room, Today);
        var second = supervisor.Allocations.RequestAllocation(NewStudent(), room, Today);
        var warden = LogIn(Role.Warden);
        warden.Approvals.Approve(first);
        Refused(() => warden.Approvals.Approve(second));
        Assert.AreEqual("Pending", StatusOf(second));
    }

    [TestMethod]
    public void Rejection_Needs_Remarks_And_Maker_Sees_Them()
    {
        var maker = LogIn(Role.Supervisor);
        var request = maker.Allocations.RequestAllocation(NewStudent(), NewRoom(1), Today);
        var warden = LogIn(Role.Warden);
        Refused(() => warden.Approvals.Reject(request, "   "));
        warden.Approvals.Reject(request, "Wrong block");
        Assert.AreEqual("Rejected", StatusOf(request));
        Assert.AreEqual("Wrong block", maker.Approvals.MyRequests().Rows[0]["Remarks"]);
        Refused(() => warden.Approvals.Approve(request));
    }

    [TestMethod]
    public void Only_The_Right_Role_Can_Decide()
    {
        var accountant = LogIn(Role.Accountant);
        var s = NewStudent();
        var payment = accountant.Ledger.RecordPayment(Payer(s), 100, "Cash", Today);
        var request = accountant.Ledger.RequestReversal(payment, "Mistake");
        Refused(() => LogIn(Role.Warden).Approvals.Approve(request));       // reversals belong to the Admin
        Refused(() => LogIn(Role.Supervisor).Approvals.Approve(request));
        LogIn(Role.Admin).Approvals.Approve(request);
    }

    [TestMethod]
    public void Maker_Can_Cancel_And_Submit_Again()
    {
        int s = NewStudent(), room = NewRoom(1);
        var supervisor = LogIn(Role.Supervisor);
        var request = supervisor.Allocations.RequestAllocation(s, room, Today);
        Refused(() => supervisor.Allocations.RequestAllocation(s, room, Today));   // duplicate
        Refused(() => LogIn(Role.Supervisor).Approvals.Cancel(request));           // someone else's
        supervisor.Approvals.Cancel(request);
        supervisor.Allocations.RequestAllocation(s, room, Today);
        Assert.AreEqual("Cancelled", StatusOf(request));
    }

    [TestMethod]
    public void Transfer_Closes_Old_Stay_And_Opens_New_One_Next_Day()   // FR-RS-05
    {
        int s = NewStudent(), a = NewRoom(1), b = NewRoom(1);
        Stay(s, a, Today.AddDays(-20));
        LogIn(Role.Warden).Approvals.Approve(LogIn(Role.Supervisor).Allocations.RequestTransfer(s, b, Today.AddDays(-3)));
        Assert.AreEqual(Today.AddDays(-2), Ask(u => u.Allocations.Active(s))!.FromDate);
        Assert.AreEqual(Today.AddDays(-3), Ask(u => u.Allocations.LastEnd(s)));
    }

    [TestMethod]
    public void Vacate_Request_Shows_The_Unpaid_Balance()   // FR-RS-06
    {
        var s = NewStudent();
        Stay(s, NewRoom(1), Today.AddDays(-20));
        Owe(s, 750, 3);
        var request = LogIn(Role.Supervisor).Allocations.RequestVacate(s, Today);
        Assert.IsTrue(LogIn(Role.Warden).Approvals.Details(request).Lines.Any(l => l.Contains("Rs 750")));
    }
}
