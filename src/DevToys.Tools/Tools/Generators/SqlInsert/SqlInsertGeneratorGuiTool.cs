using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Generators.SqlInsert;

[Export(typeof(IGuiTool))]
[Name("SqlInsertGenerator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF75D',
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Generators.SqlInsert.SqlInsertGenerator",
    ShortDisplayTitleResourceName = nameof(SqlInsertGenerator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(SqlInsertGenerator.LongDisplayTitle),
    DescriptionResourceName = nameof(SqlInsertGenerator.Description),
    AccessibleNameResourceName = nameof(SqlInsertGenerator.AccessibleName),
    SearchKeywordsResourceName = nameof(SqlInsertGenerator.SearchKeywords))]
internal sealed class SqlInsertGeneratorGuiTool : IGuiTool
{
    private static readonly SettingDefinition<SqlInsertDelimiter> delimiter
        = new(
            name: $"{nameof(SqlInsertGeneratorGuiTool)}.{nameof(delimiter)}",
            defaultValue: SqlInsertDelimiter.Auto);

    private static readonly SettingDefinition<SqlInsertMode> mode
        = new(
            name: $"{nameof(SqlInsertGeneratorGuiTool)}.{nameof(mode)}",
            defaultValue: SqlInsertMode.SingleStatement);

    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Configuration,
        Input,
        Output,
        InfoBar
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUISingleLineTextInput _tableText = SingleLineTextInput("sql-insert-table-input");
    private readonly IUISingleLineTextInput _columnsText = SingleLineTextInput("sql-insert-columns-input");
    private readonly IUISingleLineTextInput _maxRowsText = SingleLineTextInput("sql-insert-max-rows-input");
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("sql-insert-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("sql-insert-output");
    private readonly IUIInfoBar _infoBar = InfoBar("sql-insert-info-bar");

    [ImportingConstructor]
    public SqlInsertGeneratorGuiTool(ISettingsProvider settingsProvider)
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
                    (GridRow.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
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
                                Label().Text(SqlInsertGenerator.ConfigurationTitle),
                                _tableText
                                    .Title(SqlInsertGenerator.TableTitle)
                                    .OnTextChanged(OnInputChanged),
                                _columnsText
                                    .Title(SqlInsertGenerator.ColumnsTitle)
                                    .OnTextChanged(OnInputChanged),
                                Setting("sql-insert-delimiter-setting")
                                    .Icon("FluentSystemIcons", '\uF75D')
                                    .Title(SqlInsertGenerator.DelimiterTitle)
                                    .Description(SqlInsertGenerator.DelimiterDescription)
                                    .Handle(
                                        _settingsProvider,
                                        delimiter,
                                        OnSettingChanged,
                                        Item(SqlInsertGenerator.DelimiterAuto, SqlInsertDelimiter.Auto),
                                        Item(SqlInsertGenerator.DelimiterComma, SqlInsertDelimiter.Comma),
                                        Item(SqlInsertGenerator.DelimiterTab, SqlInsertDelimiter.Tab)),
                                Setting("sql-insert-mode-setting")
                                    .Icon("FluentSystemIcons", '\uF75D')
                                    .Title(SqlInsertGenerator.ModeTitle)
                                    .Description(SqlInsertGenerator.ModeDescription)
                                    .Handle(
                                        _settingsProvider,
                                        mode,
                                        OnSettingChanged,
                                        Item(SqlInsertGenerator.ModeMultiRow, SqlInsertMode.SingleStatement),
                                        Item(SqlInsertGenerator.ModeOnePerRow, SqlInsertMode.OnePerRow)),
                                _maxRowsText
                                    .Title(SqlInsertGenerator.MaxRowsTitle)
                                    .OnTextChanged(OnInputChanged))),
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(SqlInsertGenerator.InputTitle)
                            .OnTextChanged(OnInputChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(SqlInsertGenerator.OutputTitle)
                            .ReadOnly()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnSettingChanged(SqlInsertDelimiter value)
    {
        Recalculate();
    }

    private void OnSettingChanged(SqlInsertMode value)
    {
        Recalculate();
    }

    private void OnInputChanged(string value)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        string tableName = _tableText.Text ?? string.Empty;
        string columns = _columnsText.Text ?? string.Empty;
        string maxRows = _maxRowsText.Text ?? string.Empty;
        string input = _inputText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(tableName)
            && string.IsNullOrWhiteSpace(columns)
            && string.IsNullOrWhiteSpace(maxRows)
            && string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        int maxRowsPerStatement = SqlInsertHelper.DefaultMaxRowsPerStatement;
        if (!string.IsNullOrWhiteSpace(maxRows))
        {
            if (!int.TryParse(maxRows.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out maxRowsPerStatement)
                || maxRowsPerStatement <= 0)
            {
                ShowError(SqlInsertError.InvalidMaxRows);
                return;
            }
        }

        var options = new SqlInsertOptions
        {
            Delimiter = _settingsProvider.GetSetting(delimiter),
            Mode = _settingsProvider.GetSetting(mode),
            TableName = tableName,
            Columns = columns,
            Input = input,
            MaxRowsPerStatement = maxRowsPerStatement
        };

        SqlInsertError error = SqlInsertHelper.TryGenerate(options, out string sql);
        if (error != SqlInsertError.None)
        {
            ShowError(error);
            return;
        }

        _infoBar.Close();
        _outputText.Text(sql);
    }

    private void ShowError(SqlInsertError error)
    {
        _infoBar.Error();
        _infoBar.Title(SqlInsertGenerator.InvalidInputTitle);
        _infoBar.Description(GetErrorMessage(error));
        _infoBar.Open();
        _outputText.Text(string.Empty);
    }

    private static string GetErrorMessage(SqlInsertError error)
    {
        return error switch
        {
            SqlInsertError.MissingTableName => SqlInsertGenerator.MissingTableNameMessage,
            SqlInsertError.MissingInput => SqlInsertGenerator.MissingInputMessage,
            SqlInsertError.InconsistentColumnCount => SqlInsertGenerator.InconsistentColumnCountMessage,
            SqlInsertError.ColumnCountMismatch => SqlInsertGenerator.ColumnCountMismatchMessage,
            SqlInsertError.EmptyColumnName => SqlInsertGenerator.EmptyColumnNameMessage,
            SqlInsertError.InvalidMaxRows => SqlInsertGenerator.InvalidMaxRowsMessage,
            _ => string.Empty
        };
    }
}
