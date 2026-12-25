using DevToys.Tools.Tools.Generators.ConnectionString;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public sealed class ConnectionStringGeneratorGuiToolTests : TestBase
{
    private readonly ConnectionStringGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _hostText;
    private readonly IUISingleLineTextInput _portText;
    private readonly IUISingleLineTextInput _databaseText;
    private readonly IUISingleLineTextInput _userNameText;
    private readonly IUISingleLineTextInput _passwordText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public ConnectionStringGeneratorGuiToolTests()
    {
        _tool = new ConnectionStringGeneratorGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _hostText = (IUISingleLineTextInput)_toolView.GetChildElementById("connection-string-host-input");
        _portText = (IUISingleLineTextInput)_toolView.GetChildElementById("connection-string-port-input");
        _databaseText = (IUISingleLineTextInput)_toolView.GetChildElementById("connection-string-database-input");
        _userNameText = (IUISingleLineTextInput)_toolView.GetChildElementById("connection-string-user-name-input");
        _passwordText = (IUISingleLineTextInput)_toolView.GetChildElementById("connection-string-password-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("connection-string-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("connection-string-info-bar");
    }

    private IUISelectDropDownList ProviderOptions
        => (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("connection-string-provider-setting")).InteractiveElement;

    [Fact]
    public void GenerateSqlServerConnectionString()
    {
        _hostText.Text("db.example.com");
        _portText.Text("1433");
        _databaseText.Text("Orders");
        _userNameText.Text("sa");
        _passwordText.Text("P@ssw0rd");

        _outputText.Text.Should().Be("Server=db.example.com,1433;Database=Orders;User Id=sa;Password=P@ssw0rd;");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void GenerateSqlServerConnectionStringWithoutPort()
    {
        _hostText.Text("localhost");
        _databaseText.Text("App");

        _outputText.Text.Should().Be("Server=localhost;Database=App;");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SwitchProviderUpdatesOutput()
    {
        _hostText.Text("db.local");
        _databaseText.Text("shop");
        _userNameText.Text("app");
        _passwordText.Text("secret");

        ProviderOptions.Select(1);
        _outputText.Text.Should().Be("Host=db.local;Port=5432;Database=shop;Username=app;Password=secret");

        ProviderOptions.Select(2);
        _outputText.Text.Should().Be("Server=db.local;Port=3306;Database=shop;User ID=app;Password=secret;");

        ProviderOptions.Select(3);
        _outputText.Text.Should().Be("Data Source=db.local:1521/shop;User Id=app;Password=secret;");

        ProviderOptions.Select(4);
        _outputText.Text.Should().Be("Data Source=shop");

        ProviderOptions.Select(0);
        _outputText.Text.Should().Be("Server=db.local;Database=shop;User Id=app;Password=secret;");
    }

    [Fact]
    public void ShowErrorWhenHostIsMissing()
    {
        _infoBar.IsOpened.Should().BeFalse();

        _databaseText.Text("App");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot generate connection string");
        _infoBar.Description.Should().Be("Host or server name is required.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorWhenDatabaseIsMissing()
    {
        _hostText.Text("localhost");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Description.Should().Be("Database name is required.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorWhenPortIsInvalid()
    {
        _hostText.Text("localhost");
        _portText.Text("70000");
        _databaseText.Text("App");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Description.Should().Be("Port must be a number between 1 and 65535.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowSqliteFileError()
    {
        ProviderOptions.Select(4);
        _hostText.Text("ignored");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Description.Should().Be("Database file path is required.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ClearInfoBarWhenErrorIsFixed()
    {
        _databaseText.Text("App");
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _hostText.Text("localhost");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("Server=localhost;Database=App;");
    }

    [Fact]
    public void ClearOutputWhenAllInputsAreEmptied()
    {
        _hostText.Text("localhost");
        _databaseText.Text("App");
        _outputText.Text.Should().NotBeEmpty();

        _hostText.Text(string.Empty);
        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().BeEmpty();

        _databaseText.Text(string.Empty);
        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().BeEmpty();
    }
}
