using DevToys.Tools.Tools.Testers.JsonComparer;

namespace DevToys.Tools.UnitTests.Tools.Testers.JsonComparer;

public sealed class JsonComparerGuiToolTests : TestBase
{
    private const string InvalidJsonTitle = "Invalid JSON";

    private readonly JsonComparerGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _originalInput;
    private readonly IUIMultiLineTextInput _modifiedInput;
    private readonly IUIMultiLineTextInput _output;
    private readonly IUIInfoBar _invalidJsonInfoBar;

    public JsonComparerGuiToolTests()
    {
        _tool = new JsonComparerGuiTool();
        _toolView = _tool.View;

        _originalInput = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-comparer-original-input");
        _modifiedInput = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-comparer-modified-input");
        _output = (IUIMultiLineTextInput)_toolView.GetChildElementById("json-comparer-output");
        _invalidJsonInfoBar = (IUIInfoBar)_toolView.GetChildElementById("json-comparer-error-info-bar");
    }

    [Fact]
    public void DefaultStateIsEmpty()
    {
        _originalInput.Text.Should().BeNullOrEmpty();
        _modifiedInput.Text.Should().BeNullOrEmpty();
        _output.Text.Should().BeNullOrEmpty();
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public async Task EqualDocumentsIgnoreFormattingAndKeyOrder()
    {
        _originalInput.Text("{\"a\":1,\"b\":{\"c\":true,\"d\":null}}");
        _modifiedInput.Text("{\n  \"b\": {\n    \"d\": null,\n    \"c\": true\n  },\n  \"a\": 1.0\n}");

        await _tool.WorkTask;

        _output.Text.Should().Be("No differences found.");
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public async Task DisplaysDifferencesBetweenDocuments()
    {
        _originalInput.Text("{\"name\":\"app\",\"port\":8080,\"old\":true}");
        _modifiedInput.Text("{\"name\":\"app\",\"port\":9090,\"extra\":\"value\"}");

        await _tool.WorkTask;

        string expected = string.Join(
            Environment.NewLine,
            "Differences: 1 added, 1 removed, 1 changed.",
            "~ /port: 8080 -> 9090",
            "- /old: true",
            "+ /extra: \"value\"");
        _output.Text.Should().Be(expected);
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public async Task UpdatesOutputWhenEitherInputChanges()
    {
        _originalInput.Text("{\"value\":1}");
        _modifiedInput.Text("{\"value\":2}");
        await _tool.WorkTask;

        _output.Text.Should().Contain("~ /value: 1 -> 2");

        _modifiedInput.Text("{\"value\":1}");
        await _tool.WorkTask;

        _output.Text.Should().Be("No differences found.");

        _originalInput.Text("{\"value\":3}");
        await _tool.WorkTask;

        _output.Text.Should().Contain("~ /value: 3 -> 1");
    }

    [Fact]
    public async Task InvalidOriginalJsonShowsError()
    {
        _modifiedInput.Text("{}");
        _originalInput.Text("{ invalid");

        await _tool.WorkTask;

        _output.Text.Should().Be(string.Empty);
        _invalidJsonInfoBar.IsOpened.Should().BeTrue();
        _invalidJsonInfoBar.Title.Should().Be(InvalidJsonTitle);
        _invalidJsonInfoBar.Description.Should().StartWith("Original JSON: ");
        _invalidJsonInfoBar.Description.Length.Should().BeGreaterThan("Original JSON: ".Length);
    }

    [Fact]
    public async Task InvalidModifiedJsonShowsError()
    {
        _originalInput.Text("{}");
        _modifiedInput.Text("{ invalid");

        await _tool.WorkTask;

        _output.Text.Should().Be(string.Empty);
        _invalidJsonInfoBar.IsOpened.Should().BeTrue();
        _invalidJsonInfoBar.Title.Should().Be(InvalidJsonTitle);
        _invalidJsonInfoBar.Description.Should().StartWith("Modified JSON: ");
        _invalidJsonInfoBar.Description.Length.Should().BeGreaterThan("Modified JSON: ".Length);
    }

    [Fact]
    public async Task CorrectingInvalidJsonClosesError()
    {
        _modifiedInput.Text("{}");
        _originalInput.Text("{ invalid");
        await _tool.WorkTask;
        _invalidJsonInfoBar.IsOpened.Should().BeTrue();

        _originalInput.Text("{}");
        await _tool.WorkTask;

        _output.Text.Should().Be("No differences found.");
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public async Task MakingModifiedJsonInvalidReplacesOriginalError()
    {
        _modifiedInput.Text("{}");
        _originalInput.Text("{ invalid");
        await _tool.WorkTask;
        _invalidJsonInfoBar.Description.Should().StartWith("Original JSON: ");

        _originalInput.Text("{}");
        _modifiedInput.Text("{ also invalid");

        await _tool.WorkTask;

        _output.Text.Should().Be(string.Empty);
        _invalidJsonInfoBar.IsOpened.Should().BeTrue();
        _invalidJsonInfoBar.Description.Should().StartWith("Modified JSON: ");
    }

    [Fact]
    public async Task EmptyInputClearsOutputAndError()
    {
        _originalInput.Text("{ invalid");
        _modifiedInput.Text("{}");
        await _tool.WorkTask;
        _invalidJsonInfoBar.IsOpened.Should().BeTrue();

        _originalInput.Text(string.Empty);

        await _tool.WorkTask;

        _output.Text.Should().Be(string.Empty);
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public async Task OneEmptyInputShowsNoErrorAndNoOutput()
    {
        _originalInput.Text("{\"a\":1}");

        await _tool.WorkTask;

        _output.Text.Should().Be(string.Empty);
        _invalidJsonInfoBar.IsOpened.Should().BeFalse();
    }
}
