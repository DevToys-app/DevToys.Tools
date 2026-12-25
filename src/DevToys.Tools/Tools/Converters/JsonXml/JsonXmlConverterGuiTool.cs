using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.JsonXml;

[Export(typeof(IGuiTool))]
[Name("JsonXmlConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE1D5',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.JsonXml.JsonXmlConverter",
    ShortDisplayTitleResourceName = nameof(JsonXmlConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(JsonXmlConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(JsonXmlConverter.Description),
    AccessibleNameResourceName = nameof(JsonXmlConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(JsonXmlConverter.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Xml)]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Json)]
internal sealed class JsonXmlConverterGuiTool : IGuiTool
{
    private const string JsonLanguage = "json";
    private const string XmlLanguage = "xml";

    /// <summary>
    /// Whether the tool should convert XML to JSON or JSON to XML.
    /// </summary>
    private static readonly SettingDefinition<JsonToXmlConversion> conversionMode
        = new(name: $"{nameof(JsonXmlConverterGuiTool)}.{nameof(conversionMode)}", defaultValue: JsonToXmlConversion.XmlToJson);

    /// <summary>
    /// Which indentation the tool needs to use.
    /// </summary>
    private static readonly SettingDefinition<Indentation> indentationMode
        = new(name: $"{nameof(JsonXmlConverterGuiTool)}.{nameof(indentationMode)}", defaultValue: Indentation.TwoSpaces);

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
    private readonly IUIMultiLineTextInput _inputTextArea = MultiLineTextInput("json-xml-input-text-area");
    private readonly IUIMultiLineTextInput _outputTextArea = MultiLineTextInput("json-xml-output-text-area");
    private readonly IUIInfoBar _infoBar = InfoBar("json-xml-info-bar");

    [ImportingConstructor]
    public JsonXmlConverterGuiTool(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;
        UpdateLanguages(_settingsProvider.GetSetting(conversionMode));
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
                        .Text(JsonXmlConverter.Configuration),
                        Setting("json-xml-conversion-setting")
                        .Icon("FluentSystemIcons", '\uF18D')
                        .Title(JsonXmlConverter.ConversionTitle)
                        .Description(JsonXmlConverter.ConversionDescription)
                        .Handle(
                            _settingsProvider,
                            conversionMode,
                            OnConversionModeChanged,
                            Item(JsonXmlConverter.XmlToJson, JsonToXmlConversion.XmlToJson),
                            Item(JsonXmlConverter.JsonToXml, JsonToXmlConversion.JsonToXml)
                        ),
                        Setting("json-xml-indentation-setting")
                        .Icon("FluentSystemIcons", '\uF6F8')
                        .Title(JsonXmlConverter.Indentation)
                        .Handle(
                            _settingsProvider,
                            indentationMode,
                            OnIndentationModeChanged,
                            Item(JsonXmlConverter.TwoSpaces, Indentation.TwoSpaces),
                            Item(JsonXmlConverter.FourSpaces, Indentation.FourSpaces),
                            Item(JsonXmlConverter.OneTab, Indentation.OneTab),
                            Item(JsonXmlConverter.Minified, Indentation.Minified)
                        ),
                        _infoBar
                        .NonClosable()
                        .Title(JsonXmlConverter.InvalidInputTitle)
                        .Error()
                    )
                ),
                Cell(
                    GridRow.Content,
                    GridColumn.Content,
                    SplitGrid()
                        .Vertical()
                        .WithLeftPaneChild(
                            _inputTextArea
                                .Title(JsonXmlConverter.Input)
                                .OnTextChanged(OnInputTextChanged))
                        .WithRightPaneChild(
                            _outputTextArea
                                .Title(JsonXmlConverter.Output)
                                .ReadOnly()
                                .Extendable())
                )
            )
        );

    // Smart detection handler.
    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Xml && parsedData is string xmlData)
        {
            _settingsProvider.SetSetting(conversionMode, JsonToXmlConversion.XmlToJson);
            UpdateLanguages(JsonToXmlConversion.XmlToJson);
            _inputTextArea.Text(xmlData);
        }
        else if (dataTypeName == PredefinedCommonDataTypeNames.Json && parsedData is string jsonData)
        {
            _settingsProvider.SetSetting(conversionMode, JsonToXmlConversion.JsonToXml);
            UpdateLanguages(JsonToXmlConversion.JsonToXml);
            _inputTextArea.Text(jsonData);
        }
    }

    private void OnConversionModeChanged(JsonToXmlConversion conversionModeSetting)
    {
        UpdateLanguages(conversionModeSetting);
        _inputTextArea.Text(_outputTextArea.Text);
    }

    private void OnIndentationModeChanged(Indentation indentationModeSetting)
    {
        Convert(_inputTextArea.Text);
    }

    private void OnInputTextChanged(string text)
    {
        Convert(text);
    }

    private void Convert(string input)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            _settingsProvider.GetSetting(conversionMode),
            _settingsProvider.GetSetting(indentationMode),
            out string result,
            out string errorMessage);

        if (error == JsonXmlHelper.JsonXmlConversionError.Empty)
        {
            _infoBar.Close();
            _outputTextArea.Text(string.Empty);
            return;
        }

        if (error != JsonXmlHelper.JsonXmlConversionError.None)
        {
            _infoBar.Description(errorMessage);
            _infoBar.Open();
            _outputTextArea.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputTextArea.Text(result);
    }

    private void UpdateLanguages(JsonToXmlConversion conversionModeSetting)
    {
        if (conversionModeSetting == JsonToXmlConversion.XmlToJson)
        {
            _inputTextArea.Language(XmlLanguage);
            _outputTextArea.Language(JsonLanguage);
        }
        else
        {
            _inputTextArea.Language(JsonLanguage);
            _outputTextArea.Language(XmlLanguage);
        }
    }
}