using System.Text.Json;
using DevToys.Tools.Tools.Converters.JsonSchema;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class JsonSchemaGeneratorGuiToolTests : TestBase
{
    private const string Dialect = "https://json-schema.org/draft/2020-12/schema";

    private readonly JsonSchemaGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public JsonSchemaGeneratorGuiToolTests()
    {
        _tool = new JsonSchemaGeneratorGuiTool();

        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-schema-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-schema-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("json-schema-info-bar");
    }

    [Fact]
    public void GeneratesSchemaForObject()
    {
        _inputText.Text("{\"name\":\"DevToys\",\"version\":1}");

        string expected =
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\",\n"
            + "  \"properties\": {\n"
            + "    \"name\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"version\": {\n"
            + "      \"type\": \"integer\"\n"
            + "    }\n"
            + "  },\n"
            + "  \"required\": [\n"
            + "    \"name\",\n"
            + "    \"version\"\n"
            + "  ]\n"
            + "}";

        _outputText.Text.Should().Be(expected.Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void GeneratesSchemaForArray()
    {
        _inputText.Text("[{\"id\":1},{\"id\":2,\"label\":\"two\"}]");

        string output = _outputText.Text;

        using var document = JsonDocument.Parse(output);
        document.RootElement.GetProperty("type").GetString().Should().Be("array");
        JsonElement items = document.RootElement.GetProperty("items");
        items.GetProperty("type").GetString().Should().Be("object");
        items.GetProperty("properties").TryGetProperty("id", out _).Should().BeTrue();
        items.GetProperty("properties").TryGetProperty("label", out _).Should().BeTrue();
        items.GetProperty("required").GetArrayLength().Should().Be(1);
        items.GetProperty("required")[0].GetString().Should().Be("id");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void InvalidJsonShowsErrorWithLine()
    {
        _inputText.Text("{\n  \"a\": }");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot generate JSON Schema");
        _infoBar.Description.Should().StartWith("Invalid JSON at line 2, position ");
    }

    [Fact]
    public void FixingInputClosesError()
    {
        _inputText.Text("{");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("{\"a\":1}");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("\"a\"");
    }

    [Fact]
    public void ClearingInputClearsOutputAndClosesInfoBar()
    {
        _inputText.Text("{\"a\":1}");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void WhitespaceInputKeepsInfoBarClosed()
    {
        _inputText.Text("   \n\t");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void GeneratesSchemaForEmptyObject()
    {
        _inputText.Text("{}");

        string expected =
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\"\n"
            + "}";

        _outputText.Text.Should().Be(expected.Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ErrorAfterSuccessClearsOutput()
    {
        _inputText.Text("{\"a\":1}");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text("{\"a\":}");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
    }

    [Fact]
    public void OnDataReceivedLoadsJson()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Json, "{\"x\":true}");

        _inputText.Text.Should().Be("{\"x\":true}");
        _outputText.Text.Should().Contain("\"x\"");
        _outputText.Text.Should().Contain("\"boolean\"");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceivedIgnoresOtherDataTypes()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "not json");

        _inputText.Text.Should().BeEmpty();
        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }
}
