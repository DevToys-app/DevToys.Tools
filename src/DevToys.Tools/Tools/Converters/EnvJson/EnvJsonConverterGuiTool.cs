using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Converters.EnvJson;

[Export(typeof(IGuiTool))]
[Name("EnvJsonConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE1D7',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.EnvJson.EnvJsonConverter",
    ShortDisplayTitleResourceName = nameof(EnvJsonConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(EnvJsonConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(EnvJsonConverter.Description),
    AccessibleNameResourceName = nameof(EnvJsonConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(EnvJsonConverter.SearchKeywords))]
internal sealed class EnvJsonConverterGuiTool : IGuiTool
{
    private enum GridRow
    {
        Input,
        Output,
        InfoBar
    }

    private enum GridColumn
    {
        Stretch
    }

    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("env-json-converter-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("env-json-converter-output");
    private readonly IUIInfoBar _infoBar = InfoBar("env-json-converter-info-bar");

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.InfoBar, Auto))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(EnvJsonConverter.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(EnvJsonConverter.OutputTitle)
                            .ReadOnly()
                            .Extendable()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar
                            .NonClosable()
                            .Title(EnvJsonConverter.InvalidInputTitle)
                            .Error())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputTextChanged(string value)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(value, out string? json, out int errorLineNumber);

        if (error == EnvJsonHelper.EnvJsonParseError.Empty)
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        if (error != EnvJsonHelper.EnvJsonParseError.None || json is null)
        {
            _infoBar.Description(GetErrorMessage(error, errorLineNumber));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(json);
    }

    private static string GetErrorMessage(EnvJsonHelper.EnvJsonParseError error, int lineNumber)
    {
        return error switch
        {
            EnvJsonHelper.EnvJsonParseError.MissingEquals => string.Format(CultureInfo.InvariantCulture, EnvJsonConverter.MissingEqualsMessage, lineNumber),
            EnvJsonHelper.EnvJsonParseError.MissingKey => string.Format(CultureInfo.InvariantCulture, EnvJsonConverter.MissingKeyMessage, lineNumber),
            EnvJsonHelper.EnvJsonParseError.InvalidKey => string.Format(CultureInfo.InvariantCulture, EnvJsonConverter.InvalidKeyMessage, lineNumber),
            EnvJsonHelper.EnvJsonParseError.UnterminatedQuote => string.Format(CultureInfo.InvariantCulture, EnvJsonConverter.UnterminatedQuoteMessage, lineNumber),
            EnvJsonHelper.EnvJsonParseError.InvalidValue => string.Format(CultureInfo.InvariantCulture, EnvJsonConverter.InvalidValueMessage, lineNumber),
            _ => EnvJsonConverter.InvalidFormatMessage
        };
    }
}
