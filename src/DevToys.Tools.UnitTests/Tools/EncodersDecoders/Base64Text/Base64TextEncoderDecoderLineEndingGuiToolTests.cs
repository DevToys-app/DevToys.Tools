using DevToys.Tools.Tools.EncodersDecoders.Base64Text;

namespace DevToys.Tools.UnitTests.Tools.EncodersDecoders.Base64Text;

public sealed class Base64TextEncoderDecoderLineEndingGuiToolTests : TestBase
{
    private readonly Base64TextEncoderDecoderGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputBox;
    private readonly IUIMultiLineTextInput _outputBox;
    private readonly IUISwitch _conversionModeSwitch;
    private readonly IUISwitch _multilineModeSwitch;
    private readonly IUISelectDropDownList _lineEndingList;

    public Base64TextEncoderDecoderLineEndingGuiToolTests()
    {
        _tool = new Base64TextEncoderDecoderGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("base64-text-input-box");
        _outputBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("base64-text-output-box");
        _conversionModeSwitch = (IUISwitch)_toolView.GetChildElementById("base64-text-conversion-mode-switch");
        _multilineModeSwitch = (IUISwitch)_toolView.GetChildElementById("base64-text-multiline-mode-switch");
        _lineEndingList = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("base64-text-line-ending-setting")).InteractiveElement;
    }

    [Fact]
    public void LineEndingSettingOffersKeepOriginalLfAndCrLf()
    {
        _lineEndingList.SelectedItem!.Text.Should().Be("Keep as-is");

        _lineEndingList.Select(1);
        _lineEndingList.SelectedItem!.Text.Should().Be("LF (\\n)");

        _lineEndingList.Select(2);
        _lineEndingList.SelectedItem!.Text.Should().Be("CRLF (\\r\\n)");
    }

    [Fact]
    public async Task EncodeWithDefaultLineEndingKeepsLineEndingsAsIs()
    {
        const string input = "line1\r\nline2\rline3\nline4";

        _inputBox.Text(input);
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("bGluZTENCmxpbmUyDWxpbmUzCmxpbmU0");
    }

    [Fact]
    public async Task EncodeWithLineFeedNormalizesLineEndings()
    {
        _lineEndingList.Select(1); // LF

        _inputBox.Text("line1\r\nline2\rline3\nline4");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("bGluZTEKbGluZTIKbGluZTMKbGluZTQ=");
    }

    [Fact]
    public async Task EncodeWithCarriageReturnLineFeedNormalizesLineEndings()
    {
        _lineEndingList.Select(2); // CRLF

        _inputBox.Text("line1\nline2\rline3\r\nline4");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("bGluZTENCmxpbmUyDQpsaW5lMw0KbGluZTQ=");
    }

    [Fact]
    public async Task DecodeWithLineFeedNormalizesLineEndings()
    {
        _conversionModeSwitch.Off(); // Decode
        _lineEndingList.Select(1); // LF

        _inputBox.Text("bGluZTENCmxpbmUyDWxpbmUz");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("line1\nline2\nline3");
    }

    [Fact]
    public async Task DecodeWithCarriageReturnLineFeedNormalizesLineEndings()
    {
        _conversionModeSwitch.Off(); // Decode
        _lineEndingList.Select(2); // CRLF

        _inputBox.Text("bGluZTEKbGluZTINbGluZTM=");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("line1\r\nline2\r\nline3");
    }

    [Fact]
    public async Task MultilineEncodeWithLineFeedUsesLineFeed()
    {
        _multilineModeSwitch.On();
        _lineEndingList.Select(1); // LF

        _inputBox.Text("line1\r\nline2\nline3");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("bGluZTE=\nbGluZTI=\nbGluZTM=");
    }

    [Fact]
    public async Task MultilineDecodeWithCarriageReturnLineFeedUsesCarriageReturnLineFeed()
    {
        _conversionModeSwitch.Off(); // Decode
        _multilineModeSwitch.On();
        _lineEndingList.Select(2); // CRLF

        _inputBox.Text("bGluZTE=\nbGluZTI=");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("line1\r\nline2");
    }

    [Fact]
    public async Task MultilineWithDefaultLineEndingUsesEnvironmentNewLine()
    {
        _multilineModeSwitch.On();

        _inputBox.Text("line1\r\nline2");
        await _tool.WorkTask;

        _outputBox.Text.Should().Be("bGluZTE=" + Environment.NewLine + "bGluZTI=");
    }
}
