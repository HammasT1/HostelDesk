global using System.Data;
global using HostelDesk.Data;

namespace HostelDesk.Business;

/// <summary>A business rule was broken. The message is written for the user and shown as it is.</summary>
public class BusinessException(string message) : Exception(message);

/// <summary>The user's role may not do this.</summary>
public class AccessDeniedException() : BusinessException("Your role is not allowed to do this.");

/// <summary>The logged-in user. Every service receives it and checks it before doing anything (NFR-SE-01).</summary>
public record Session(int UserId, string Username, string FullName, Role Role)
{
    public bool Is(params Role[] roles) => roles.Contains(Role);

    public void Require(params Role[] roles)
    {
        if (!Is(roles)) throw new AccessDeniedException();
    }
}

/// <summary>Hostel settings from appsettings.json.</summary>
public class HostelSettings
{
    public string HostelName { get; set; } = "HostelDesk Boys Hostel";
    /// <summary>Late-return fine for every started hour.</summary>
    public decimal LateFinePerHour { get; set; } = 100;
    public decimal LateFineMaximum { get; set; } = 1000;
    public int IdleLockMinutes { get; set; } = 15;
}

public static class Rule
{
    public static void Check(bool ok, string message)
    {
        if (!ok) throw new BusinessException(message);
    }

    public static T Found<T>(T? item, string what) where T : class =>
        item ?? throw new BusinessException($"{what} was not found.");

    public static string Text(string? value, string field, int maxLength)
    {
        var text = (value ?? "").Trim();
        Check(text.Length > 0, $"{field} is required.");
        Check(text.Length <= maxLength, $"{field} can have at most {maxLength} characters.");
        return text;
    }

    public static decimal Money(decimal amount, string field = "The amount")
    {
        Check(amount > 0, $"{field} must be more than zero.");
        Check(amount <= 9_999_999, $"{field} is too large.");
        Check(decimal.Round(amount, 2) == amount, $"{field} can have at most two decimals.");
        return amount;
    }
}

/// <summary>A billing month. Stored as yyyy-MM.</summary>
public readonly record struct BillingMonth(int Year, int Month)
{
    public static BillingMonth Of(DateTime date) => new(date.Year, date.Month);
    public DateTime FirstDay => new(Year, Month, 1);
    public DateTime LastDay => FirstDay.AddMonths(1).AddDays(-1);
    public int Days => DateTime.DaysInMonth(Year, Month);
    public string Key => $"{Year:D4}-{Month:D2}";
    public string Label => FirstDay.ToString("MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>Creates all services for the logged-in user, so that the forms have one object to work with.</summary>
public class AppServices
{
    public AppServices(Database database, Session session, HostelSettings settings)
    {
        Session = session;
        Settings = settings;
        Auth = new AuthService(database);
        Users = new UserService(database, session);
        Approvals = new ApprovalService(database, session);
        Allocations = new AllocationService(database, session, Approvals);
        Mess = new MessService(database, session, Approvals);
        GatePasses = new GatePassService(database, session, Approvals, settings);
        Ledger = new LedgerService(database, session, Approvals);
        Reports = new ReportService(database, session, Approvals);
        Backups = new BackupService(database, session);
        Audit = new AuditService(database, session);
    }

    public Session Session { get; }
    public HostelSettings Settings { get; }
    public AuthService Auth { get; }
    public UserService Users { get; }
    public ApprovalService Approvals { get; }
    public AllocationService Allocations { get; }
    public MessService Mess { get; }
    public GatePassService GatePasses { get; }
    public LedgerService Ledger { get; }
    public ReportService Reports { get; }
    public BackupService Backups { get; }
    public AuditService Audit { get; }
}
