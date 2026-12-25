using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

internal enum ConnectionStringProvider
{
    SqlServer,
    PostgreSql,
    MySql,
    Oracle,
    Sqlite
}

internal enum ConnectionStringError
{
    None,
    MissingHost,
    MissingDatabase,
    InvalidPort
}

internal sealed class ConnectionStringOptions
{
    public ConnectionStringProvider Provider { get; init; }

    public string? Host { get; init; }

    public string? Port { get; init; }

    public string? Database { get; init; }

    public string? UserName { get; init; }

    public string? Password { get; init; }
}

/// <summary>
/// Builds ADO.NET style connection strings for common database engines.
/// </summary>
internal static class ConnectionStringHelper
{
    internal const int DefaultSqlServerPort = 1433;

    internal const int DefaultPostgreSqlPort = 5432;

    internal const int DefaultMySqlPort = 3306;

    internal const int DefaultOraclePort = 1521;

    /// <summary>
    /// Generates a connection string for the given provider and fields.
    /// </summary>
    /// <returns><see cref="ConnectionStringError.None"/> on success, otherwise the validation error.</returns>
    internal static ConnectionStringError TryGenerate(ConnectionStringOptions options, out string connectionString)
    {
        connectionString = string.Empty;

        string host = options.Host?.Trim() ?? string.Empty;
        string portText = options.Port?.Trim() ?? string.Empty;
        string database = options.Database?.Trim() ?? string.Empty;
        string userName = options.UserName ?? string.Empty;
        string password = options.Password ?? string.Empty;

        if (options.Provider == ConnectionStringProvider.Sqlite)
        {
            if (database.Length == 0)
            {
                return ConnectionStringError.MissingDatabase;
            }

            connectionString = "Data Source=" + Quote(database);
            return ConnectionStringError.None;
        }

        if (host.Length == 0)
        {
            return ConnectionStringError.MissingHost;
        }

        if (database.Length == 0)
        {
            return ConnectionStringError.MissingDatabase;
        }

        int port;
        if (portText.Length == 0)
        {
            port = GetDefaultPort(options.Provider);
        }
        else if (!int.TryParse(portText, NumberStyles.None, CultureInfo.InvariantCulture, out port)
            || port < 1
            || port > 65535)
        {
            return ConnectionStringError.InvalidPort;
        }

        connectionString = options.Provider switch
        {
            ConnectionStringProvider.SqlServer => BuildSqlServer(host, portText.Length == 0 ? null : port, database, userName, password),
            ConnectionStringProvider.PostgreSql => BuildPostgreSql(host, port, database, userName, password),
            ConnectionStringProvider.MySql => BuildMySql(host, port, database, userName, password),
            ConnectionStringProvider.Oracle => BuildOracle(host, port, database, userName, password),
            _ => string.Empty
        };

        return ConnectionStringError.None;
    }

    internal static int GetDefaultPort(ConnectionStringProvider provider)
    {
        return provider switch
        {
            ConnectionStringProvider.SqlServer => DefaultSqlServerPort,
            ConnectionStringProvider.PostgreSql => DefaultPostgreSqlPort,
            ConnectionStringProvider.MySql => DefaultMySqlPort,
            ConnectionStringProvider.Oracle => DefaultOraclePort,
            _ => 0
        };
    }

    private static string BuildSqlServer(string host, int? port, string database, string userName, string password)
    {
        var builder = new StringBuilder();
        builder.Append("Server=").Append(Quote(port.HasValue ? host + "," + port.Value.ToString(CultureInfo.InvariantCulture) : host));
        builder.Append(";Database=").Append(Quote(database));
        AppendIfNotEmpty(builder, "User Id", userName);
        AppendIfNotEmpty(builder, "Password", password);
        builder.Append(';');
        return builder.ToString();
    }

    private static string BuildPostgreSql(string host, int port, string database, string userName, string password)
    {
        var builder = new StringBuilder();
        builder.Append("Host=").Append(Quote(host));
        builder.Append(";Port=").Append(port.ToString(CultureInfo.InvariantCulture));
        builder.Append(";Database=").Append(Quote(database));
        AppendIfNotEmpty(builder, "Username", userName);
        AppendIfNotEmpty(builder, "Password", password);
        return builder.ToString();
    }

    private static string BuildMySql(string host, int port, string database, string userName, string password)
    {
        var builder = new StringBuilder();
        builder.Append("Server=").Append(Quote(host));
        builder.Append(";Port=").Append(port.ToString(CultureInfo.InvariantCulture));
        builder.Append(";Database=").Append(Quote(database));
        AppendIfNotEmpty(builder, "User ID", userName);
        AppendIfNotEmpty(builder, "Password", password);
        builder.Append(';');
        return builder.ToString();
    }

    private static string BuildOracle(string host, int port, string database, string userName, string password)
    {
        var builder = new StringBuilder();
        builder.Append("Data Source=")
            .Append(Quote(host + ":" + port.ToString(CultureInfo.InvariantCulture) + "/" + database));
        AppendIfNotEmpty(builder, "User Id", userName);
        AppendIfNotEmpty(builder, "Password", password);
        builder.Append(';');
        return builder.ToString();
    }

    private static void AppendIfNotEmpty(StringBuilder builder, string key, string value)
    {
        if (value.Length > 0)
        {
            builder.Append(';').Append(key).Append('=').Append(Quote(value));
        }
    }

    /// <summary>
    /// Quotes a connection string value when it contains characters that would otherwise break parsing.
    /// </summary>
    private static string Quote(string value)
    {
        if (value.Length == 0)
        {
            return string.Empty;
        }

        bool needsQuotes
            = value.IndexOfAny(new[] { ';', '"', '\'' }) >= 0
            || char.IsWhiteSpace(value[0])
            || char.IsWhiteSpace(value[^1]);

        if (!needsQuotes)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
