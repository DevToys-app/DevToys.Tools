using DevToys.Tools.Tools.EncodersDecoders.UriParser;

namespace DevToys.Tools.UnitTests.Tools.EncodersDecoders;

public sealed class UriParserGuiToolTests : TestBase
{
    private readonly UriParserGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;
    private readonly IUISwitch _queryStringModeSwitch;

    public UriParserGuiToolTests()
    {
        _tool = new UriParserGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("uri-parser-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("uri-parser-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("uri-parser-info-bar");
        _queryStringModeSwitch = (IUISwitch)((IUISetting)_toolView.GetChildElementById("uri-parser-query-string-mode-setting")).InteractiveElement;
    }

    [Fact]
    public void ParseUriAndShowComponentsAsJson()
    {
        _inputText.Text("https://example.com:8080/path?x=1#top");

        string expected =
            "{\n"
            + "  \"scheme\": \"https\",\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": \"example.com\",\n"
            + "  \"port\": 8080,\n"
            + "  \"path\": \"/path\",\n"
            + "  \"query\": \"x=1\",\n"
            + "  \"fragment\": \"top\",\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"x\",\n"
            + "      \"value\": \"1\"\n"
            + "    }\n"
            + "  ]\n"
            + "}";

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(expected.Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void UpdateOutputWhenInputChanges()
    {
        _inputText.Text("https://example.com");
        _outputText.Text.Should().Contain("\"scheme\": \"https\"");
        _outputText.Text.Should().NotContain("\"path\": \"/b\"");

        _inputText.Text("http://example.com/b");

        _outputText.Text.Should().Contain("\"scheme\": \"http\"");
        _outputText.Text.Should().Contain("\"path\": \"/b\"");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("https://example.com/?a=1");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void WhitespaceInputKeepsInfoBarClosed()
    {
        _inputText.Text("   ");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void QueryStringModeShouldBeOffByDefault()
    {
        _queryStringModeSwitch.IsOn.Should().BeFalse();
    }

    [Fact]
    public void QueryStringModeSwitchParsesRawQueryString()
    {
        _inputText.Text("a=1&b=2");
        _outputText.Text.Should().Contain("\"path\": \"a=1&b=2\"");
        _outputText.Text.Should().Contain("\"query\": null");

        _queryStringModeSwitch.On();

        _outputText.Text.Should().Contain("\"path\": \"\"");
        _outputText.Text.Should().Contain("\"query\": \"a=1&b=2\"");
        _outputText.Text.Should().Contain("\"name\": \"a\"");
        _infoBar.IsOpened.Should().BeFalse();

        _queryStringModeSwitch.Off();

        _outputText.Text.Should().Contain("\"path\": \"a=1&b=2\"");
        _outputText.Text.Should().Contain("\"query\": null");
    }

    [Fact]
    public void ShowErrorForInvalidPort()
    {
        _inputText.Text("https://example.com:notaport/");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot parse URI");
        _infoBar.Description.Should().Be("Invalid port \"notaport\". A port must be a number between 0 and 65535.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorForInvalidHost()
    {
        _inputText.Text("http://[::1/");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot parse URI");
        _infoBar.Description.Should().Be("Invalid host \"[::1\".");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorForInvalidScheme()
    {
        _inputText.Text("1http://example.com");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot parse URI");
        _infoBar.Description.Should().Be("Invalid scheme \"1http\". A scheme must start with a letter and only contain letters, digits, '+', '-', or '.'.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputText.Text("https://example.com:abc/");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("https://example.com/");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("\"host\": \"example.com\"");

        _inputText.Text("https://example.com:abc/");
        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void OnDataReceivedLoadsText()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "https://example.com/?a=1");

        _inputText.Text.Should().Be("https://example.com/?a=1");
        _outputText.Text.Should().Contain("\"name\": \"a\"");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceivedIgnoresOtherDataTypes()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Json, "{\"a\":1}");

        _inputText.Text.Should().BeEmpty();
        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }
}
