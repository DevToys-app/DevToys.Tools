using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class ConnectionStringHelperTests
{
    [Fact]
    public void SqlServerShouldOmitPortByDefault()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.SqlServer,
                Host = "localhost",
                Database = "AppDb"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=localhost;Database=AppDb;");
    }

    [Fact]
    public void SqlServerShouldIncludePortAndCredentials()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.SqlServer,
                Host = "db.example.com",
                Port = "1433",
                Database = "Orders",
                UserName = "sa",
                Password = "P@ssw0rd"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=db.example.com,1433;Database=Orders;User Id=sa;Password=P@ssw0rd;");
    }

    [Fact]
    public void SqlServerShouldKeepInstanceNameAndCustomPort()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.SqlServer,
                Host = "db\\SQLEXPRESS",
                Port = "1500",
                Database = "App",
                UserName = "app"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=db\\SQLEXPRESS,1500;Database=App;User Id=app;");
    }

    [Fact]
    public void SqlServerShouldAllowPasswordWithoutUserName()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.SqlServer,
                Host = "localhost",
                Database = "App",
                Password = "secret"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=localhost;Database=App;Password=secret;");
    }

    [Fact]
    public void PostgreSqlShouldUseDefaultPort()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.PostgreSql,
                Host = "pg.local",
                Database = "shop"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Host=pg.local;Port=5432;Database=shop");
    }

    [Fact]
    public void PostgreSqlShouldIncludePortAndCredentials()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.PostgreSql,
                Host = "pg.local",
                Port = "6543",
                Database = "shop",
                UserName = "postgres",
                Password = "secret"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Host=pg.local;Port=6543;Database=shop;Username=postgres;Password=secret");
    }

    [Fact]
    public void MySqlShouldUseDefaultPort()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.MySql,
                Host = "mysql.local",
                Database = "shop"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=mysql.local;Port=3306;Database=shop;");
    }

    [Fact]
    public void MySqlShouldIncludePortAndCredentials()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.MySql,
                Host = "mysql.local",
                Port = "3307",
                Database = "shop",
                UserName = "root",
                Password = "toor"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=mysql.local;Port=3307;Database=shop;User ID=root;Password=toor;");
    }

    [Fact]
    public void OracleShouldUseDefaultPort()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.Oracle,
                Host = "ora.local",
                Database = "XEPDB1"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Data Source=ora.local:1521/XEPDB1;");
    }

    [Fact]
    public void OracleShouldIncludePortAndCredentials()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.Oracle,
                Host = "ora.local",
                Port = "1522",
                Database = "XEPDB1",
                UserName = "system",
                Password = "oracle"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Data Source=ora.local:1522/XEPDB1;User Id=system;Password=oracle;");
    }

    [Fact]
    public void SqliteShouldUseDatabasePathOnly()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.Sqlite,
                Host = "ignored",
                Port = "not a port",
                Database = "data/app.db",
                UserName = "someone",
                Password = "secret"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Data Source=data/app.db");
    }

    [Fact]
    public void SqliteShouldKeepSpacesInsideRelativePath()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.Sqlite,
                Database = "C:\\Users\\me\\My App\\data.db"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Data Source=C:\\Users\\me\\My App\\data.db");
    }

    [Theory]
    [InlineData("a;b", "Server=localhost;Database=App;User Id=sa;Password=\"a;b\";")]
    [InlineData("pa\"ss", "Server=localhost;Database=App;User Id=sa;Password=\"pa\"\"ss\";")]
    [InlineData("it's", "Server=localhost;Database=App;User Id=sa;Password=\"it's\";")]
    [InlineData(" secret ", "Server=localhost;Database=App;User Id=sa;Password=\" secret \";")]
    [InlineData("my secret", "Server=localhost;Database=App;User Id=sa;Password=my secret;")]
    public void SqlServerShouldQuotePasswordOnlyWhenNeeded(string password, string expected)
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.SqlServer,
                Host = "localhost",
                Database = "App",
                UserName = "sa",
                Password = password
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be(expected);
    }

    [Fact]
    public void ShouldQuoteHostAndDatabaseWhenNeeded()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.PostgreSql,
                Host = "pg;local",
                Database = "my db"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Host=\"pg;local\";Port=5432;Database=my db");
    }

    [Fact]
    public void ShouldTrimHostPortAndDatabaseButNotCredentials()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.MySql,
                Host = "  mysql.local  ",
                Port = " 3308 ",
                Database = "  shop  ",
                UserName = " root ",
                Password = " pass "
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Server=mysql.local;Port=3308;Database=shop;User ID=\" root \";Password=\" pass \";");
    }

    [Theory]
    [InlineData((int)ConnectionStringProvider.SqlServer)]
    [InlineData((int)ConnectionStringProvider.PostgreSql)]
    [InlineData((int)ConnectionStringProvider.MySql)]
    [InlineData((int)ConnectionStringProvider.Oracle)]
    public void ShouldFailWhenHostIsMissing(int providerValue)
    {
        var provider = (ConnectionStringProvider)providerValue;

        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = provider,
                Host = "   ",
                Database = "App"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.MissingHost);
        connectionString.Should().BeEmpty();
    }

    [Fact]
    public void ShouldFailWhenNullOptionsFieldsAreUsed()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.PostgreSql
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.MissingHost);
        connectionString.Should().BeEmpty();
    }

    [Theory]
    [InlineData((int)ConnectionStringProvider.SqlServer)]
    [InlineData((int)ConnectionStringProvider.PostgreSql)]
    [InlineData((int)ConnectionStringProvider.MySql)]
    [InlineData((int)ConnectionStringProvider.Oracle)]
    public void ShouldFailWhenDatabaseIsMissing(int providerValue)
    {
        var provider = (ConnectionStringProvider)providerValue;

        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = provider,
                Host = "localhost",
                Database = "  "
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.MissingDatabase);
        connectionString.Should().BeEmpty();
    }

    [Fact]
    public void SqliteShouldFailWhenDatabasePathIsMissing()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.Sqlite,
                Host = "ignored",
                Database = "   "
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.MissingDatabase);
        connectionString.Should().BeEmpty();
    }

    [Theory]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("80.5")]
    [InlineData("1,5")]
    [InlineData("+80")]
    [InlineData("0x50")]
    public void ShouldRejectInvalidPorts(string port)
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.MySql,
                Host = "localhost",
                Port = port,
                Database = "App"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.InvalidPort);
        connectionString.Should().BeEmpty();
    }

    [Theory]
    [InlineData("1", "Server=localhost;Port=1;Database=App;")]
    [InlineData("65535", "Server=localhost;Port=65535;Database=App;")]
    public void ShouldAcceptPortBoundaries(string port, string expected)
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.MySql,
                Host = "localhost",
                Port = port,
                Database = "App"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be(expected);
    }

    [Fact]
    public void WhitespacePortShouldUseDefaultPort()
    {
        ConnectionStringError error = ConnectionStringHelper.TryGenerate(
            new ConnectionStringOptions
            {
                Provider = ConnectionStringProvider.PostgreSql,
                Host = "pg.local",
                Port = "   ",
                Database = "app"
            },
            out string connectionString);

        error.Should().Be(ConnectionStringError.None);
        connectionString.Should().Be("Host=pg.local;Port=5432;Database=app");
    }

    [Theory]
    [InlineData((int)ConnectionStringProvider.SqlServer, 1433)]
    [InlineData((int)ConnectionStringProvider.PostgreSql, 5432)]
    [InlineData((int)ConnectionStringProvider.MySql, 3306)]
    [InlineData((int)ConnectionStringProvider.Oracle, 1521)]
    [InlineData((int)ConnectionStringProvider.Sqlite, 0)]
    public void GetDefaultPortShouldReturnProviderDefault(int providerValue, int expected)
    {
        ConnectionStringHelper.GetDefaultPort((ConnectionStringProvider)providerValue).Should().Be(expected);
    }
}
