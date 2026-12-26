using DevToys.Tools.Models;
using DevToys.Tools.Tools.EncodersDecoders.HexAscii;

namespace DevToys.Tools.UnitTests.Tools.EncodersDecoders.HexAscii;

public sealed class HexAsciiEncoderDecoderGuiToolTests : TestBase
{
    private const string InvalidHexTitle = "Invalid hexadecimal value";
    private const string InvalidHexCharacterMessage = "The input contains characters that are not valid hexadecimal digits.";
    private const string OddHexDigitsMessage = "The hexadecimal value must contain an even number of digits.";
    private const string InvalidUtf8Message = "The hexadecimal value does not decode to valid UTF-8 text.";

    private readonly HexAsciiEncoderDecoderGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISelectDropDownList _conversionModeDropDownList;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _invalidHexInfoBar;

    public HexAsciiEncoderDecoderGuiToolTests()
    {
        _tool = new HexAsciiEncoderDecoderGuiTool(new MockISettingsProvider());
        _toolView = _tool.View;

        _conversionModeDropDownList = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("hex-ascii-conversion-mode-setting")).InteractiveElement;
        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("hex-ascii-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("hex-ascii-output");
        _invalidHexInfoBar = (IUIInfoBar)_toolView.GetChildElementById("hex-ascii-error-info-bar");
    }

    [Fact]
    public void DefaultStateUsesHexToTextMode()
    {
        _conversionModeDropDownList.SelectedItem.Should().NotBeNull();
        _conversionModeDropDownList.SelectedItem!.Value.Should().Be(HexAsciiConversionMode.HexToAscii);
        _inputText.Text.Should().BeNullOrEmpty();
        _outputText.Text.Should().BeNullOrEmpty();
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Theory]
    [InlineData("37303538", "7058")]
    [InlineData("37-30-35-38", "7058")]
    [InlineData("37 30 35 38", "7058")]
    [InlineData("37:30:35:38", "7058")]
    [InlineData("0x37 0x30 0x35 0x38", "7058")]
    [InlineData("48656C6C6F", "Hello")]
    [InlineData("68656c6c6f", "hello")]
    [InlineData("E4BDA0E5A5BD", "你好")]
    [InlineData("37-30-35-38 31-32", "705812")]
    public void HexToTextUpdatesOutput(string input, string expected)
    {
        _inputText.Text(input);

        _outputText.Text.Should().Be(expected);
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Theory]
    [InlineData("373", OddHexDigitsMessage)]
    [InlineData("37ZZ", InvalidHexCharacterMessage)]
    [InlineData("FF", InvalidUtf8Message)]
    public void InvalidHexShowsError(string input, string expectedMessage)
    {
        _inputText.Text(input);

        _outputText.Text.Should().Be(string.Empty);
        _invalidHexInfoBar.IsOpened.Should().BeTrue();
        _invalidHexInfoBar.Title.Should().Be(InvalidHexTitle);
        _invalidHexInfoBar.Description.Should().Be(expectedMessage);
    }

    [Fact]
    public void EmptyInputClearsOutputAndError()
    {
        _inputText.Text("37ZZ");
        _invalidHexInfoBar.IsOpened.Should().BeTrue();

        _inputText.Text(string.Empty);

        _outputText.Text.Should().Be(string.Empty);
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void WhitespaceOnlyInputProducesEmptyOutput()
    {
        _inputText.Text("   ");

        _outputText.Text.Should().Be(string.Empty);
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void CorrectingInputClosesError()
    {
        _inputText.Text("37ZZ");
        _invalidHexInfoBar.IsOpened.Should().BeTrue();

        _inputText.Text("3730");

        _outputText.Text.Should().Be("70");
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SwitchingToTextToHexSwapsInputAndOutput()
    {
        _inputText.Text("37303538");
        _outputText.Text.Should().Be("7058");

        _conversionModeDropDownList.Select(1);

        _conversionModeDropDownList.SelectedItem!.Value.Should().Be(HexAsciiConversionMode.AsciiToHex);
        _inputText.Text.Should().Be("7058");
        _outputText.Text.Should().Be("37303538");
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Theory]
    [InlineData("7058", "37303538")]
    [InlineData("Hello", "48656C6C6F")]
    [InlineData("你好", "E4BDA0E5A5BD")]
    [InlineData("😀", "F09F9880")]
    [InlineData("ZZ", "5A5A")]
    [InlineData("", "")]
    public void TextToHexUpdatesOutput(string input, string expected)
    {
        _conversionModeDropDownList.Select(1);
        _inputText.Text(input);

        _outputText.Text.Should().Be(expected);
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SwitchingBackToHexToTextSwapsInputAndOutput()
    {
        _conversionModeDropDownList.Select(1);
        _inputText.Text("Hi");
        _outputText.Text.Should().Be("4869");

        _conversionModeDropDownList.Select(0);

        _conversionModeDropDownList.SelectedItem!.Value.Should().Be(HexAsciiConversionMode.HexToAscii);
        _inputText.Text.Should().Be("4869");
        _outputText.Text.Should().Be("Hi");
    }

    [Fact]
    public void SwitchingModeClearsPreviousError()
    {
        _inputText.Text("37ZZ");
        _invalidHexInfoBar.IsOpened.Should().BeTrue();

        _conversionModeDropDownList.Select(1);

        _outputText.Text.Should().Be(string.Empty);
        _invalidHexInfoBar.IsOpened.Should().BeFalse();
    }
}
