namespace HostelDesk.Business;

/// <summary>Rooms, students, allocations, transfers and check-out.</summary>
public class AllocationService(Database db, Session session, ApprovalService approvals)
{
    /* ---------- students ---------- */

    public DataTable StudentList()
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Students.List();
    }

    /// <summary>Students for drop-down lists.</summary>
    public List<Student> Students()
    {
        session.Require(Role.Supervisor, Role.Warden, Role.Accountant, Role.Admin);
        using var uow = db.Read();
        return uow.Students.All();
    }

    public Student GetStudent(int id)
    {
        session.Require(Role.Supervisor, Role.Warden, Role.Accountant, Role.Admin);
        using var uow = db.Read();
        return Rule.Found(uow.Students.Get(id), "The student");
    }

    public void SaveStudent(Student s)
    {
        session.Require(Role.Supervisor);
        s.RegNo = Rule.Text(s.RegNo, "Registration number", 20).ToUpperInvariant();
        s.Name = Rule.Text(s.Name, "Name", 100);
        s.Department = Rule.Text(s.Department, "Department", 100);
        s.Phone = Rule.Text(s.Phone, "Contact number", 20);
        s.GuardianName = Rule.Text(s.GuardianName, "Guardian name", 100);
        s.GuardianPhone = Rule.Text(s.GuardianPhone, "Guardian phone", 20);
        s.SponsorName = string.IsNullOrWhiteSpace(s.SponsorName) ? null : Rule.Text(s.SponsorName, "Sponsor", 100);
        Rule.Check(s.StudentPct >= 0 && s.GuardianPct >= 0 && s.SponsorPct >= 0 && s.StudentPct + s.GuardianPct + s.SponsorPct == 100,
            "The bill split percentages must add up to exactly 100.");
        Rule.Check(s.SponsorPct == 0 || s.SponsorName is not null, "Enter the sponsor's name, or set the sponsor's part to 0%.");

        using var uow = db.Begin();
        if (s.StudentId == 0) uow.Students.Insert(s, session.UserId);
        else uow.Students.Update(s);
        uow.Commit();
    }

    /* ---------- rooms ---------- */

    public DataTable RoomList()
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Rooms.List();
    }

    public List<Room> Rooms()
    {
        session.Require(Role.Supervisor, Role.Warden, Role.Accountant);
        using var uow = db.Read();
        return uow.Rooms.All();
    }

    public Room GetRoom(int id)
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return Rule.Found(uow.Rooms.Get(id), "The room");
    }

    public void SaveRoom(Room r)
    {
        session.Require(Role.Supervisor);
        r.RoomNo = Rule.Text(r.RoomNo, "Room number", 20).ToUpperInvariant();
        r.Block = Rule.Text(r.Block, "Block", 20).ToUpperInvariant();
        Rule.Check(r.Capacity is > 0 and <= 20, "Capacity must be between 1 and 20 beds.");
        Rule.Money(r.MonthlyRent, "The rent");

        using var uow = db.Begin();
        if (r.RoomId == 0)
        {
            uow.Rooms.Insert(r, session.UserId);
        }
        else
        {
            var taken = uow.Allocations.CountTaken(r.RoomId, uow.Now().Date);
            Rule.Check(r.Capacity >= taken, $"{taken} students live in this room, so the capacity cannot be smaller.");
            uow.Rooms.Update(r);
        }
        uow.Commit();
    }

    /* ---------- allocation requests (all need the Warden) ---------- */

    public Allocation? ActiveAllocation(int studentId)
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Allocations.Active(studentId);
    }

    public decimal UnpaidBalance(int studentId)
    {
        session.Require(Role.Supervisor, Role.Warden, Role.Accountant);
        using var uow = db.Read();
        return uow.Ledger.DuesOf(studentId);
    }

    public DataTable History(int? studentId, int? roomId)
    {
        session.Require(Role.Supervisor, Role.Warden);
        using var uow = db.Read();
        return uow.Allocations.History(studentId, roomId);
    }

    public int RequestAllocation(int studentId, int roomId, DateTime from)
    {
        var (student, room) = Load(studentId, roomId);
        return approvals.Submit(ActionType.AllocateRoom, $"room-of:{studentId}",
            $"Allocate {student.Name} ({student.RegNo}) to room {room!.RoomNo}", new RoomRequest(studentId, roomId, from.Date));
    }

    public int RequestTransfer(int studentId, int roomId, DateTime lastDay)
    {
        var (student, room) = Load(studentId, roomId);
        return approvals.Submit(ActionType.TransferRoom, $"room-of:{studentId}",
            $"Transfer {student.Name} ({student.RegNo}) to room {room!.RoomNo}", new RoomRequest(studentId, roomId, lastDay.Date));
    }

    public int RequestVacate(int studentId, DateTime lastDay)
    {
        var (student, _) = Load(studentId, null);
        return approvals.Submit(ActionType.VacateRoom, $"room-of:{studentId}",
            $"Vacate {student.Name} ({student.RegNo})", new VacateRequest(studentId, lastDay.Date));
    }

    private (Student, Room?) Load(int studentId, int? roomId)
    {
        session.Require(Role.Supervisor);
        using var uow = db.Read();
        return (Rule.Found(uow.Students.Get(studentId), "The student"),
                roomId is { } id ? Rule.Found(uow.Rooms.Get(id), "The room") : null);
    }
}
