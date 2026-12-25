using DevToys.Tools.Tools.Converters.EnvJson;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class EnvJsonConverterGuiToolTests : TestBase
{
    private readonly EnvJsonConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public EnvJsonConverterGuiToolTests()
    {
        _tool = new EnvJsonConverterGuiTool();

        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("env-json-converter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("env-json-converter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("env-json-converter-info-bar");
    }

    [Fact]
    public void ShowJsonForIssueExample()
    {
        _inputText.Text("Usage=Direct\nLimitRequests=25\nConnectionString=whatever");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            ("{\n  \"Usage\": \"Direct\",\n  \"LimitRequests\": \"25\",\n  \"ConnectionString\": \"whatever\"\n}")
                .Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void UpdateOutputWhenInputChanges()
    {
        _inputText.Text("A=1");
        _outputText.Text.Should().Be("{\n  \"A\": \"1\"\n}".Replace("\n", Environment.NewLine));

        _inputText.Text("A=1\nB=2");
        _outputText.Text.Should().Be("{\n  \"A\": \"1\",\n  \"B\": \"2\"\n}".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Theory]
    [InlineData("A=1\nBROKEN", "Line 2 is not a KEY=VALUE assignment: the '=' sign is missing.")]
    [InlineData("=value", "Line 1 has no variable name before the '=' sign.")]
    [InlineData("BAD KEY=1", "Line 1 has an invalid variable name. Use letters, digits, '_', '.' or '-' only.")]
    [InlineData("A=\"unterminated", "Line 1 has a quoted value that is not closed.")]
    [InlineData("A=\"value\" extra", "Line 1 has unexpected characters after the closing quote.")]
    public void ShowErrorForInvalidInput(string input, string expectedDescription)
    {
        _infoBar.IsOpened.Should().BeFalse();

        _inputText.Text(input);

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid environment variables");
        _infoBar.Description.Should().Be(expectedDescription);
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputText.Text("BROKEN");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _inputText.Text("A=1");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("\"A\": \"1\"");

        _inputText.Text("BROKEN");

        _infoBar.IsOpened.Should().BeTrue();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("A=1");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);

        _inputText.Text("   \n  ");
        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}
