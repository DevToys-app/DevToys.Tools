using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Graphic.ColorContrast;

[Export(typeof(IGuiTool))]
[Name("ColorContrastChecker")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF7C0',
    GroupName = PredefinedCommonToolGroupNames.Graphic,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Graphic.ColorContrast.ColorContrastChecker",
    ShortDisplayTitleResourceName = nameof(ColorContrastChecker.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(ColorContrastChecker.LongDisplayTitle),
    DescriptionResourceName = nameof(ColorContrastChecker.Description),
    AccessibleNameResourceName = nameof(ColorContrastChecker.AccessibleName),
    SearchKeywordsResourceName = nameof(ColorContrastChecker.SearchKeywords))]
internal sealed class ColorContrastCheckerGuiTool : IGuiTool
{
    private enum GridRow
    {
        Input,
        Output
    }

    private enum GridColumn
    {
        Stretch
    }

    private readonly IUISingleLineTextInput _foregroundInput = SingleLineTextInput("color-contrast-foreground-input");
    private readonly IUISingleLineTextInput _backgroundInput = SingleLineTextInput("color-contrast-background-input");
    private readonly IUIInfoBar _infoBar = InfoBar("color-contrast-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("color-contrast-output");

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Input, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                _foregroundInput
                                    .Title(ColorContrastChecker.ForegroundColorTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _backgroundInput
                                    .Title(ColorContrastChecker.BackgroundColorTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _infoBar
                                    .NonClosable()
                                    .Title(ColorContrastChecker.InvalidColorTitle)
                                    .Error())),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(ColorContrastChecker.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputTextChanged(string value)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(_foregroundInput.Text, _backgroundInput.Text, out ColorContrastResult? result);

        if (error == ColorContrastHelper.ColorContrastError.Empty)
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        if (error != ColorContrastHelper.ColorContrastError.None || result is null)
        {
            _infoBar.Description(GetErrorMessage(error));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(
            string.Join(
                Environment.NewLine,
                ColorContrastChecker.ContrastRatioLabel + ": " + ColorContrastHelper.FormatContrastRatio(result.ContrastRatio),
                ColorContrastChecker.ForegroundLabel + ": " + result.Foreground,
                ColorContrastChecker.BackgroundLabel + ": " + result.Background,
                ColorContrastChecker.NormalTextAALabel + ": " + FormatPassFail(result.NormalTextAA),
                ColorContrastChecker.NormalTextAAALabel + ": " + FormatPassFail(result.NormalTextAAA),
                ColorContrastChecker.LargeTextAALabel + ": " + FormatPassFail(result.LargeTextAA),
                ColorContrastChecker.LargeTextAAALabel + ": " + FormatPassFail(result.LargeTextAAA)));
    }

    private static string GetErrorMessage(ColorContrastHelper.ColorContrastError error)
    {
        return error == ColorContrastHelper.ColorContrastError.InvalidBackground
            ? ColorContrastChecker.InvalidBackgroundColorMessage
            : ColorContrastChecker.InvalidForegroundColorMessage;
    }

    private static string FormatPassFail(bool passed)
        => passed ? ColorContrastChecker.PassLabel : ColorContrastChecker.FailLabel;
}
