using System.Data;

namespace HostelDesk.Data.Repositories;

public class UserRepository(DbSession db)
{
    private static User Map(Row r) => new()
    {
        UserId = r.Get<int>("UserId"), Username = r.Get<string>("Username"), FullName = r.Get<string>("FullName"),
        PasswordHash = r.Get<string>("PasswordHash"), Role = r.Get<Role>("Role"), IsActive = r.Get<bool>("IsActive"),
        FailedLogins = r.Get<int>("FailedLogins"), LockedUntil = r.Get<DateTime?>("LockedUntil")
    };

    public User? Find(string username) =>
        db.First("SELECT * FROM Users WHERE Username = @u", Map, ("@u", username));

    public User? Get(int userId) =>
        db.First("SELECT * FROM Users WHERE UserId = @id", Map, ("@id", userId));

    public DataTable List() => db.Table("""
        SELECT UserId, Username, FullName AS [Full Name], Role,
               CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Account,
               LockedUntil AS [Locked Until], CreatedAt AS [Created]
        FROM Users ORDER BY Username
        """);

    public int CountActiveAdmins() =>
        db.Scalar<int>("SELECT COUNT(*) FROM Users WHERE Role = 'Admin' AND IsActive = 1");

    public void Insert(User u, int? createdBy) => db.Execute("""
        INSERT INTO Users (Username, FullName, PasswordHash, Role, IsActive, CreatedBy)
        VALUES (@u, @n, @h, @r, @a, @by)
        """, ("@u", u.Username), ("@n", u.FullName), ("@h", u.PasswordHash), ("@r", u.Role), ("@a", u.IsActive), ("@by", createdBy));

    public void Update(User u) => db.Execute("""
        UPDATE Users SET Username = @u, FullName = @n, Role = @r, IsActive = @a WHERE UserId = @id
        """, ("@u", u.Username), ("@n", u.FullName), ("@r", u.Role), ("@a", u.IsActive), ("@id", u.UserId));

    public void SetPassword(int userId, string hash) => db.Execute("""
        UPDATE Users SET PasswordHash = @h, FailedLogins = 0, LockedUntil = NULL WHERE UserId = @id
        """, ("@h", hash), ("@id", userId));

    public void SetLoginState(int userId, int failedLogins, DateTime? lockedUntil) => db.Execute("""
        UPDATE Users SET FailedLogins = @f, LockedUntil = @l WHERE UserId = @id
        """, ("@f", failedLogins), ("@l", lockedUntil), ("@id", userId));
}
