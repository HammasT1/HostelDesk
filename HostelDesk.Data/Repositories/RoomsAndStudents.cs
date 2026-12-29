using System.Data;

namespace HostelDesk.Data.Repositories;

public class StudentRepository(DbSession db)
{
    private static Student Map(Row r) => new()
    {
        StudentId = r.Get<int>("StudentId"), RegNo = r.Get<string>("RegNo"), Name = r.Get<string>("Name"),
        Department = r.Get<string>("Department"), Phone = r.Get<string>("Phone"),
        GuardianName = r.Get<string>("GuardianName"), GuardianPhone = r.Get<string>("GuardianPhone"),
        SponsorName = r.Get<string?>("SponsorName"), StudentPct = r.Get<decimal>("StudentPct"),
        GuardianPct = r.Get<decimal>("GuardianPct"), SponsorPct = r.Get<decimal>("SponsorPct")
    };

    public Student? Get(int id) => db.First("SELECT * FROM Students WHERE StudentId = @id", Map, ("@id", id));

    public List<Student> All() => db.List("SELECT * FROM Students ORDER BY RegNo", Map);

    public DataTable List() => db.Table("""
        SELECT s.StudentId, s.RegNo AS [Reg No], s.Name, s.Department, s.Phone,
               s.GuardianName AS Guardian, s.GuardianPhone AS [Guardian Phone],
               r.RoomNo AS Room, a.FromDate AS [Since]
        FROM Students s
        LEFT JOIN Allocations a ON a.StudentId = s.StudentId AND a.ToDate IS NULL
        LEFT JOIN Rooms r ON r.RoomId = a.RoomId
        ORDER BY s.RegNo
        """);

    public void Insert(Student s, int createdBy) => db.Execute("""
        INSERT INTO Students (RegNo, Name, Department, Phone, GuardianName, GuardianPhone, SponsorName, StudentPct, GuardianPct, SponsorPct, CreatedBy)
        VALUES (@reg, @name, @dept, @phone, @gname, @gphone, @sponsor, @sp, @gp, @pp, @by)
        """, [.. Values(s), ("@by", createdBy)]);

    public void Update(Student s) => db.Execute("""
        UPDATE Students SET RegNo = @reg, Name = @name, Department = @dept, Phone = @phone, GuardianName = @gname,
               GuardianPhone = @gphone, SponsorName = @sponsor, StudentPct = @sp, GuardianPct = @gp, SponsorPct = @pp
        WHERE StudentId = @id
        """, [.. Values(s), ("@id", s.StudentId)]);

    private static (string, object?)[] Values(Student s) =>
    [
        ("@reg", s.RegNo), ("@name", s.Name), ("@dept", s.Department), ("@phone", s.Phone),
        ("@gname", s.GuardianName), ("@gphone", s.GuardianPhone), ("@sponsor", s.SponsorName),
        ("@sp", s.StudentPct), ("@gp", s.GuardianPct), ("@pp", s.SponsorPct)
    ];
}

public class RoomRepository(DbSession db)
{
    private const string Select = """
        SELECT r.RoomId, r.RoomNo, r.Block, r.Capacity, r.MonthlyRent,
               (SELECT COUNT(*) FROM Allocations a WHERE a.RoomId = r.RoomId AND a.ToDate IS NULL) AS Occupied
        FROM Rooms r
        """;

    private static Room Map(Row r) => new()
    {
        RoomId = r.Get<int>("RoomId"), RoomNo = r.Get<string>("RoomNo"), Block = r.Get<string>("Block"),
        Capacity = r.Get<int>("Capacity"), MonthlyRent = r.Get<decimal>("MonthlyRent"), Occupied = r.Get<int>("Occupied")
    };

    public Room? Get(int id) => db.First(Select + " WHERE r.RoomId = @id", Map, ("@id", id));

    public List<Room> All() => db.List(Select + " ORDER BY r.RoomNo", Map);

    public DataTable List() => db.Table("""
        SELECT r.RoomId, r.RoomNo AS Room, r.Block, r.Capacity, r.MonthlyRent AS [Rent per Bed],
               COUNT(a.AllocationId) AS Occupied, r.Capacity - COUNT(a.AllocationId) AS [Free Beds]
        FROM Rooms r
        LEFT JOIN Allocations a ON a.RoomId = r.RoomId AND a.ToDate IS NULL
        GROUP BY r.RoomId, r.RoomNo, r.Block, r.Capacity, r.MonthlyRent
        ORDER BY r.RoomNo
        """);

