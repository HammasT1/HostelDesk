namespace HostelDesk.Tests;

[TestClass]
public class MessGateAndLoginTests : TestBase
{
    [TestMethod]
    public void Mess_Bill_Uses_Rate_Of_The_Day_And_Skips_Mess_Off()
    {
        var month = LastMonth;
        var first = month.FirstDay;
        var by = NewUser(Role.Accountant).UserId;
        if (Ask(u => u.Mess.Rates().Count) == 0)
        {
            foreach (var meal in Enum.GetValues<MealType>())
                Change("INSERT INTO MealRates (MealType, Rate, EffectiveFrom, CreatedBy) VALUES (@m, 100, @d, @by)", ("@m", meal), ("@d", first.AddYears(-1)), ("@by", by));
            Change("INSERT INTO MealRates (MealType, Rate, EffectiveFrom, CreatedBy) VALUES ('Lunch', 150, @d, @by)", ("@d", first.AddDays(10)), ("@by", by));
        }

        var s = NewStudent();
        Stay(s, NewRoom(1), first.AddMonths(-1));
        var mess = LogIn(Role.Supervisor).Mess;
        mess.SaveAttendance(first, [new MealMark(s, MealType.Lunch, true, 0)]);                    // 1 x 100
        mess.SaveAttendance(first.AddDays(10), [new MealMark(s, MealType.Lunch, true, 2)]);        // 3 x 150, with two guests
        mess.SaveAttendance(first.AddDays(12), [new MealMark(s, MealType.Dinner, true, 0)]);       // later covered by mess-off
        mess.AddMessOff(s, first.AddDays(12), first.AddDays(14));

        var accountant = LogIn(Role.Accountant);
        Assert.AreEqual(1, accountant.Mess.GenerateInvoices(month).Created);
        Assert.AreEqual(550m, Ask(u => u.Ledger.DuesOf(s)));

        var again = accountant.Mess.GenerateInvoices(month);                                        // FR-MB-06
        Assert.AreEqual((0, 1), (again.Created, again.AlreadyBilled));
        Refused(() => mess.AddMessOff(s, first.AddDays(20), first.AddDays(21)));                    // month is closed
    }

    [TestMethod]
    public void Late_Return_Is_Flagged_And_Prepares_A_Fine()
    {
        var s = NewStudent();
        Stay(s, NewRoom(1), Today.AddDays(-20));
        LogIn(Role.Warden).Approvals.Approve(LogIn(Role.Supervisor).GatePasses.RequestOvernightPass(s, "Home", Today.AddDays(1).AddHours(18)));
        var guard = LogIn(Role.GateGuard);
        var pass = (int)Convert.ToInt32(guard.GatePasses.ReadyToExit().Select($"[Reg No] = '{Ask(u => u.Students.Get(s)!.RegNo)}'")[0]["PassId"]);

        guard.GatePasses.LogExit(pass);
        Refused(() => guard.GatePasses.LogExit(pass));
        Change("UPDATE GatePasses SET ExitTime = ExitTime, ExpectedReturn = @t WHERE PassId = @p", ("@t", Ask(u => u.Now()).AddMinutes(-90)), ("@p", pass));

        var result = guard.GatePasses.LogReturn(pass);
        Assert.IsTrue(result.IsLate);
        Assert.AreEqual(200m, result.FineRequested);                       // two started hours
        Assert.AreEqual(0m, Ask(u => u.Ledger.DuesOf(s)), "The fine needs the Warden first.");

        var request = Convert.ToInt32(guard.Approvals.MyRequests().Rows[0]["ActionId"]);
        LogIn(Role.Warden).Approvals.Approve(request);
        Assert.AreEqual(200m, Ask(u => u.Ledger.DuesOf(s)));
        Refused(() => guard.GatePasses.LogReturn(pass));

        var supervisor = LogIn(Role.Supervisor);
        var fine = Convert.ToInt32(supervisor.GatePasses.FineList().Rows[0]["FineId"]);
        LogIn(Role.Warden).Approvals.Approve(supervisor.GatePasses.RequestWaiver(fine, "Medical"));
        Assert.AreEqual(0m, Ask(u => u.Ledger.DuesOf(s)));
    }

