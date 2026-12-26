using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.EncodersDecoders.HexAscii;

[Export(typeof(IGuiTool))]
[Name("HexAsciiEncoderDecoder")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF2F0',
    GroupName = PredefinedCommonToolGroupNames.EncodersDecoders,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.EncodersDecoders.HexAscii.HexAsciiEncoderDecoder",
    ShortDisplayTitleResourceName = nameof(HexAsciiEncoderDecoder.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(HexAsciiEncoderDecoder.LongDisplayTitle),
    DescriptionResourceName = nameof(HexAsciiEncoderDecoder.Description),
    AccessibleNameResourceName = nameof(HexAsciiEncoderDecoder.AccessibleName),
    SearchKeywordsResourceName = nameof(HexAsciiEncoderDecoder.SearchKeywords))]
internal sealed class HexAsciiEncoderDecoderGuiTool : IGuiTool
{
    /// <summary>
    /// Whether the tool should convert hexadecimal to text or text to hexadecimal.
    /// </summary>
    private static readonly SettingDefinition<HexAsciiConversionMode> conversionMode
        = new(
            name: $"{nameof(HexAsciiEncoderDecoderGuiTool)}.{nameof(conversionMode)}",
            defaultValue: HexAsciiConversionMode.HexToAscii);

    private enum GridRow
    {
        Settings,
        Input,
        Output
    }

    private enum GridColumn
    {
        Content
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("hex-ascii-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("hex-ascii-output");
    private readonly IUIInfoBar _invalidHexInfoBar = InfoBar("hex-ascii-error-info-bar");

    [ImportingConstructor]
    public HexAsciiEncoderDecoderGuiTool(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Settings, Auto),
                    (GridRow.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Content, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Settings,
                        GridColumn.Content,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                Label()
                                    .Text(HexAsciiEncoderDecoder.ConfigurationTitle),
                                Setting("hex-ascii-conversion-mode-setting")
                                    .Icon("FluentSystemIcons", '\uF18D')
                                    .Title(HexAsciiEncoderDecoder.ConversionTitle)
                                    .Description(HexAsciiEncoderDecoder.ConversionDescription)
                                    .Handle(
                                        _settingsProvider,
                                        conversionMode,
                                        OnConversionModeChanged,
                                        Item(HexAsciiEncoderDecoder.HexToAscii, HexAsciiConversionMode.HexToAscii),
                                        Item(HexAsciiEncoderDecoder.AsciiToHex, HexAsciiConversionMode.AsciiToHex)),
                                _invalidHexInfoBar
                                    .NonClosable()
                                    .Title(HexAsciiEncoderDecoder.InvalidHexTitle)
                                    .Error())),
                    Cell(
                        GridRow.Input,
                        GridColumn.Content,
                        _inputText
                            .Title(HexAsciiEncoderDecoder.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Content,
                        _outputText
                            .Title(HexAsciiEncoderDecoder.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnConversionModeChanged(HexAsciiConversionMode mode)
    {
        // Swap the current result into the input so it can be converted back.
        _inputText.Text(_outputText.Text);
    }

    private void OnInputTextChanged(string text)
    {
        _invalidHexInfoBar.Close();

        switch (_settingsProvider.GetSetting(conversionMode))
        {
            case HexAsciiConversionMode.HexToAscii:
                if (!HexAsciiHelper.TryHexToText(text, out string result, out HexAsciiHelper.HexToTextError error))
                {
                    _outputText.Text(string.Empty);
                    _invalidHexInfoBar.Description(GetErrorMessage(error));
                    _invalidHexInfoBar.Open();
                    return;
                }

                _outputText.Text(result);
                break;

            case HexAsciiConversionMode.AsciiToHex:
                _outputText.Text(HexAsciiHelper.TextToHex(text));
                break;

            default:
                throw new NotSupportedException();
        }
    }

    private static string GetErrorMessage(HexAsciiHelper.HexToTextError error)
        => error switch
        {
            HexAsciiHelper.HexToTextError.OddDigitCount => HexAsciiEncoderDecoder.OddHexDigitsDescription,
            HexAsciiHelper.HexToTextError.InvalidUtf8 => HexAsciiEncoderDecoder.InvalidUtf8Description,
            _ => HexAsciiEncoderDecoder.InvalidHexCharacterDescription
        };
}
