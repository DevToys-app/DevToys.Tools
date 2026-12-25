using DevToys.Tools.Helpers;
using DevToys.Tools.Tools.EncodersDecoders.BaseN;

namespace DevToys.Tools.UnitTests.Tools.EncodersDecoders.BaseN;

public sealed class BaseNEncoderDecoderGuiToolTests : TestBase
{
    private readonly BaseNEncoderDecoderGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISwitch _conversionModeSwitch;
    private readonly IUISelectDropDownList _formatDropDownList;
    private readonly IUIMultiLineTextInput _inputBox;
    private readonly IUIMultiLineTextInput _outputBox;
    private readonly IUIInfoBar _infoBar;

    public BaseNEncoderDecoderGuiToolTests()
    {
        _tool = new BaseNEncoderDecoderGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _conversionModeSwitch = (IUISwitch)_toolView.GetChildElementById("base-n-conversion-mode-switch");
        var formatSetting = (IUISetting)_toolView.GetChildElementById("base-n-format-setting");
        _formatDropDownList = (IUISelectDropDownList)formatSetting.InteractiveElement;
        _inputBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("base-n-input");
        _outputBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("base-n-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("base-n-info-bar");
    }

    [Fact]
    public void DefaultState_IsEncodeWithBase16()
    {
        _formatDropDownList.Items.Should().HaveCount(6);
        _formatDropDownList.SelectedItem.Value.Should().Be(BaseNumber.Base16);
        _conversionModeSwitch.IsOn.Should().BeTrue();
        _infoBar.IsOpened.Should().BeFalse();
        _outputBox.Text.Should().BeEmpty();
    }

    [Fact]
    public void Encode_DefaultBase16()
    {
        _inputBox.Text("Hello, World!");

        _outputBox.Text.Should().Be("48656C6C6F2C20576F726C6421");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Theory]
    [InlineData("Base32", "foobar", "MZXW6YTBOI======")]
    [InlineData("Base36", "hello world", "fuvrsivvnfrbjwajo")]
    [InlineData("Base58", "hello world", "StV1DL6CwTryKyV")]
    [InlineData("Base64", "foobar", "Zm9vYmFy")]
    [InlineData("Base85", "Hello World", "NM&qnZy;B1a%^M")]
    public void Encode_SelectedFormat(string formatName, string input, string expected)
    {
        SelectFormat(Enum.Parse<BaseNumber>(formatName));

        _inputBox.Text(input);

        _outputBox.Text.Should().Be(expected);
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void Decode_Base32()
    {
        _conversionModeSwitch.Off();
        SelectFormat(BaseNumber.Base32);

        _inputBox.Text("MZXW 6YTB OI== ====");

        _outputBox.Text.Should().Be("foobar");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void Decode_Base58()
    {
        _conversionModeSwitch.Off();
        SelectFormat(BaseNumber.Base58);

        _inputBox.Text("StV1DL6CwTryKyV");

        _outputBox.Text.Should().Be("hello world");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void Decode_Base85()
    {
        _conversionModeSwitch.Off();
        SelectFormat(BaseNumber.Base85);

        _inputBox.Text("W^Zp|VE");

        _outputBox.Text.Should().Be("fooba");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void Decode_InvalidCharacter_ShowsError()
    {
        _conversionModeSwitch.Off();
        SelectFormat(BaseNumber.Base32);

        _inputBox.Text("MZXW6YTB!");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot convert");
        _infoBar.Description.Should().Be("Invalid character \"!\" at position 9.");
    }

    [Fact]
    public void Decode_InvalidLength_ShowsError()
    {
        _conversionModeSwitch.Off();

        _inputBox.Text("ABC");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be("The input length is not valid for the selected base.");
    }

    [Fact]
    public void Decode_InvalidUtf8_ShowsError()
    {
        _conversionModeSwitch.Off();

        _inputBox.Text("FF");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be("The decoded bytes are not valid UTF-8 text.");
    }

    [Fact]
    public void Decode_InvalidBase85Block_ShowsError()
    {
        _conversionModeSwitch.Off();
        SelectFormat(BaseNumber.Base85);

        _inputBox.Text("~~~~~");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be("The block \"~~~~~\" cannot be decoded.");
    }

    [Fact]
    public void ClearInput_ClosesError()
    {
        _conversionModeSwitch.Off();
        _inputBox.Text("ABC");
        _infoBar.IsOpened.Should().BeTrue();

        _inputBox.Text(string.Empty);

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void WhitespaceOnlyInput_ClosesError()
    {
        _conversionModeSwitch.Off();
        _inputBox.Text("ABC");
        _infoBar.IsOpened.Should().BeTrue();

        _inputBox.Text("   \t ");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ChangeFormat_ReconvertsInput()
    {
        _inputBox.Text("foobar");
        _outputBox.Text.Should().Be("666F6F626172");

        SelectFormat(BaseNumber.Base64);

        _outputBox.Text.Should().Be("Zm9vYmFy");
    }

    [Fact]
    public void SwitchConversionMode_ReconvertsInput()
    {
        SelectFormat(BaseNumber.Base58);
        _inputBox.Text("hello world");
        _outputBox.Text.Should().Be("StV1DL6CwTryKyV");

        _inputBox.Text("StV1DL6CwTryKyV");
        _conversionModeSwitch.Off();

        _outputBox.Text.Should().Be("hello world");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceived_Text_SwitchesToEncodeModeAndConverts()
    {
        _conversionModeSwitch.Off();
        _inputBox.Text("68656C6C6F20776F726C64");
        _outputBox.Text.Should().Be("hello world");

        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "hello world");

        _conversionModeSwitch.IsOn.Should().BeTrue();
        _outputBox.Text.Should().Be("68656C6C6F20776F726C64");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceived_OtherDataType_DoesNothing()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Json, "{\"a\":1}");

        _outputBox.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SelectedFormat_IsPersistedInSettings()
    {
        var settingsProvider = new MockISettingsProvider();
        var tool = new BaseNEncoderDecoderGuiTool(settingsProvider);
        UIToolView view = tool.View;
        var formatSetting = (IUISetting)view.GetChildElementById("base-n-format-setting");
        var dropDownList = (IUISelectDropDownList)formatSetting.InteractiveElement;

        int index = Array.FindIndex(dropDownList.Items, item => item.Value.Equals(BaseNumber.Base85));
        dropDownList.Select(index);

        var secondTool = new BaseNEncoderDecoderGuiTool(settingsProvider);
        UIToolView secondView = secondTool.View;
        var secondFormatSetting = (IUISetting)secondView.GetChildElementById("base-n-format-setting");
        var secondDropDownList = (IUISelectDropDownList)secondFormatSetting.InteractiveElement;
        secondDropDownList.SelectedItem.Value.Should().Be(BaseNumber.Base85);
        ((IUISwitch)secondView.GetChildElementById("base-n-conversion-mode-switch")).IsOn.Should().BeTrue();
    }

    private void SelectFormat(BaseNumber format)
    {
        int index = Array.FindIndex(_formatDropDownList.Items, item => item.Value.Equals(format));
        index.Should().BeGreaterThan(-1);
        _formatDropDownList.Select(index);
    }
}
