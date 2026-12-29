using HostelDesk.Data.Repositories;

namespace HostelDesk.Business;

public record BillingResult(int Created, decimal Total, int AlreadyBilled, int NothingToBill);

/// <summary>Attendance, mess-off periods, meal rates and monthly mess bills.</summary>
public class MessService(Database db, Session session, ApprovalService approvals)
{
    public DataTable AttendanceSheet(DateTime date)
    {
        session.Require(Role.Supervisor);
        using var uow = db.Read();
        return uow.Mess.AttendanceSheet(date.Date);
    }

    public void SaveAttendance(DateTime date, IReadOnlyList<MealMark> marks)
    {
        session.Require(Role.Supervisor);
        date = date.Date;
        Rule.Check(marks.All(m => m.Guests is >= 0 and <= 20), "Guest meals must be between 0 and 20.");

        using var uow = db.Begin();
        Rule.Check(date <= uow.Now().Date, "Attendance cannot be recorded for a future date.");
        var residents = uow.Allocations.Overlapping(date, date).Select(a => a.StudentId).ToHashSet();
        Rule.Check(marks.All(m => residents.Contains(m.StudentId)), "Attendance can only be recorded for residents.");
        var billed = uow.Ledger.BilledStudents("Mess", BillingMonth.Of(date).Key);

        foreach (var student in marks.GroupBy(m => m.StudentId))
        {
            // These rows are shown read-only on the screen, so they are skipped rather than refused
            if (billed.Contains(student.Key) || uow.Mess.IsMessOff(student.Key, date, date)) continue;
            foreach (var mark in student) uow.Mess.SaveMark(date, mark, session.UserId);
        }
        uow.Commit();
    }

    /// <summary>True when the month of this date has mess bills, so its attendance can no longer change.</summary>
    public HashSet<int> StudentsBilledFor(DateTime date)
    {
        session.Require(Role.Supervisor);
        using var uow = db.Read();
        return uow.Ledger.BilledStudents("Mess", BillingMonth.Of(date).Key);
    }

    public DataTable MessOffList()
    {
        session.Require(Role.Supervisor);
        using var uow = db.Read();
        return uow.Mess.MessOffList();
    }

    public void AddMessOff(int studentId, DateTime from, DateTime to)
    {
        session.Require(Role.Supervisor);
        (from, to) = (from.Date, to.Date);
        Rule.Check(to >= from, "The end date is before the start date.");
        Rule.Check((to - from).Days <= 120, "A mess-off period can last at most 120 days.");

        using var uow = db.Begin();
        Rule.Check(uow.Allocations.Active(studentId) is not null, "Only a resident student can take mess-off.");
        Rule.Check(!uow.Mess.IsMessOff(studentId, from, to), "The student already has a mess-off in these dates.");
        for (var m = BillingMonth.Of(from).FirstDay; m <= to; m = m.AddMonths(1))
            Rule.Check(!uow.Ledger.BilledStudents("Mess", BillingMonth.Of(m).Key).Contains(studentId),
                $"The mess bill for {BillingMonth.Of(m).Label} already exists.");
        uow.Mess.AddMessOff(studentId, from, to, session.UserId);
        uow.Commit();
    }

    public DataTable RateList()
    {
        session.Require(Role.Accountant, Role.Supervisor, Role.Admin);
        using var uow = db.Read();
        return uow.Mess.RateList();
    }

    public int RequestRateChange(MealType meal, decimal rate, DateTime effectiveFrom)
    {
        session.Require(Role.Accountant);
        using (var uow = db.Read())
            Rule.Check(effectiveFrom.Date >= uow.Now().Date, "A new rate can only start today or later.");
        return approvals.Submit(ActionType.MealRateChange, $"rate:{meal}",
            $"Change {meal} rate to Rs {rate:N0} from {effectiveFrom:dd MMM yyyy}", new RateRequest(meal, rate, effectiveFrom.Date));
    }

    /// <summary>
    /// Creates one mess bill per student for a finished month (FR-MB-05). Students who already
    /// have a bill for that month are skipped (FR-MB-06), so running it twice is safe.
    /// </summary>
    public BillingResult GenerateInvoices(BillingMonth month)
    {
        session.Require(Role.Accountant);
        using var uow = db.Begin();
        var today = uow.Now().Date;
        Rule.Check(month.LastDay < today, "Mess bills can be generated only after the month has ended.");

        var rates = uow.Mess.Rates();
        var billed = uow.Ledger.BilledStudents("Mess", month.Key);
        var students = uow.Students.All().ToDictionary(s => s.StudentId);
        var meals = uow.Mess.ChargeableMeals(month.FirstDay, month.LastDay).GroupBy(m => m.StudentId).ToList();
        int created = 0, skipped = 0;
        decimal total = 0;

        foreach (var group in meals)
        {
            if (billed.Contains(group.Key)) { skipped++; continue; }
            var amount = group.Sum(m => m.Meals * RateOn(rates, m.Meal, m.Date));
            var student = students[group.Key];
            var (method, shares) = LedgerEngine.SplitByPayer(student.StudentId, amount, student.StudentPct, student.GuardianPct, student.SponsorPct);
            LedgerEngine.CreateInvoice(uow, new NewInvoice("Mess", month, student.StudentId, null,
                $"Mess bill, {month.Label} ({group.Sum(m => m.Meals)} meals)", amount, method, today, session.UserId, shares));
            created++;
            total += amount;
        }
        uow.Commit();
        return new BillingResult(created, total, skipped, 0);
    }

    /// <summary>The rate in force on a day is the newest one that had started by then.</summary>
    internal static decimal RateOn(IEnumerable<MealRate> rates, MealType meal, DateTime date) =>
        rates.Where(r => r.Meal == meal && r.EffectiveFrom <= date).MaxBy(r => r.EffectiveFrom)?.Rate
        ?? throw new BusinessException($"There is no {meal} rate for {date:dd MMM yyyy}.");
}
