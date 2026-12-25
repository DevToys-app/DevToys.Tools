using System.Text;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.DataSize;

[Export(typeof(IGuiTool))]
[Name("DataSizeConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE6E3',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.DataSize.DataSizeConverter",
    ShortDisplayTitleResourceName = nameof(DataSizeConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(DataSizeConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(DataSizeConverter.Description),
    AccessibleNameResourceName = nameof(DataSizeConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(DataSizeConverter.SearchKeywords))]
internal sealed class DataSizeConverterGuiTool : IGuiTool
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

    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("data-size-converter-input");
    private readonly IUIInfoBar _infoBar = InfoBar("data-size-converter-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("data-size-converter-output");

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
                                    .Title(DataSizeConverter.InputTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _infoBar
                                    .NonClosable()
                                    .Title(DataSizeConverter.InvalidInputTitle)
                                    .Error())),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(DataSizeConverter.OutputTitle)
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

        DataSizeHelper.DataSizeConversionError error = DataSizeHelper.TryConvert(value, out DataSizeConversionResult? result);

        if (error != DataSizeHelper.DataSizeConversionError.None || result is null)
        {
            _infoBar.Description(GetErrorMessage(error));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(BuildOutput(result));
    }

    private static string GetErrorMessage(DataSizeHelper.DataSizeConversionError error)
    {
        return error switch
        {
            DataSizeHelper.DataSizeConversionError.InvalidNumber => DataSizeConverter.InvalidNumberMessage,
            DataSizeHelper.DataSizeConversionError.InvalidUnit => DataSizeConverter.InvalidUnitMessage,
            DataSizeHelper.DataSizeConversionError.OutOfRange => DataSizeConverter.OutOfRangeMessage,
            _ => DataSizeConverter.InvalidFormatMessage
        };
    }

    private static string BuildOutput(DataSizeConversionResult result)
    {
        StringBuilder builder = new();

        foreach (DataSizeEntry entry in result.Entries)
        {
            if (builder.Length > 0)
            {
                builder.Append(Environment.NewLine);
            }

            builder.Append(entry.Unit).Append(": ").Append(entry.Value);
        }

        return builder.ToString();
    }
}
