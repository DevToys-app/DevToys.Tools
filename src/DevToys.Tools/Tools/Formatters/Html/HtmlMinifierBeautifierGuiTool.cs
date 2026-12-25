using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Formatters.Html;

[Export(typeof(IGuiTool))]
[Name("HtmlMinifierBeautifier")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF2EF',
    GroupName = PredefinedCommonToolGroupNames.Formatters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Formatters.Html.HtmlMinifierBeautifier",
    ShortDisplayTitleResourceName = nameof(HtmlMinifierBeautifier.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(HtmlMinifierBeautifier.LongDisplayTitle),
    DescriptionResourceName = nameof(HtmlMinifierBeautifier.Description),
    AccessibleNameResourceName = nameof(HtmlMinifierBeautifier.AccessibleName),
    SearchKeywordsResourceName = nameof(HtmlMinifierBeautifier.SearchKeywords))]
internal sealed class HtmlMinifierBeautifierGuiTool : IGuiTool
{
    private const string HtmlLanguage = "html";

    /// <summary>
    /// Whether the HTML input should be beautified or minified.
    /// </summary>
    private static readonly SettingDefinition<HtmlFormattingMode> formattingMode
        = new(name: $"{nameof(HtmlMinifierBeautifierGuiTool)}.{nameof(formattingMode)}", defaultValue: HtmlFormattingMode.Beautify);

    /// <summary>
    /// Which indentation the tool needs to use when beautifying.
    /// </summary>
    private static readonly SettingDefinition<Indentation> indentationMode
        = new(name: $"{nameof(HtmlMinifierBeautifierGuiTool)}.{nameof(indentationMode)}", defaultValue: Indentation.TwoSpaces);

    private enum GridColumn
    {
        Content
    }

    private enum GridRow
    {
        Header,
        Content
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUIMultiLineTextInput _inputTextArea = MultiLineTextInput("html-formatter-input-text-area");
    private readonly IUIMultiLineTextInput _outputTextArea = MultiLineTextInput("html-formatter-output-text-area");

    [ImportingConstructor]
    public HtmlMinifierBeautifierGuiTool(ISettingsProvider settingsProvider)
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
                    (GridRow.Header, Auto),
                    (GridRow.Content, new UIGridLength(1, UIGridUnitType.Fraction))
                )
                .Columns(
                    (GridColumn.Content, new UIGridLength(1, UIGridUnitType.Fraction))
                )
            .Cells(
                Cell(
                    GridRow.Header,
                    GridColumn.Content,
                    Stack().Vertical().WithChildren(
                        Label()
                        .Text(HtmlMinifierBeautifier.Configuration),
                        Setting("html-formatter-mode-setting")
                        .Icon("FluentSystemIcons", '\uF18D')
                        .Title(HtmlMinifierBeautifier.ModeTitle)
                        .Description(HtmlMinifierBeautifier.ModeDescription)
                        .Handle(
                            _settingsProvider,
                            formattingMode,
                            OnFormattingModeChanged,
                            Item(HtmlMinifierBeautifier.Beautify, HtmlFormattingMode.Beautify),
                            Item(HtmlMinifierBeautifier.Minify, HtmlFormattingMode.Minify)
                        ),
                        Setting("html-formatter-indentation-setting")
                        .Icon("FluentSystemIcons", '\uF6F8')
                        .Title(HtmlMinifierBeautifier.Indentation)
                        .Handle(
                            _settingsProvider,
                            indentationMode,
                            OnIndentationModeChanged,
                            Item(HtmlMinifierBeautifier.TwoSpaces, Indentation.TwoSpaces),
                            Item(HtmlMinifierBeautifier.FourSpaces, Indentation.FourSpaces),
                            Item(HtmlMinifierBeautifier.OneTab, Indentation.OneTab)
                        )
                    )
                ),
                Cell(
                    GridRow.Content,
                    GridColumn.Content,
                    SplitGrid()
                        .Vertical()
                        .WithLeftPaneChild(
                            _inputTextArea
                                .Language(HtmlLanguage)
                                .Title(HtmlMinifierBeautifier.Input)
                                .OnTextChanged(OnInputTextChanged))
                        .WithRightPaneChild(
                            _outputTextArea
                                .Language(HtmlLanguage)
                                .Title(HtmlMinifierBeautifier.Output)
                                .ReadOnly()
                                .Extendable())
                )
            )
        );

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnFormattingModeChanged(HtmlFormattingMode mode)
    {
        Format(_inputTextArea.Text);
    }

    private void OnIndentationModeChanged(Indentation indentation)
    {
        Format(_inputTextArea.Text);
    }

    private void OnInputTextChanged(string text)
    {
        Format(text);
    }

    private void Format(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            _outputTextArea.Text(string.Empty);
            return;
        }

        string result = HtmlMinifierBeautifierHelper.Format(
            input,
            _settingsProvider.GetSetting(formattingMode),
            _settingsProvider.GetSetting(indentationMode));

        _outputTextArea.Text(result);
    }
}