    public void Insert(Room r, int createdBy) => db.Execute("""
        INSERT INTO Rooms (RoomNo, Block, Capacity, MonthlyRent, CreatedBy) VALUES (@no, @block, @cap, @rent, @by)
        """, ("@no", r.RoomNo), ("@block", r.Block), ("@cap", r.Capacity), ("@rent", r.MonthlyRent), ("@by", createdBy));

    public void Update(Room r) => db.Execute("""
        UPDATE Rooms SET RoomNo = @no, Block = @block, Capacity = @cap, MonthlyRent = @rent WHERE RoomId = @id
        """, ("@no", r.RoomNo), ("@block", r.Block), ("@cap", r.Capacity), ("@rent", r.MonthlyRent), ("@id", r.RoomId));
}

public class AllocationRepository(DbSession db)
{
    private const string Select = """
        SELECT a.AllocationId, a.StudentId, s.Name AS StudentName, a.RoomId, r.RoomNo, r.MonthlyRent, a.FromDate, a.ToDate
        FROM Allocations a
        JOIN Students s ON s.StudentId = a.StudentId
        JOIN Rooms r ON r.RoomId = a.RoomId
        """;

    private static Allocation Map(Row r) => new()
    {
        AllocationId = r.Get<int>("AllocationId"), StudentId = r.Get<int>("StudentId"), StudentName = r.Get<string>("StudentName"),
        RoomId = r.Get<int>("RoomId"), RoomNo = r.Get<string>("RoomNo"), MonthlyRent = r.Get<decimal>("MonthlyRent"),
        FromDate = r.Get<DateTime>("FromDate"), ToDate = r.Get<DateTime?>("ToDate")
    };

    public Allocation? Active(int studentId) =>
        db.First(Select + " WHERE a.StudentId = @id AND a.ToDate IS NULL", Map, ("@id", studentId));

    /// <summary>Stays that touch any day between the two dates, oldest first.</summary>
    public List<Allocation> Overlapping(DateTime from, DateTime to, int? roomId = null) => db.List(Select + """
         WHERE a.FromDate <= @to AND (a.ToDate IS NULL OR a.ToDate >= @from) AND (@room IS NULL OR a.RoomId = @room)
        ORDER BY a.FromDate, a.AllocationId
        """, Map, ("@from", from), ("@to", to), ("@room", roomId));

    /// <summary>How many beds are taken on or after the given day.</summary>
    public int CountTaken(int roomId, DateTime from) => db.Scalar<int>("""
        SELECT COUNT(*) FROM Allocations WITH (UPDLOCK, HOLDLOCK)
        WHERE RoomId = @room AND (ToDate IS NULL OR ToDate >= @from)
        """, ("@room", roomId), ("@from", from));

    public DateTime? LastEnd(int studentId) =>
        db.Scalar<DateTime?>("SELECT MAX(ToDate) FROM Allocations WHERE StudentId = @id", ("@id", studentId));

    public void Open(int studentId, int roomId, DateTime from, int createdBy) => db.Execute("""
        INSERT INTO Allocations (StudentId, RoomId, FromDate, CreatedBy) VALUES (@s, @r, @from, @by)
        """, ("@s", studentId), ("@r", roomId), ("@from", from), ("@by", createdBy));

    public void Close(int allocationId, DateTime to) =>
        db.Execute("UPDATE Allocations SET ToDate = @to WHERE AllocationId = @id AND ToDate IS NULL", ("@to", to), ("@id", allocationId));

    public DataTable History(int? studentId, int? roomId) => db.Table("""
        SELECT s.RegNo AS [Reg No], s.Name, r.RoomNo AS Room, a.FromDate AS [From], a.ToDate AS [To], u.FullName AS [Requested By]
        FROM Allocations a
        JOIN Students s ON s.StudentId = a.StudentId
        JOIN Rooms r ON r.RoomId = a.RoomId
        JOIN Users u ON u.UserId = a.CreatedBy
        WHERE (@s IS NULL OR a.StudentId = @s) AND (@r IS NULL OR a.RoomId = @r)
        ORDER BY a.FromDate DESC, a.AllocationId DESC
        """, ("@s", studentId), ("@r", roomId));
}
