using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.EncodersDecoders.UriParser;

[Export(typeof(IGuiTool))]
[Name("UriParser")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF4E5',
    GroupName = PredefinedCommonToolGroupNames.EncodersDecoders,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.EncodersDecoders.UriParser.UriParser",
    ShortDisplayTitleResourceName = nameof(UriParser.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(UriParser.LongDisplayTitle),
    DescriptionResourceName = nameof(UriParser.Description),
    AccessibleNameResourceName = nameof(UriParser.AccessibleName),
    SearchKeywordsResourceName = nameof(UriParser.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Text)]
internal sealed class UriParserGuiTool : IGuiTool
{
    private const string JsonLanguage = "json";

    /// <summary>
    /// Whether the input should be parsed as a raw query string instead of a URI.
    /// </summary>
    private static readonly SettingDefinition<bool> queryStringMode
        = new(name: $"{nameof(UriParserGuiTool)}.{nameof(queryStringMode)}", defaultValue: false);

    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Settings,
        Input,
        InfoBar,
        Output
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("uri-parser-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("uri-parser-output");
    private readonly IUIInfoBar _infoBar = InfoBar("uri-parser-info-bar");

    [ImportingConstructor]
    public UriParserGuiTool(ISettingsProvider settingsProvider)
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
                    (GridRow.Settings, Auto),
                    (GridRow.Input, Auto),
                    (GridRow.InfoBar, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Settings,
                        GridColumn.Stretch,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                Label()
                                    .Text(UriParser.ConfigurationTitle),
                                Setting("uri-parser-query-string-mode-setting")
                                    .Icon("FluentSystemIcons", '\uF18D')
                                    .Title(UriParser.QueryStringModeTitle)
                                    .Description(UriParser.QueryStringModeDescription)
                                    .Handle(
                                        _settingsProvider,
                                        queryStringMode,
                                        OnSettingChanged))),
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(UriParser.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable()),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(UriParser.OutputTitle)
                            .Language(JsonLanguage)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Text
            && parsedData is string text)
        {
            _inputText.Text(text);
        }
    }

    private void OnSettingChanged(bool _)
    {
        Parse();
    }

    private void OnInputTextChanged(string _)
    {
        Parse();
    }

    private void Parse()
    {
        string input = _inputText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        UriParserError error = UriParserHelper.TryParse(
            input,
            _settingsProvider.GetSetting(queryStringMode),
            out string? json,
            out string? errorDetail);

        if (error != UriParserError.None || json is null)
        {
            _infoBar.Error();
            _infoBar.Title(UriParser.InvalidInputTitle);
            _infoBar.Description(FormatError(error, errorDetail));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(json);
    }

    private static string FormatError(UriParserError error, string? errorDetail)
    {
        return error switch
        {
            UriParserError.InvalidScheme => string.Format(CultureInfo.CurrentCulture, UriParser.InvalidSchemeMessage, errorDetail),
            UriParserError.InvalidHost => string.Format(CultureInfo.CurrentCulture, UriParser.InvalidHostMessage, errorDetail),
            UriParserError.InvalidPort => string.Format(CultureInfo.CurrentCulture, UriParser.InvalidPortMessage, errorDetail),
            _ => string.Empty
        };
    }
}
