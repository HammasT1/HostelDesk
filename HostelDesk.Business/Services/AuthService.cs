namespace HostelDesk.Business;

/// <summary>Login, lockout and passwords. The only service that works without a logged-in user.</summary>
public class AuthService(Database db)
{
    public const int MaxFailedLogins = 5;
    public const int LockMinutes = 15;

    public void Register(string username, string fullName, string password)
    {
        username = Rule.Text(username, "Username", 50).ToLowerInvariant();
        fullName = Rule.Text(fullName, "Full name", 100);
        Rule.Check(!username.Any(char.IsWhiteSpace), "A username cannot contain spaces.");
        CheckStrength(password);

        using var uow = db.Begin();
        Rule.Check(uow.Users.Find(username) is null, "That username is already taken.");
        uow.Users.Insert(new User
        {
            Username = username,
            FullName = fullName,
            PasswordHash = Hash(password),
            Role = Role.Supervisor,
            IsActive = true
        }, createdBy: null);
        uow.Audit.Write(null, "Signup", $"New account registered: {username}");
        uow.Commit();
    }

    public Session Login(string username, string password)
    {
        const string wrong = "The username or password is wrong.";
        using var uow = db.Begin();
        var user = uow.Users.Find(username.Trim()) ?? throw new BusinessException(wrong);
        var now = uow.Now();

        if (user.LockedUntil > now)
            throw new BusinessException($"This account is locked until {user.LockedUntil:HH:mm} because of too many failed logins.");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            var failed = user.FailedLogins + 1;
            var locked = failed >= MaxFailedLogins;
            uow.Users.SetLoginState(user.UserId, locked ? 0 : failed, locked ? now.AddMinutes(LockMinutes) : null);
            uow.Commit();
            throw new BusinessException(locked ? $"Too many failed logins. The account is locked for {LockMinutes} minutes." : wrong);
        }

        Rule.Check(user.IsActive, "This account has been deactivated. Please contact the Admin.");
        uow.Users.SetLoginState(user.UserId, 0, null);
        uow.Commit();
        return new Session(user.UserId, user.Username, user.FullName, user.Role);
    }

    public void ChangePassword(Session session, string current, string replacement)
    {
        CheckStrength(replacement);
        using var uow = db.Begin();
        var user = Rule.Found(uow.Users.Get(session.UserId), "Your account");
        Rule.Check(BCrypt.Net.BCrypt.Verify(current, user.PasswordHash), "The current password is wrong.");
        Rule.Check(current != replacement, "The new password must be different from the current one.");
        uow.Users.SetPassword(user.UserId, Hash(replacement));
        uow.Commit();
    }

    internal static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, 11);

    internal static void CheckStrength(string password)
    {
        Rule.Check(password.Length >= 8 && password.Any(char.IsLetter) && password.Any(char.IsDigit),
            "A password needs at least 8 characters, with letters and digits.");
        Rule.Check(System.Text.Encoding.UTF8.GetByteCount(password) <= 72, "The password is too long.");   // BCrypt limit
    }
}

/// <summary>User accounts, for the Admin only.</summary>
public class UserService(Database db, Session session)
{
    public DataTable List()
    {
        session.Require(Role.Admin);
        using var uow = db.Read();
        return uow.Users.List();
    }

    public User Get(int userId)
    {
        session.Require(Role.Admin);
        using var uow = db.Read();
        return Rule.Found(uow.Users.Get(userId), "The user");
    }

    /// <summary>Adds the user when UserId is 0, otherwise updates it. The password is optional on update.</summary>
    public void Save(User user, string? password)
    {
        session.Require(Role.Admin);
        user.Username = Rule.Text(user.Username, "Username", 50).ToLowerInvariant();
        user.FullName = Rule.Text(user.FullName, "Full name", 100);
        Rule.Check(!user.Username.Any(char.IsWhiteSpace), "A username cannot contain spaces.");

        using var uow = db.Begin();
        var same = uow.Users.Find(user.Username);
        Rule.Check(same is null || same.UserId == user.UserId, "That username is already taken.");

        if (user.UserId == 0)
        {
            AuthService.CheckStrength(password ?? "");
            user.PasswordHash = AuthService.Hash(password!);
            uow.Users.Insert(user, session.UserId);
        }
        else
        {
            Rule.Check(user.UserId != session.UserId || (user.IsActive && user.Role == Role.Admin),
                "You cannot deactivate your own account or change your own role.");
            uow.Users.Update(user);
            if (!string.IsNullOrEmpty(password))
            {
                AuthService.CheckStrength(password);
                uow.Users.SetPassword(user.UserId, AuthService.Hash(password));   // also unlocks the account
            }
        }
        uow.Commit();
    }

    public void Unlock(int userId)
    {
        session.Require(Role.Admin);
        using var uow = db.Begin();
        uow.Users.SetLoginState(userId, 0, null);
        uow.Commit();
    }

    public void ResetPassword(int userId, string password)
    {
        session.Require(Role.Admin);
        AuthService.CheckStrength(password);
        using var uow = db.Begin();
        Rule.Found(uow.Users.Get(userId), "The user");
        uow.Users.SetPassword(userId, AuthService.Hash(password));
        uow.Audit.Write(session.UserId, "Password reset", $"Password reset for user ID {userId}");
        uow.Commit();
    }
}
