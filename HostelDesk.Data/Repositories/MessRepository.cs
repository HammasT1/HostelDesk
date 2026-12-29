using System.Data;

namespace HostelDesk.Data.Repositories;

/// <summary>One line of a monthly mess bill: how many meals of one type at one rate.</summary>
public record MealCharge(int StudentId, DateTime Date, MealType Meal, int Meals);

public record MealRate(MealType Meal, decimal Rate, DateTime EffectiveFrom);

public class MessRepository(DbSession db)
{
    /// <summary>One row per resident with the three meals side by side, for the attendance screen.</summary>
    public DataTable AttendanceSheet(DateTime date) => db.Table("""
        SELECT s.StudentId, s.RegNo AS [Reg No], s.Name, r.RoomNo AS Room,
               ISNULL(MAX(CASE WHEN m.MealType = 'Breakfast' THEN CAST(m.Attended AS INT) END), 0) AS Breakfast,
               ISNULL(MAX(CASE WHEN m.MealType = 'Lunch'     THEN CAST(m.Attended AS INT) END), 0) AS Lunch,
               ISNULL(MAX(CASE WHEN m.MealType = 'Dinner'    THEN CAST(m.Attended AS INT) END), 0) AS Dinner,
               ISNULL(MAX(CASE WHEN m.MealType = 'Breakfast' THEN m.GuestCount END), 0) AS BreakfastGuests,
               ISNULL(MAX(CASE WHEN m.MealType = 'Lunch'     THEN m.GuestCount END), 0) AS LunchGuests,
               ISNULL(MAX(CASE WHEN m.MealType = 'Dinner'    THEN m.GuestCount END), 0) AS DinnerGuests,
               (SELECT COUNT(*) FROM MessOff o WHERE o.StudentId = s.StudentId AND @d BETWEEN o.FromDate AND o.ToDate) AS IsMessOff
        FROM Allocations a
        JOIN Students s ON s.StudentId = a.StudentId
        JOIN Rooms r ON r.RoomId = a.RoomId
        LEFT JOIN MealAttendance m ON m.StudentId = s.StudentId AND m.MealDate = @d
        WHERE a.FromDate <= @d AND (a.ToDate IS NULL OR a.ToDate >= @d)
        GROUP BY s.StudentId, s.RegNo, s.Name, r.RoomNo
        ORDER BY r.RoomNo, s.RegNo
        """, ("@d", date));

    public void SaveMark(DateTime date, MealMark m, int userId)
    {
        var args = new (string, object?)[]
        {
            ("@s", m.StudentId), ("@d", date), ("@t", m.Meal), ("@a", m.Attended), ("@g", m.Guests), ("@by", userId)
        };
        var updated = db.Execute("""
            UPDATE MealAttendance SET Attended = @a, GuestCount = @g
            WHERE StudentId = @s AND MealDate = @d AND MealType = @t
            """, args);
        if (updated == 0)
            db.Execute("""
                INSERT INTO MealAttendance (StudentId, MealDate, MealType, Attended, GuestCount, CreatedBy)
                VALUES (@s, @d, @t, @a, @g, @by)
                """, args);
    }

    public bool IsMessOff(int studentId, DateTime from, DateTime to) => db.Scalar<int>("""
        SELECT COUNT(*) FROM MessOff WHERE StudentId = @s AND FromDate <= @to AND ToDate >= @from
        """, ("@s", studentId), ("@from", from), ("@to", to)) > 0;

    public DataTable MessOffList() => db.Table("""
        SELECT o.MessOffId, s.RegNo AS [Reg No], s.Name, o.FromDate AS [From], o.ToDate AS [To],
               u.FullName AS [Recorded By], o.CreatedAt AS [Recorded At]
        FROM MessOff o JOIN Students s ON s.StudentId = o.StudentId JOIN Users u ON u.UserId = o.CreatedBy
        ORDER BY o.FromDate DESC
        """);

    public void AddMessOff(int studentId, DateTime from, DateTime to, int userId) => db.Execute("""
        INSERT INTO MessOff (StudentId, FromDate, ToDate, CreatedBy) VALUES (@s, @f, @t, @by)
        """, ("@s", studentId), ("@f", from), ("@t", to), ("@by", userId));

    /* ---------- rates ---------- */

    public List<MealRate> Rates() => db.List("SELECT MealType, Rate, EffectiveFrom FROM MealRates",
        r => new MealRate(r.Get<MealType>("MealType"), r.Get<decimal>("Rate"), r.Get<DateTime>("EffectiveFrom")));

    public DataTable RateList() => db.Table("""
        SELECT m.MealType AS Meal, m.Rate, m.EffectiveFrom AS [Effective From], u.FullName AS [Requested By]
        FROM MealRates m JOIN Users u ON u.UserId = m.CreatedBy
        ORDER BY m.EffectiveFrom DESC, m.MealType
        """);

    public void AddRate(MealType meal, decimal rate, DateTime from, int userId) => db.Execute("""
        INSERT INTO MealRates (MealType, Rate, EffectiveFrom, CreatedBy) VALUES (@m, @r, @f, @by)
        """, ("@m", meal), ("@r", rate), ("@f", from), ("@by", userId));

    /* ---------- billing ---------- */

    /// <summary>All chargeable meals in a period. Meals inside a mess-off period are left out (FR-MB-02).</summary>
    public List<MealCharge> ChargeableMeals(DateTime from, DateTime to) => db.List("""
        SELECT m.StudentId, m.MealDate, m.MealType, CAST(m.Attended AS INT) + m.GuestCount AS Meals
        FROM MealAttendance m
        WHERE m.MealDate BETWEEN @from AND @to AND (m.Attended = 1 OR m.GuestCount > 0)
          AND NOT EXISTS (SELECT 1 FROM MessOff o WHERE o.StudentId = m.StudentId AND m.MealDate BETWEEN o.FromDate AND o.ToDate)
        ORDER BY m.StudentId, m.MealDate
        """, r => new MealCharge(r.Get<int>("StudentId"), r.Get<DateTime>("MealDate"), r.Get<MealType>("MealType"), r.Get<int>("Meals")),
        ("@from", from), ("@to", to));
}
