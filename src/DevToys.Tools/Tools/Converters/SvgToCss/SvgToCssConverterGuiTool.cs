using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.SvgToCss;

[Export(typeof(IGuiTool))]
[Name("SvgToCssConverter")]
[ToolDisplayInformation(
    IconFontName = "DevToys-Tools-Icons",
    IconGlyph = '\u0109',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.SvgToCss.SvgToCssConverter",
    ShortDisplayTitleResourceName = nameof(SvgToCssConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(SvgToCssConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(SvgToCssConverter.Description),
    SearchKeywordsResourceName = nameof(SvgToCssConverter.SearchKeywords),
    AccessibleNameResourceName = nameof(SvgToCssConverter.AccessibleName))]
internal sealed class SvgToCssConverterGuiTool : IGuiTool
{
    /// <summary>
    /// The data URI encoding to use in the generated CSS.
    /// </summary>
    internal static readonly SettingDefinition<SvgToCssEncoding> encoding
        = new(
            name: $"{nameof(SvgToCssConverterGuiTool)}.{nameof(encoding)}",
            defaultValue: SvgToCssEncoding.UrlEncoded);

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
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("svg-to-css-input");
    private readonly IUIInfoBar _infoBar = InfoBar("svg-to-css-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("svg-to-css-output");

    [ImportingConstructor]
    public SvgToCssConverterGuiTool(ISettingsProvider settingsProvider)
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
                    (GridRow.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.InfoBar, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Settings,
                        GridColumn.Stretch,
                        Setting()
                            .Icon("FluentSystemIcons", '\uF18D')
                            .Title(SvgToCssConverter.EncodingTitle)
                            .Description(SvgToCssConverter.EncodingDescription)
                            .Handle(
                                _settingsProvider,
                                encoding,
                                OnSettingChanged,
                                Item(SvgToCssConverter.EncodingUrlEncoded, SvgToCssEncoding.UrlEncoded),
                                Item(SvgToCssConverter.EncodingBase64, SvgToCssEncoding.Base64))),

                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(SvgToCssConverter.InputTitle)
                            .CanCopyWhenEditable()
                            .OnTextChanged(OnInputChanged)),

                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar
                            .NonClosable()
                            .Error()
                            .Close()),

                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(SvgToCssConverter.OutputTitle)
                            .ReadOnly())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnSettingChanged(SvgToCssEncoding _)
    {
        Convert();
    }

    private void OnInputChanged(string _)
    {
        Convert();
    }

    private void Convert()
    {
        if (string.IsNullOrWhiteSpace(_inputText.Text))
        {
            _outputText.Text(string.Empty);
            _infoBar.Close();
            return;
        }

        if (SvgToCssHelper.TryConvert(_inputText.Text, _settingsProvider.GetSetting(encoding), out string css, out string errorMessage))
        {
            _outputText.Text(css);
            _infoBar.Close();
        }
        else
        {
            _outputText.Text(string.Empty);
            _infoBar.Title(SvgToCssConverter.InvalidSvgTitle);
            _infoBar.Description(errorMessage);
            _infoBar.Open();
        }
    }
}