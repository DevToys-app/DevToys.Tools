using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.Dms;

[Export(typeof(IGuiTool))]
[Name("DmsConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF45A',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.Dms.DmsConverter",
    ShortDisplayTitleResourceName = nameof(DmsConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(DmsConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(DmsConverter.Description),
    AccessibleNameResourceName = nameof(DmsConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(DmsConverter.SearchKeywords))]
internal sealed class DmsConverterGuiTool : IGuiTool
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

    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("dms-converter-input");
    private readonly IUIInfoBar _infoBar = InfoBar("dms-converter-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("dms-converter-output");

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
                                    .Title(DmsConverter.InputTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _infoBar
                                    .NonClosable()
                                    .Title(DmsConverter.InvalidInputTitle)
                                    .Error())),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(DmsConverter.OutputTitle)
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

        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(value, out DmsConversionResult? result);

        if (error != DmsHelper.DmsConversionError.None || result is null)
        {
            _infoBar.Description(GetErrorMessage(error));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(
            DmsConverter.DecimalDegreesLabel + ": " + DmsHelper.FormatDecimalDegrees(result) + Environment.NewLine +
            DmsConverter.DmsLabel + ": " + DmsHelper.FormatDms(result));
    }

    private static string GetErrorMessage(DmsHelper.DmsConversionError error)
    {
        return error switch
        {
            DmsHelper.DmsConversionError.InvalidHemisphere => DmsConverter.InvalidHemisphereMessage,
            DmsHelper.DmsConversionError.OutOfRange => DmsConverter.OutOfRangeMessage,
            _ => DmsConverter.InvalidFormatMessage
        };
    }
}