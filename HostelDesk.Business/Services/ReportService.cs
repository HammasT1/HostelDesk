namespace HostelDesk.Business;

/// <summary>A finished report: the same object is shown in the grid, exported to PDF and printed.</summary>
public record Report(string Title, string Subtitle, DataTable Rows, IReadOnlyList<(string Label, string Value)> Totals);

public record DashboardFigures(int Beds, int Occupied, decimal? TotalDues, int? PendingApprovals, int MyPending, int? Outside, int? Overdue);

public class ReportService(Database db, Session session, ApprovalService approvals)
{
    /// <summary>Figures the user's role may not see are left empty (FR-DR-01).</summary>
    public DashboardFigures Dashboard()
    {
        var checker = session.Is(Role.Warden, Role.Admin);
        var inbox = checker ? approvals.Inbox().Rows.Count : (int?)null;
        var mine = approvals.MyRequests().Rows.Cast<DataRow>().Count(r => (string)r["Status"] == "Pending");
        using var uow = db.Read();
        var (beds, occupied) = uow.Reports.Occupancy();
        var gate = session.Is(Role.Admin, Role.Warden, Role.Supervisor, Role.GateGuard);
        return new DashboardFigures(beds, occupied,
            session.Is(Role.Admin, Role.Warden, Role.Accountant) ? uow.Reports.TotalDues() : null,
            inbox, mine,
            gate ? uow.Reports.StudentsOutside() : null,
            gate ? uow.Reports.OverdueReturns(uow.Now()) : null);
    }

    public Report Occupancy()
    {
        session.Require(Role.Admin, Role.Warden, Role.Supervisor);
        using var uow = db.Read();
        var rows = uow.Rooms.List();
        rows.Columns.Remove("RoomId");
        var (beds, occupied) = uow.Reports.Occupancy();
        return new Report("Room occupancy", $"As of {uow.Now():dd MMM yyyy}", rows,
            [("Total beds", $"{beds}"), ("Occupied", $"{occupied}"), ("Free", $"{beds - occupied}")]);
    }

    /// <summary>Bills, payments, credit and running balance of one student (FR-DR-02).</summary>
    public Report StudentStatement(int studentId, DateTime from, DateTime to)
    {
        session.Require(Role.Admin, Role.Warden, Role.Accountant);
        CheckRange(from, to);
        using var uow = db.Read();
        var student = Rule.Found(uow.Students.Get(studentId), "The student");
        var entries = uow.Reports.StatementEntries(studentId, to.Date);

        var rows = new DataTable();
        rows.Columns.Add("Date", typeof(DateTime));
        rows.Columns.Add("Reference", typeof(string));
        rows.Columns.Add("Description", typeof(string));
        rows.Columns.Add("Payer", typeof(string));
        rows.Columns.Add("Status", typeof(string));
        rows.Columns.Add("Charge", typeof(decimal));
        rows.Columns.Add("Credit", typeof(decimal));
        rows.Columns.Add("Balance", typeof(decimal));

        var balance = entries.Where(e => e.Date < from.Date).Sum(e => e.Charge - e.Credit);
        rows.Rows.Add(from.Date, "", "Opening balance", "", "", 0m, 0m, balance);
        foreach (var e in entries.Where(e => e.Date >= from.Date))
        {
            balance += e.Charge - e.Credit;
            rows.Rows.Add(e.Date, e.Reference, e.Description, e.Payer.ToString(), e.Status, e.Charge, e.Credit, balance);
        }

        var credit = Enum.GetValues<PayerType>().Sum(t => uow.Ledger.CreditOf(new Payer(t, studentId)));
        return new Report("Student statement", $"{student.Display}, {Range(from, to)}", rows,
        [
            ("Closing balance", $"Rs {balance:N0}"),
            ("Unpaid bills today", $"Rs {uow.Ledger.DuesOf(studentId):N0}"),
            ("Advance credit today", $"Rs {credit:N0}")
        ]);
    }

    public Report Defaulters(int olderThanDays)
    {
        session.Require(Role.Admin, Role.Warden, Role.Accountant);
        Rule.Check(olderThanDays >= 0, "The number of days cannot be negative.");
        using var uow = db.Read();
        var today = uow.Now().Date;
        var rows = uow.Reports.Defaulters(today.AddDays(-olderThanDays), today);
        return new Report("Defaulters list", $"Oldest unpaid bill is more than {olderThanDays} days old, as of {today:dd MMM yyyy}", rows,
            [("Students", $"{rows.Rows.Count}"), ("Total due", $"Rs {Sum(rows, "Due"):N0}")]);
    }

    public Report Collection(DateTime from, DateTime to, string? method)
    {
        session.Require(Role.Admin, Role.Warden, Role.Accountant);
        CheckRange(from, to);
        using var uow = db.Read();
        var rows = uow.Reports.Collection(from.Date, to.Date, method);
        var totals = rows.Rows.Cast<DataRow>().GroupBy(r => (string)r["Method"])
            .Select(g => (g.Key, $"Rs {g.Sum(r => Convert.ToDecimal(r["Amount"])):N0}")).ToList();
        totals.Add(("Net collection", $"Rs {Sum(rows, "Amount"):N0}"));
        return new Report("Collection report", $"{Range(from, to)}, {method ?? "all methods"}", rows, totals);
    }

    public Report GateActivity(DateTime from, DateTime to)
    {
        session.Require(Role.Admin, Role.Warden, Role.Supervisor, Role.GateGuard);
        CheckRange(from, to);
        using var uow = db.Read();
        var rows = uow.Reports.GateActivity(from.Date, to.Date.AddDays(1));
        return new Report("Gate report", Range(from, to), rows,
        [
            ("Passes issued", $"{rows.Rows.Count}"),
            ("Late returns", $"{rows.Rows.Cast<DataRow>().Count(r => (string)r["Late"] == "Yes")}")
        ]);
    }

    private static decimal Sum(DataTable table, string column) => table.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r[column]));
    private static string Range(DateTime from, DateTime to) => $"{from:dd MMM yyyy} to {to:dd MMM yyyy}";
    private static void CheckRange(DateTime from, DateTime to) => Rule.Check(to.Date >= from.Date, "The end date is before the start date.");
}

/// <summary>Database backup and restore, for the Admin only (NFR-RE-03).</summary>
public class BackupService(Database db, Session session)
{
    public void Backup(string path)
    {
        session.Require(Role.Admin);
        db.Backup(path);
    }

    public void Restore(string path)
    {
        session.Require(Role.Admin);
        db.Restore(path);
    }
}
