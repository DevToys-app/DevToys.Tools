using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Converters.JsonSchema;

[Export(typeof(IGuiTool))]
[Name("JsonSchemaGenerator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE4F7',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.JsonSchema.JsonSchemaGenerator",
    ShortDisplayTitleResourceName = nameof(JsonSchemaGenerator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(JsonSchemaGenerator.LongDisplayTitle),
    DescriptionResourceName = nameof(JsonSchemaGenerator.Description),
    AccessibleNameResourceName = nameof(JsonSchemaGenerator.AccessibleName),
    SearchKeywordsResourceName = nameof(JsonSchemaGenerator.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Json)]
internal sealed class JsonSchemaGeneratorGuiTool : IGuiTool
{
    private const string JsonLanguage = "json";

    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Input,
        Output,
        InfoBar
    }

    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("json-schema-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("json-schema-output");
    private readonly IUIInfoBar _infoBar = InfoBar("json-schema-info-bar");

    [ImportingConstructor]
    public JsonSchemaGeneratorGuiTool()
    {
    }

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
                            .Title(JsonSchemaGenerator.InputTitle)
                            .Language(JsonLanguage)
                            .OnTextChanged(OnInputChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(JsonSchemaGenerator.OutputTitle)
                            .Language(JsonLanguage)
                            .ReadOnly()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Json &&
            parsedData is string jsonStrongTypedParsedData)
        {
            _inputText.Text(jsonStrongTypedParsedData);
        }
    }

    private void OnInputChanged(string value)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        string input = _inputText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        JsonSchemaError error = JsonSchemaHelper.TryGenerate(input, out string schema, out int errorLine, out int errorPosition);
        if (error != JsonSchemaError.None)
        {
            _infoBar.Error();
            _infoBar.Title(JsonSchemaGenerator.InvalidInputTitle);
            _infoBar.Description(
                string.Format(
                    CultureInfo.CurrentCulture,
                    JsonSchemaGenerator.InvalidJsonMessage,
                    errorLine,
                    errorPosition));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(schema);
    }
}
