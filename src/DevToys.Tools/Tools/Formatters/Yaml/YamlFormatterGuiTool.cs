using System.Globalization;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using DevToys.Tools.SmartDetection;

namespace DevToys.Tools.Tools.Formatters.Yaml;

[Export(typeof(IGuiTool))]
[Name("YamlFormatter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE558',
    GroupName = PredefinedCommonToolGroupNames.Formatters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Formatters.Yaml.YamlFormatter",
    ShortDisplayTitleResourceName = nameof(YamlFormatter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(YamlFormatter.LongDisplayTitle),
    DescriptionResourceName = nameof(YamlFormatter.Description),
    AccessibleNameResourceName = nameof(YamlFormatter.AccessibleName),
    SearchKeywordsResourceName = nameof(YamlFormatter.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Text)]
[AcceptedDataTypeName(YamlDataTypeDetector.InternalName)]
internal sealed class YamlFormatterGuiTool : IGuiTool
{
    private const string YamlLanguage = "yaml";

    /// <summary>
    /// Which indentation the tool needs to use.
    /// </summary>
    private static readonly SettingDefinition<Indentation> indentationMode
        = new(name: $"{nameof(YamlFormatterGuiTool)}.{nameof(indentationMode)}", defaultValue: Indentation.TwoSpaces);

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
    private readonly IUIMultiLineTextInput _inputTextArea = MultiLineTextInput("yaml-formatter-input-text-area");
    private readonly IUIMultiLineTextInput _outputTextArea = MultiLineTextInput("yaml-formatter-output-text-area");
    private readonly IUIInfoBar _infoBar = InfoBar("yaml-formatter-info-bar");

    [ImportingConstructor]
    public YamlFormatterGuiTool(ISettingsProvider settingsProvider)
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
                        Label().Text(YamlFormatter.Configuration),
                        Setting("yaml-formatter-indentation-setting")
                            .Icon("FluentSystemIcons", '\uF6F8')
                            .Title(YamlFormatter.Indentation)
                            .Handle(
                                _settingsProvider,
                                indentationMode,
                                OnIndentationModeChanged,
                                Item(YamlFormatter.TwoSpaces, Indentation.TwoSpaces),
                                Item(YamlFormatter.FourSpaces, Indentation.FourSpaces)
                            ),
                        _infoBar
                            .NonClosable()
                            .Title(YamlFormatter.InvalidYamlTitle)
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
                                .Language(YamlLanguage)
                                .Title(YamlFormatter.Input)
                                .OnTextChanged(OnInputTextChanged))
                        .WithRightPaneChild(
                            _outputTextArea
                                .Language(YamlLanguage)
                                .Title(YamlFormatter.Output)
                                .ReadOnly()
                                .Extendable())
                )
            )
        );

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if ((dataTypeName == YamlDataTypeDetector.InternalName || dataTypeName == PredefinedCommonDataTypeNames.Text)
            && parsedData is string yamlData)
        {
            _inputTextArea.Text(yamlData);
        }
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
            _infoBar.Close();
            _outputTextArea.Text(string.Empty);
            return;
        }

        if (YamlFormatterHelper.TryFormat(
            input,
            _settingsProvider.GetSetting(indentationMode),
            out string formatted,
            out string errorMessage,
            out int errorLine,
            out int errorColumn))
        {
            _infoBar.Close();
            _outputTextArea.Text(formatted);
            return;
        }

        _infoBar.Description(FormatErrorMessage(errorMessage, errorLine, errorColumn));
        _infoBar.Open();
        _outputTextArea.Text(string.Empty);
    }

    private static string FormatErrorMessage(string errorMessage, int errorLine, int errorColumn)
    {
        if (string.IsNullOrEmpty(errorMessage))
        {
            return YamlFormatter.InvalidYamlGenericMessage;
        }

        return errorLine > 0
            ? string.Format(CultureInfo.InvariantCulture, YamlFormatter.InvalidYamlLocationMessage, errorLine, errorColumn, errorMessage)
            : string.Format(CultureInfo.InvariantCulture, YamlFormatter.InvalidYamlMessage, errorMessage);
    }
}
