using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.EncodersDecoders.BaseN;

[Export(typeof(IGuiTool))]
[Name("BaseNEncoderDecoder")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF57E',
    GroupName = PredefinedCommonToolGroupNames.EncodersDecoders,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.EncodersDecoders.BaseN.BaseNEncoderDecoder",
    ShortDisplayTitleResourceName = nameof(BaseNEncoderDecoder.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(BaseNEncoderDecoder.LongDisplayTitle),
    DescriptionResourceName = nameof(BaseNEncoderDecoder.Description),
    AccessibleNameResourceName = nameof(BaseNEncoderDecoder.AccessibleName),
    SearchKeywordsResourceName = nameof(BaseNEncoderDecoder.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Text)]
internal sealed partial class BaseNEncoderDecoderGuiTool : IGuiTool
{
    /// <summary>
    /// Whether the tool should encode or decode.
    /// </summary>
    private static readonly SettingDefinition<EncodingConversion> conversionMode
        = new(
            name: $"{nameof(BaseNEncoderDecoderGuiTool)}.{nameof(conversionMode)}",
            defaultValue: EncodingConversion.Encode);

    /// <summary>
    /// The base used to encode or decode the input.
    /// </summary>
    private static readonly SettingDefinition<BaseNumber> format
        = new(
            name: $"{nameof(BaseNEncoderDecoderGuiTool)}.{nameof(format)}",
            defaultValue: BaseNumber.Base16);

    private enum GridRows
    {
        Settings,
        Input,
        Output
    }

    private enum GridColumns
    {
        Stretch
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUISwitch _conversionModeSwitch = Switch("base-n-conversion-mode-switch");
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("base-n-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("base-n-output");
    private readonly IUIInfoBar _infoBar = InfoBar("base-n-info-bar");

    [ImportingConstructor]
    public BaseNEncoderDecoderGuiTool(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;

        switch (_settingsProvider.GetSetting(conversionMode))
        {
            case EncodingConversion.Encode:
                _conversionModeSwitch.On();
                break;

            case EncodingConversion.Decode:
                _conversionModeSwitch.Off();
                break;

            default:
                throw new NotSupportedException();
        }
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .RowLargeSpacing()

                .Rows(
                    (GridRows.Settings, Auto),
                    (GridRows.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRows.Output, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Columns(
                    (GridColumns.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Cells(
                    Cell(
                        GridRows.Settings,
                        GridColumns.Stretch,

                        Stack()
                            .Vertical()
                            .SmallSpacing()

                            .WithChildren(
                                Label()
                                    .Text(BaseNEncoderDecoder.ConfigurationTitle),

                                SettingGroup("base-n-conversion-mode-setting")
                                    .Icon("FluentSystemIcons", '\uF18D')
                                    .Title(BaseNEncoderDecoder.ConversionTitle)
                                    .Description(BaseNEncoderDecoder.ConversionDescription)

                                    .InteractiveElement(
                                        _conversionModeSwitch
                                            .OnText(BaseNEncoderDecoder.ConversionEncode)
                                            .OffText(BaseNEncoderDecoder.ConversionDecode)
                                            .OnToggle(OnConversionModeChanged))

                                    .WithSettings(
                                        Setting("base-n-format-setting")
                                            .Title(BaseNEncoderDecoder.FormatTitle)
                                            .Description(BaseNEncoderDecoder.FormatDescription)
                                            .Handle(
                                                _settingsProvider,
                                                format,
                                                OnFormatChanged,
                                                Item(BaseNEncoderDecoder.Base16Option, BaseNumber.Base16),
                                                Item(BaseNEncoderDecoder.Base32Option, BaseNumber.Base32),
                                                Item(BaseNEncoderDecoder.Base36Option, BaseNumber.Base36),
                                                Item(BaseNEncoderDecoder.Base58Option, BaseNumber.Base58),
                                                Item(BaseNEncoderDecoder.Base64Option, BaseNumber.Base64),
                                                Item(BaseNEncoderDecoder.Base85Option, BaseNumber.Base85))),
                                _infoBar
                                    .Title(BaseNEncoderDecoder.InvalidInputTitle)
                                    .NonClosable()
                                    .Error()
                                    .Close())),

                    Cell(
                        GridRows.Input,
                        GridColumns.Stretch,

                        _inputText
                            .Title(BaseNEncoderDecoder.InputTitle)
                            .OnTextChanged(OnInputTextChanged)),

                    Cell(
                        GridRows.Output,
                        GridColumns.Stretch,

                        _outputText
                            .Title(BaseNEncoderDecoder.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Text && parsedData is string text)
        {
            _conversionModeSwitch.On();
            _inputText.Text(text);
        }
    }

    private void OnConversionModeChanged(bool isEncode)
    {
        _settingsProvider.SetSetting(conversionMode, isEncode ? EncodingConversion.Encode : EncodingConversion.Decode);
        Convert();
    }

    private void OnFormatChanged(BaseNumber baseNumber)
    {
        _settingsProvider.SetSetting(format, baseNumber);
        Convert();
    }

    private void OnInputTextChanged(string text)
    {
        Convert();
    }

    private void Convert()
    {
        string input = _inputText.Text;
        if (string.IsNullOrEmpty(input))
        {
            ClearResult();
            return;
        }

        BaseNumber number = _settingsProvider.GetSetting(format);

        if (_settingsProvider.GetSetting(conversionMode) == EncodingConversion.Encode)
        {
            BaseNError encodeError = BaseNHelper.TryEncode(input, number, out string? encoded);
            if (encodeError == BaseNError.None && encoded is not null)
            {
                ShowResult(encoded);
            }
            else
            {
                ClearResult();
            }

            return;
        }

        BaseNError decodeError = BaseNHelper.TryDecode(input, number, out string? decoded, out string? errorDetail);
        switch (decodeError)
        {
            case BaseNError.None when decoded is not null:
                ShowResult(decoded);
                break;

            case BaseNError.Empty:
                ClearResult();
                break;

            case BaseNError.InvalidCharacter:
                ShowError(string.Format(BaseNEncoderDecoder.InvalidCharacterMessage, errorDetail));
                break;

            case BaseNError.InvalidLength:
                ShowError(BaseNEncoderDecoder.InvalidLengthMessage);
                break;

            case BaseNError.InvalidValue:
                ShowError(string.Format(BaseNEncoderDecoder.InvalidValueMessage, errorDetail));
                break;

            case BaseNError.InvalidUtf8:
                ShowError(BaseNEncoderDecoder.InvalidUtf8Message);
                break;

            default:
                ClearResult();
                break;
        }
    }

    private void ShowResult(string result)
    {
        _infoBar.Close();
        _outputText.Text(result);
    }

    private void ShowError(string message)
    {
        _outputText.Text(string.Empty);
        _infoBar
            .Title(BaseNEncoderDecoder.InvalidInputTitle)
            .Description(message)
            .Error()
            .Open();
    }

    private void ClearResult()
    {
        _infoBar.Close();
        _outputText.Text(string.Empty);
    }
}
