using System.Globalization;
using DevToys.Tools.Tools.Converters.JsonXml;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class JsonXmlConverterGuiToolTests : TestBase
{
    private readonly JsonXmlConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputTextArea;
    private readonly IUIMultiLineTextInput _outputTextArea;
    private readonly IUIInfoBar _infoBar;
    private readonly IUISelectDropDownList _conversionSetting;
    private readonly IUISelectDropDownList _indentationSetting;

    public JsonXmlConverterGuiToolTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        _tool = new JsonXmlConverterGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-xml-input-text-area");
        _outputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-xml-output-text-area");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("json-xml-info-bar");
        _conversionSetting = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("json-xml-conversion-setting")).InteractiveElement;
        _indentationSetting = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("json-xml-indentation-setting")).InteractiveElement;
    }

    [Fact]
    public void StartEmptyInXmlToJsonMode()
    {
        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().BeEmpty();
        _inputTextArea.SyntaxColorizationLanguageName.Should().Be("xml");
        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("json");
    }

    [Fact]
    public void ConvertXmlToJsonWhenInputChanges()
    {
        _inputTextArea.Text("<root><a>1</a></root>");

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"1\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ShowErrorForInvalidXml()
    {
        _inputTextArea.Text("<root><a></root>");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid input");
        _infoBar.Description.Should().StartWith("The input is not well-formed XML: ");
        _outputTextArea.Text.Should().BeEmpty();

        _inputTextArea.Text("<root><a>1</a></root>");

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().Contain("\"a\": \"1\"");
    }

    [Fact]
    public void ClearOutputForBlankInput()
    {
        _inputTextArea.Text("<root><a>1</a></root>");
        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().NotBeEmpty();

        _inputTextArea.Text("   ");

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().BeEmpty();
    }

    [Fact]
    public void ConvertJsonToXmlWhenSwitchingMode()
    {
        _inputTextArea.Text("<root><a>1</a></root>");
        _outputTextArea.Text.Should().NotBeEmpty();

        _conversionSetting.Select(1); // Select JsonToXml

        _inputTextArea.SyntaxColorizationLanguageName.Should().Be("json");
        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("xml");
        _outputTextArea.Text.Should().Be(Lines(
            "<root>",
            "  <a>1</a>",
            "</root>"));
    }

    [Fact]
    public void ConvertJsonWithAttributesArrayAndText()
    {
        _conversionSetting.Select(1);

        _inputTextArea.Text("{\"root\":{\"@id\":\"1\",\"item\":[1,2],\"#text\":\"note\"}}");

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().Be(Lines(
            "<root id=\"1\">",
            "  note",
            "  <item>1</item>",
            "  <item>2</item>",
            "</root>"));
    }

    [Fact]
    public void ShowErrorForInvalidJson()
    {
        _conversionSetting.Select(1);

        _inputTextArea.Text("{\"root\":");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid input");
        _infoBar.Description.Should().StartWith("The input is not valid JSON: ");
        _outputTextArea.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorForInvalidJsonRoot()
    {
        _conversionSetting.Select(1);

        _inputTextArea.Text("[1,2]");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(
            "The JSON root must be an object with exactly one property whose value is not an array, so that it maps to a single XML root element.");
        _outputTextArea.Text.Should().BeEmpty();
    }

    [Fact]
    public void ApplySelectedIndentation()
    {
        _inputTextArea.Text("<root><a><b>1</b></a></root>");
        _outputTextArea.Text.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": {",
            "      \"b\": \"1\"",
            "    }",
            "  }",
            "}"));

        _indentationSetting.Select(3); // Select Minified
        _outputTextArea.Text.Should().Be("{\"root\":{\"a\":{\"b\":\"1\"}}}");

        _indentationSetting.Select(2); // Select OneTab
        _outputTextArea.Text.Should().Be(Lines(
            "{",
            "\t\"root\": {",
            "\t\t\"a\": {",
            "\t\t\t\"b\": \"1\"",
            "\t\t}",
            "\t}",
            "}"));

        _indentationSetting.Select(1); // Select FourSpaces
        _outputTextArea.Text.Should().Be(Lines(
            "{",
            "    \"root\": {",
            "        \"a\": {",
            "            \"b\": \"1\"",
            "        }",
            "    }",
            "}"));
    }

    [Fact]
    public void ConvertSmartDetectedData()
    {
        _tool.OnDataReceived("xml", "<root><a>1</a></root>");

        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("json");
        _outputTextArea.Text.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"1\"",
            "  }",
            "}"));

        _tool.OnDataReceived("json", "{\"root\":{\"a\":\"1\"}}");

        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("xml");
        _outputTextArea.Text.Should().Be(Lines(
            "<root>",
            "  <a>1</a>",
            "</root>"));
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}