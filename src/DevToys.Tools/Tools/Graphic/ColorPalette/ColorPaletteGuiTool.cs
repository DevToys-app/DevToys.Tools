using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Graphic.ColorPalette;

[Export(typeof(IGuiTool))]
[Name("ColorPalette")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF2F6',
    GroupName = PredefinedCommonToolGroupNames.Graphic,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Graphic.ColorPalette.ColorPalette",
    ShortDisplayTitleResourceName = nameof(ColorPalette.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(ColorPalette.LongDisplayTitle),
    DescriptionResourceName = nameof(ColorPalette.Description),
    AccessibleNameResourceName = nameof(ColorPalette.AccessibleName),
    SearchKeywordsResourceName = nameof(ColorPalette.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Text)]
internal sealed class ColorPaletteGuiTool : IGuiTool
{
    private const string JsonLanguage = "json";

    /// <summary>
    /// The kind of palette generated from the base color.
    /// </summary>
    private static readonly SettingDefinition<ColorPaletteScheme> scheme
        = new(name: $"{nameof(ColorPaletteGuiTool)}.{nameof(scheme)}", defaultValue: ColorPaletteScheme.TintsAndShades);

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
    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("color-palette-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("color-palette-output");
    private readonly IUIInfoBar _infoBar = InfoBar("color-palette-info-bar");

    [ImportingConstructor]
    public ColorPaletteGuiTool(ISettingsProvider settingsProvider)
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
                                    .Text(ColorPalette.ConfigurationTitle),
                                Setting("color-palette-scheme-setting")
                                    .Icon("FluentSystemIcons", '\uF18D')
                                    .Title(ColorPalette.SchemeTitle)
                                    .Description(ColorPalette.SchemeDescription)
                                    .Handle(
                                        _settingsProvider,
                                        scheme,
                                        OnSchemeChanged,
                                        Item(ColorPalette.TintsAndShadesOption, ColorPaletteScheme.TintsAndShades),
                                        Item(ColorPalette.ComplementaryOption, ColorPaletteScheme.Complementary),
                                        Item(ColorPalette.AnalogousOption, ColorPaletteScheme.Analogous),
                                        Item(ColorPalette.TriadicOption, ColorPaletteScheme.Triadic),
                                        Item(ColorPalette.TetradicOption, ColorPaletteScheme.Tetradic),
                                        Item(ColorPalette.SplitComplementaryOption, ColorPaletteScheme.SplitComplementary)))),
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(ColorPalette.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable()),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(ColorPalette.OutputTitle)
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

    private void OnSchemeChanged(ColorPaletteScheme _)
    {
        Generate();
    }

    private void OnInputTextChanged(string _)
    {
        Generate();
    }

    private void Generate()
    {
        string input = _inputText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        ColorPaletteError error = ColorPaletteHelper.TryGeneratePalette(
            input,
            _settingsProvider.GetSetting(scheme),
            out string? json,
            out string? errorDetail);

        if (error != ColorPaletteError.None || json is null)
        {
            _infoBar.Error();
            _infoBar.Title(ColorPalette.InvalidInputTitle);
            _infoBar.Description(FormatError(error, errorDetail));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(json);
    }

    private static string FormatError(ColorPaletteError error, string? errorDetail)
    {
        return error switch
        {
            ColorPaletteError.InvalidFormat => string.Format(CultureInfo.CurrentCulture, ColorPalette.InvalidFormatMessage, errorDetail),
            ColorPaletteError.InvalidComponent => string.Format(CultureInfo.CurrentCulture, ColorPalette.InvalidComponentMessage, errorDetail),
            ColorPaletteError.OutOfRange => string.Format(CultureInfo.CurrentCulture, ColorPalette.OutOfRangeMessage, errorDetail),
            _ => string.Empty
        };
    }
}