    [TestMethod]
    public void Day_Pass_Must_End_Today()
    {
        var s = NewStudent();
        Stay(s, NewRoom(1), Today.AddDays(-20));
        Refused(() => LogIn(Role.Supervisor).GatePasses.IssueDayPass(s, "Market", Today.AddDays(1).AddHours(10)));
    }

    [TestMethod]
    public void Expired_Pass_Is_Refused_At_The_Gate()
    {
        var s = NewStudent();
        Change("INSERT INTO GatePasses (StudentId, PassType, Destination, ExpectedReturn, CreatedBy) VALUES (@s, 'Day', 'X', @t, @by)",
            ("@s", s), ("@t", Today.AddDays(-1)), ("@by", NewUser(Role.Supervisor).UserId));
        var id = Ask(u => u.Scalar<int>("SELECT MAX(PassId) FROM GatePasses"));
        StringAssert.Contains(Refused(() => LogIn(Role.GateGuard).GatePasses.LogExit(id)), "expired");
    }

    [TestMethod]
    public void Account_Locks_After_Five_Wrong_Passwords()
    {
        var user = NewUser(Role.Accountant);
        var auth = new AuthService(Db);
        for (var i = 0; i < 5; i++) Refused(() => auth.Login(user.Username, "wrong"));
        StringAssert.Contains(Refused(() => auth.Login(user.Username, Password)), "locked");
        LogIn(Role.Admin).Users.Unlock(user.UserId);
        Assert.AreEqual(Role.Accountant, auth.Login(user.Username, Password).Role);
    }

    [TestMethod]
    public void Deactivated_User_Cannot_Log_In()
    {
        var user = NewUser(Role.GateGuard);
        user.IsActive = false;
        LogIn(Role.Admin).Users.Save(user, null);
        StringAssert.Contains(Refused(() => new AuthService(Db).Login(user.Username, Password)), "deactivated");
    }

    [TestMethod]
    public void Services_Refuse_The_Wrong_Role()   // NFR-SE-01: hiding a menu is not enough
    {
        var guard = LogIn(Role.GateGuard);
        var s = NewStudent();
        Refused(() => guard.Ledger.RecordPayment(Payer(s), 100, "Cash", Today));
        Refused(() => guard.Users.List());
        Refused(() => guard.Allocations.RequestVacate(s, Today));
        Refused(() => guard.GatePasses.RequestFine(s, 100, "x"));
        Refused(() => LogIn(Role.Accountant).Approvals.Inbox());
    }

    [TestMethod]
    public void Password_Change_Needs_The_Current_Password()
    {
        var user = NewUser(Role.Warden);
        var auth = new AuthService(Db);
        var session = auth.Login(user.Username, Password);
        Refused(() => auth.ChangePassword(session, "nope", "NewPass123"));
        Refused(() => auth.ChangePassword(session, Password, "short1"));
        auth.ChangePassword(session, Password, "NewPass123");
        auth.Login(user.Username, "NewPass123");
    }

    [TestMethod]
    public void Public_Signup_Creates_A_Supervisor_Account()
    {
        var username = $"signup{Guid.NewGuid():N}"[..20];
        var auth = new AuthService(Db);

        auth.Register(username, "New Supervisor", "Signup@123");

        var session = auth.Login(username, "Signup@123");
        Assert.AreEqual(username, session.Username);
        Assert.AreEqual("New Supervisor", session.FullName);
        Assert.AreEqual(Role.Supervisor, session.Role);
    }

    [TestMethod]
    public void Public_Signup_Rejects_Duplicate_Usernames()
    {
        var username = $"duplicate{Guid.NewGuid():N}"[..20];
        var auth = new AuthService(Db);
        auth.Register(username, "First User", "Signup@123");

        StringAssert.Contains(Refused(() => auth.Register(username, "Second User", "Signup@123")), "already taken");
    }

    [TestMethod]
    public void Public_Signup_Rejects_Weak_Passwords()
    {
        var auth = new AuthService(Db);

        StringAssert.Contains(Refused(() => auth.Register($"weak{Guid.NewGuid():N}"[..20], "Weak User", "short")), "at least 8 characters");
    }
}
