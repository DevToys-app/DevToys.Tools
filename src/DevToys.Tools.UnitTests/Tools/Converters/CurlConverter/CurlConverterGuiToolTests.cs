using System.Globalization;
using DevToys.Tools.Tools.Converters.CurlConverter;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public class CurlConverterGuiToolTests : TestBase
{
    private readonly UIToolView _toolView;
    private readonly CurlConverterGuiTool _tool;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public CurlConverterGuiToolTests()
    {
        _tool = new CurlConverterGuiTool();
        _toolView = _tool.View;
        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("curl-converter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("curl-converter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("curl-converter-info-bar");
    }

    [Fact]
    public void DefaultState_HasNoOutputAndNoError()
    {
        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ValidCommand_ShowsHttpRequest()
    {
        _inputText.Text("curl https://example.com/api -H 'Accept: application/json'");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "GET /api HTTP/1.1\n"
            + "Host: example.com\n"
            + "Accept: application/json");
    }

    [Fact]
    public void InvalidCommand_ShowsInfoBarError()
    {
        _inputText.Text("wget https://example.com");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be(CurlConverter.InvalidInputTitle);
        _infoBar.Description.Should().Be(
            string.Format(CultureInfo.CurrentCulture, CurlConverter.InvalidCommandMessage, "wget"));
    }

    [Fact]
    public void UnsupportedOption_ShowsInfoBarError()
    {
        _inputText.Text("curl https://example.com -F 'file=@a.txt'");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(
            string.Format(CultureInfo.CurrentCulture, CurlConverter.UnsupportedOptionMessage, "-F"));
    }

    [Fact]
    public void InvalidThenValidCommand_ClosesErrorAndShowsRequest()
    {
        _inputText.Text("curl https://example.com -d @payload.json");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("curl -I https://example.com/health");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "HEAD /health HTTP/1.1\n"
            + "Host: example.com");
    }

    [Fact]
    public void ValidThenWhitespaceInput_ClearsOutputAndClosesError()
    {
        _inputText.Text("curl https://example.com");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text("   \n  ");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceived_Text_SetsInputAndConverts()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "curl https://example.com/data");

        _inputText.Text.Should().Be("curl https://example.com/data");
        _outputText.Text.Should().Be(
            "GET /data HTTP/1.1\n"
            + "Host: example.com");
    }
}
