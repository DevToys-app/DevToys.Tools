using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Generators.ConnectionString;

[Export(typeof(IGuiTool))]
[Name("ConnectionStringGenerator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE466',
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Generators.ConnectionString.ConnectionStringGenerator",
    ShortDisplayTitleResourceName = nameof(ConnectionStringGenerator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(ConnectionStringGenerator.LongDisplayTitle),
    DescriptionResourceName = nameof(ConnectionStringGenerator.Description),
    AccessibleNameResourceName = nameof(ConnectionStringGenerator.AccessibleName),
    SearchKeywordsResourceName = nameof(ConnectionStringGenerator.SearchKeywords))]
internal sealed class ConnectionStringGeneratorGuiTool : IGuiTool
{
    private static readonly SettingDefinition<ConnectionStringProvider> provider
        = new(
            name: $"{nameof(ConnectionStringGeneratorGuiTool)}.{nameof(provider)}",
            defaultValue: ConnectionStringProvider.SqlServer);

    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Configuration,
        Output,
        InfoBar
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUISingleLineTextInput _hostText = SingleLineTextInput("connection-string-host-input");
    private readonly IUISingleLineTextInput _portText = SingleLineTextInput("connection-string-port-input");
    private readonly IUISingleLineTextInput _databaseText = SingleLineTextInput("connection-string-database-input");
    private readonly IUISingleLineTextInput _userNameText = SingleLineTextInput("connection-string-user-name-input");
    private readonly IUIPasswordInput _passwordText = PasswordInput("connection-string-password-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("connection-string-output");
    private readonly IUIInfoBar _infoBar = InfoBar("connection-string-info-bar");

    [ImportingConstructor]
    public ConnectionStringGeneratorGuiTool(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Configuration, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.InfoBar, Auto))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Configuration,
                        GridColumn.Stretch,
                        Stack()
                            .Vertical()
                            .LargeSpacing()
                            .WithChildren(
                                Label().Text(ConnectionStringGenerator.ConfigurationTitle),
                                Setting("connection-string-provider-setting")
                                    .Icon("FluentSystemIcons", '\uE466')
                                    .Title(ConnectionStringGenerator.ProviderTitle)
                                    .Description(ConnectionStringGenerator.ProviderDescription)
                                    .Handle(
                                        _settingsProvider,
                                        provider,
                                        OnSettingChanged,
                                        Item(ConnectionStringGenerator.ProviderSqlServer, ConnectionStringProvider.SqlServer),
                                        Item(ConnectionStringGenerator.ProviderPostgreSql, ConnectionStringProvider.PostgreSql),
                                        Item(ConnectionStringGenerator.ProviderMySql, ConnectionStringProvider.MySql),
                                        Item(ConnectionStringGenerator.ProviderOracle, ConnectionStringProvider.Oracle),
                                        Item(ConnectionStringGenerator.ProviderSqlite, ConnectionStringProvider.Sqlite)),
                                _hostText
                                    .Title(ConnectionStringGenerator.HostTitle)
                                    .OnTextChanged(OnInputChanged),
                                _portText
                                    .Title(ConnectionStringGenerator.PortTitle)
                                    .OnTextChanged(OnInputChanged),
                                _databaseText
                                    .Title(ConnectionStringGenerator.DatabaseTitle)
                                    .OnTextChanged(OnInputChanged),
                                _userNameText
                                    .Title(ConnectionStringGenerator.UserNameTitle)
                                    .OnTextChanged(OnInputChanged),
                                _passwordText
                                    .Title(ConnectionStringGenerator.PasswordTitle)
                                    .OnTextChanged(OnInputChanged))),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(ConnectionStringGenerator.OutputTitle)
                            .ReadOnly()
                            .Extendable()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnSettingChanged(ConnectionStringProvider value)
    {
        Recalculate();
    }

    private void OnInputChanged(string value)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        string host = _hostText.Text ?? string.Empty;
        string port = _portText.Text ?? string.Empty;
        string database = _databaseText.Text ?? string.Empty;
        string userName = _userNameText.Text ?? string.Empty;
        string password = _passwordText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(host)
            && string.IsNullOrWhiteSpace(port)
            && string.IsNullOrWhiteSpace(database)
            && string.IsNullOrWhiteSpace(userName)
            && string.IsNullOrWhiteSpace(password))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        var options = new ConnectionStringOptions
        {
            Provider = _settingsProvider.GetSetting(provider),
            Host = host,
            Port = port,
            Database = database,
            UserName = userName,
            Password = password
        };

        ConnectionStringError error = ConnectionStringHelper.TryGenerate(options, out string connectionString);
        if (error != ConnectionStringError.None)
        {
            _infoBar.Error();
            _infoBar.Title(ConnectionStringGenerator.InvalidInputTitle);
            _infoBar.Description(GetErrorMessage(error, options.Provider));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(connectionString);
    }

    private static string GetErrorMessage(ConnectionStringError error, ConnectionStringProvider currentProvider)
    {
        return error switch
        {
            ConnectionStringError.MissingHost => ConnectionStringGenerator.MissingHostMessage,
            ConnectionStringError.MissingDatabase => currentProvider == ConnectionStringProvider.Sqlite
                ? ConnectionStringGenerator.MissingDatabaseFileMessage
                : ConnectionStringGenerator.MissingDatabaseMessage,
            ConnectionStringError.InvalidPort => ConnectionStringGenerator.InvalidPortMessage,
            _ => string.Empty
        };
    }
}
