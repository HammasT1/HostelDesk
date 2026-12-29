using System.Data;
using Microsoft.Data.SqlClient;

namespace HostelDesk.Data;

/// <summary>A database rule (unique, check or foreign key constraint, or trigger) refused the change.</summary>
public class DataRuleException(string message, Exception inner) : Exception(message, inner);

/// <summary>
/// One open connection, optionally with one transaction. Every query in the program goes through
/// these few methods, and all of them take values as parameters (NFR-SE-02).
/// </summary>
public class DbSession : IDisposable
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction? _transaction;

    public DbSession(string connectionString, bool withTransaction)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        if (withTransaction)
            _transaction = _connection.BeginTransaction(IsolationLevel.Serializable);
    }

    /// <summary>Saves everything done in this session. Without it, Dispose rolls everything back.</summary>
    public void Commit() =>
        (_transaction ?? throw new InvalidOperationException("This session is read-only.")).Commit();

    public int Execute(string sql, params (string Name, object? Value)[] args)
    {
        using var command = Command(sql, args);
        return Guard(command.ExecuteNonQuery);
    }

    public T Scalar<T>(string sql, params (string Name, object? Value)[] args)
    {
        using var command = Command(sql, args);
        return Row.To<T>(Guard(command.ExecuteScalar));
    }

    public List<T> List<T>(string sql, Func<Row, T> map, params (string Name, object? Value)[] args)
    {
        using var command = Command(sql, args);
        using var reader = command.ExecuteReader();
        var items = new List<T>();
        while (reader.Read())
            items.Add(map(new Row(reader)));
        return items;
    }

    public T? First<T>(string sql, Func<Row, T> map, params (string Name, object? Value)[] args) where T : class =>
        List(sql, map, args).FirstOrDefault();

    /// <summary>Returns a DataTable, which the grids on the forms can sort and filter.</summary>
    public DataTable Table(string sql, params (string Name, object? Value)[] args)
    {
        using var command = Command(sql, args);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    private SqlCommand Command(string sql, (string Name, object? Value)[] args)
    {
        var command = new SqlCommand(sql, _connection, _transaction);
        foreach (var (name, value) in args)
        {
            var parameter = command.Parameters.AddWithValue(name, value switch
            {
                null => DBNull.Value,
                Enum e => e.ToString(),
                _ => value
            });
            if (value is DateTime) parameter.SqlDbType = SqlDbType.DateTime2;
        }
        return command;
    }

    private static T Guard<T>(Func<T> run)
    {
        try { return run(); }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new DataRuleException("A record with the same details already exists.", ex);
        }
        catch (SqlException ex) when (ex.Number is 547)
        {
            throw new DataRuleException("The database refused this change because it breaks a data rule.", ex);
        }
        catch (SqlException ex) when (ex.Number is 51000)
        {
            throw new DataRuleException(ex.Message, ex);
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();   // rolls back if Commit was not called
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}

/// <summary>Reads one result row by column name and converts the values.</summary>
public readonly struct Row(IDataRecord record)
{
    public T Get<T>(string column) => To<T>(record[column]);

    internal static T To<T>(object? value)
    {
        var type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        if (value is null or DBNull)
            return default(T) is null ? default! : throw new InvalidOperationException("The database returned an unexpected empty value.");
        if (type.IsEnum) return (T)Enum.Parse(type, (string)value);
        return value is T ready ? ready : (T)Convert.ChangeType(value, type);
    }
}
