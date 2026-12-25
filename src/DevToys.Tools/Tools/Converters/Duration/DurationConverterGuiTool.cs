using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.Duration;

[Export(typeof(IGuiTool))]
[Name("DurationConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF2DE',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.Duration.DurationConverter",
    ShortDisplayTitleResourceName = nameof(DurationConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(DurationConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(DurationConverter.Description),
    AccessibleNameResourceName = nameof(DurationConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(DurationConverter.SearchKeywords))]
internal sealed class DurationConverterGuiTool : IGuiTool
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

    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("duration-converter-input");
    private readonly IUIInfoBar _infoBar = InfoBar("duration-converter-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("duration-converter-output");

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
                                _inputText
                                    .Title(DurationConverter.InputTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _infoBar
                                    .NonClosable()
                                    .Title(DurationConverter.InvalidInputTitle)
                                    .Error())),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(DurationConverter.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(value, out DurationConversionResult? result);

        if (error != DurationHelper.DurationConversionError.None || result is null)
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
                DurationConverter.MillisecondsLabel + ": " + DurationHelper.FormatValue(result.Milliseconds),
                DurationConverter.SecondsLabel + ": " + DurationHelper.FormatValue(result.Seconds),
                DurationConverter.MinutesLabel + ": " + DurationHelper.FormatValue(result.Minutes),
                DurationConverter.HoursLabel + ": " + DurationHelper.FormatValue(result.Hours),
                DurationConverter.DaysLabel + ": " + DurationHelper.FormatValue(result.Days),
                DurationConverter.WeeksLabel + ": " + DurationHelper.FormatValue(result.Weeks),
                DurationConverter.MonthsLabel + ": " + DurationHelper.FormatValue(result.Months),
                DurationConverter.YearsLabel + ": " + DurationHelper.FormatValue(result.Years),
                DurationConverter.Iso8601Label + ": " + result.Iso8601));
    }

    private static string GetErrorMessage(DurationHelper.DurationConversionError error)
    {
        return error switch
        {
            DurationHelper.DurationConversionError.InvalidUnit => DurationConverter.InvalidUnitMessage,
            DurationHelper.DurationConversionError.OutOfRange => DurationConverter.OutOfRangeMessage,
            _ => DurationConverter.InvalidFormatMessage
        };
    }
}
