using System.Text.RegularExpressions;
using HostelDesk.Data.Repositories;
using Microsoft.Data.SqlClient;

namespace HostelDesk.Data;

/// <summary>Entry point of the data layer: opens units of work, creates, backs up and restores the database.</summary>
public class Database(string connectionString)
{
    private readonly SqlConnectionStringBuilder _settings = new(connectionString);

    public string Name => _settings.InitialCatalog;

    /// <summary>For reading only.</summary>
    public UnitOfWork Read() => new(_settings.ConnectionString, withTransaction: false);

    /// <summary>For changes. Nothing is saved until Commit is called.</summary>
    public UnitOfWork Begin() => new(_settings.ConnectionString, withTransaction: true);

    /// <summary>Creates the database with its tables the first time the program runs.</summary>
    /// <returns>True when a new database was created.</returns>
    public bool EnsureCreated(bool withSampleData)
    {
        using var master = Open("master");
        using (var check = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @name", master))
        {
            check.Parameters.AddWithValue("@name", Name);
            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            {
                using var existing = Open(Name);
                Run(existing, "IF OBJECT_ID('dbo.AuditLog', 'U') IS NULL CREATE TABLE AuditLog (AuditId INT IDENTITY(1,1) PRIMARY KEY, ActorId INT NULL REFERENCES Users(UserId), Action NVARCHAR(80) NOT NULL, Details NVARCHAR(500) NOT NULL, CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME())");
                return false;
            }
        }
        Run(master, $"CREATE DATABASE {Quote(Name)}");
        try
        {
            using var connection = Open(Name);
            RunScript(connection, "Schema.sql");
            Run(connection, "CREATE TABLE AuditLog (AuditId INT IDENTITY(1,1) PRIMARY KEY, ActorId INT NULL REFERENCES Users(UserId), Action NVARCHAR(80) NOT NULL, Details NVARCHAR(500) NOT NULL, CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME())");
            if (withSampleData) RunScript(connection, "SampleData.sql");
        }
        catch
        {
            Drop();   // never leave a half-built database behind
            throw;
        }
        return true;
    }

    public void Drop()
    {
        SqlConnection.ClearAllPools();
        using var master = Open("master");
        Run(master, $"ALTER DATABASE {Quote(Name)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
        Run(master, $"DROP DATABASE {Quote(Name)}");
    }

    public void Backup(string path)
    {
        using var master = Open("master");
        using var command = new SqlCommand("BACKUP DATABASE @name TO DISK = @path WITH INIT, CHECKSUM", master) { CommandTimeout = 600 };
        command.Parameters.AddWithValue("@name", Name);
        command.Parameters.AddWithValue("@path", path);
        command.ExecuteNonQuery();
    }

    public void Restore(string path)
    {
        SqlConnection.ClearAllPools();
        using var master = Open("master");

        // Refuse a file that is damaged or is not a backup before touching the live data
        using (var verify = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @path WITH CHECKSUM", master) { CommandTimeout = 600 })
        {
            verify.Parameters.AddWithValue("@path", path);
            verify.ExecuteNonQuery();
        }

        Run(master, $"ALTER DATABASE {Quote(Name)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
        try
        {
            using var command = new SqlCommand("RESTORE DATABASE @name FROM DISK = @path WITH REPLACE", master) { CommandTimeout = 600 };
            command.Parameters.AddWithValue("@name", Name);
            command.Parameters.AddWithValue("@path", path);
            command.ExecuteNonQuery();
        }
        finally
        {
            Run(master, $"ALTER DATABASE {Quote(Name)} SET MULTI_USER");
        }
    }

    private SqlConnection Open(string database)
    {
        var settings = new SqlConnectionStringBuilder(_settings.ConnectionString) { InitialCatalog = database };
        var connection = new SqlConnection(settings.ConnectionString);
        connection.Open();
        return connection;
    }

    private static void Run(SqlConnection connection, string sql)
    {
        using var command = new SqlCommand(sql, connection) { CommandTimeout = 120 };
        command.ExecuteNonQuery();
    }

    /// <summary>Runs an embedded script. "GO" is not SQL: it only marks where one batch ends.</summary>
    private static void RunScript(SqlConnection connection, string resource)
    {
        using var stream = typeof(Database).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Script {resource} is missing from the program.");
        using var reader = new StreamReader(stream);
        foreach (var batch in Regex.Split(reader.ReadToEnd(), @"^\s*GO\s*$", RegexOptions.Multiline))
            if (!string.IsNullOrWhiteSpace(batch))
                Run(connection, batch);
    }

    private static string Quote(string identifier) => "[" + identifier.Replace("]", "]]") + "]";
}

/// <summary>One business operation: all repositories below share the same connection and transaction.</summary>
public class UnitOfWork(string connectionString, bool withTransaction) : DbSession(connectionString, withTransaction)
{
    public UserRepository Users => new(this);
    public StudentRepository Students => new(this);
    public RoomRepository Rooms => new(this);
    public AllocationRepository Allocations => new(this);
    public MessRepository Mess => new(this);
    public GateRepository Gate => new(this);
    public LedgerRepository Ledger => new(this);
    public ApprovalRepository Approvals => new(this);
    public ReportRepository Reports => new(this);
    public AuditRepository Audit => new(this);

    /// <summary>The server's clock, so that every PC agrees on what "late" means.</summary>
    public DateTime Now() => Scalar<DateTime>("SELECT SYSDATETIME()");
}
