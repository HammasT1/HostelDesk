global using HostelDesk.Business;
global using HostelDesk.Data;
global using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace HostelDesk.Tests;

/// <summary>
/// The tests run against a real, empty database called HostelDesk_Test on LocalDB, so that the
/// constraints and transactions are tested too. It is created before the first test and dropped at the end.
/// </summary>
[TestClass]
public class TestBase
{
    protected static Database Db { get; private set; } = null!;
    private static int _counter;

    [AssemblyInitialize]
    public static void CreateDatabase(TestContext _)
    {
        var connection = Environment.GetEnvironmentVariable("HOSTELDESK_TEST_DB")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=HostelDesk_Test;Integrated Security=true;TrustServerCertificate=true";
        Db = new Database(connection);
        if (!Db.EnsureCreated(withSampleData: false))
        {
            Db.Drop();                                  // left over from an interrupted run
            Db.EnsureCreated(withSampleData: false);
        }
    }

    [AssemblyCleanup]
    public static void DropDatabase() => Db.Drop();

    /* ---------- helpers ---------- */

    protected const string Password = "Test@1234";
    private static readonly string Hash = BCrypt.Net.BCrypt.HashPassword(Password, 4);

    protected static AppServices LogIn(Role role) => For(NewUser(role));

    protected static AppServices For(User user) =>
        new(Db, new Session(user.UserId, user.Username, user.FullName, user.Role), new HostelSettings());

    protected static User NewUser(Role role)
    {
        var name = $"user{++_counter}";
        using var uow = Db.Begin();
        uow.Execute("INSERT INTO Users (Username, FullName, PasswordHash, Role) VALUES (@u, @u, @h, @r)", ("@u", name), ("@h", Hash), ("@r", role));
        var user = uow.Users.Find(name)!;
        uow.Commit();
        return user;
    }

    protected static int NewStudent(string? sponsor = null)
    {
        var reg = $"T-{++_counter}";
        var user = NewUser(Role.Supervisor);
        For(user).Allocations.SaveStudent(new Student
        {
            RegNo = reg, Name = $"Student {_counter}", Department = "CS", Phone = "1", GuardianName = "G", GuardianPhone = "2", SponsorName = sponsor
        });
        using var uow = Db.Read();
        return uow.Students.All().Single(s => s.RegNo == reg).StudentId;
    }

    protected static int NewRoom(int capacity, decimal rent = 8000)
    {
        var no = $"R-{++_counter}";
        LogIn(Role.Supervisor).Allocations.SaveRoom(new Room { RoomNo = no, Block = "T", Capacity = capacity, MonthlyRent = rent });
        using var uow = Db.Read();
        return uow.Rooms.All().Single(r => r.RoomNo == no).RoomId;
    }

    /// <summary>Puts a student in a room directly, without the approval steps.</summary>
    protected static void Stay(int studentId, int roomId, DateTime from, DateTime? to = null)
    {
        var by = NewUser(Role.Supervisor).UserId;
        using var uow = Db.Begin();
        uow.Execute("INSERT INTO Allocations (StudentId, RoomId, FromDate, ToDate, CreatedBy) VALUES (@s, @r, @f, @t, @by)",
            ("@s", studentId), ("@r", roomId), ("@f", from), ("@t", to), ("@by", by));
        uow.Commit();
    }

    /// <summary>Gives the student one unpaid bill of the given amount, dated some days ago.</summary>
    protected static int Owe(int studentId, decimal amount, int daysAgo)
    {
        var by = NewUser(Role.Accountant).UserId;
        using var uow = Db.Begin();
        var date = uow.Now().Date.AddDays(-daysAgo);
        var id = LedgerEngine.CreateInvoice(uow, new NewInvoice("Electricity", BillingMonth.Of(date), studentId, null, "Test bill", amount,
            SplitMethods.Single, date, by, [new NewShare(Payer(studentId), amount)]));
        uow.Commit();
        return id;
    }

    protected static Payer Payer(int studentId, PayerType type = PayerType.Student) => new(type, studentId);

    protected static Share OnlyShare(int invoiceId)
    {
        using var uow = Db.Read();
        return uow.Ledger.SharesOf(invoiceId).Single();
    }

    protected static T Ask<T>(Func<UnitOfWork, T> question)
    {
        using var uow = Db.Read();
        return question(uow);
    }

    protected static void Change(string sql, params (string, object?)[] args)
    {
        using var uow = Db.Begin();
        uow.Execute(sql, args);
        uow.Commit();
    }

    protected static string StatusOf(int actionId) => Ask(u => u.Approvals.Get(actionId)!.Status);

    /// <summary>Runs an action that must be refused, and returns the message shown to the user.</summary>
    protected static string Refused(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is BusinessException or DataRuleException) { return ex.Message; }
        Assert.Fail("The action should have been refused, but it went through.");
        return "";
    }

    protected static DateTime Today => Ask(u => u.Now().Date);

    protected static BillingMonth LastMonth => BillingMonth.Of(Today.AddDays(1 - Today.Day).AddDays(-1));
}
