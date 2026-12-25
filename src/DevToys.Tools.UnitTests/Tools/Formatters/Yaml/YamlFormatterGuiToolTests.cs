using System.Globalization;
using DevToys.Tools.Tools.Formatters.Yaml;

namespace DevToys.Tools.UnitTests.Tools.Formatters.Yaml;

public sealed class YamlFormatterGuiToolTests : TestBase
{
    private readonly YamlFormatterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputTextArea;
    private readonly IUIMultiLineTextInput _outputTextArea;
    private readonly IUISelectDropDownList _indentationSetting;
    private readonly IUIInfoBar _infoBar;

    public YamlFormatterGuiToolTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        _tool = new YamlFormatterGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("yaml-formatter-input-text-area");
        _outputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("yaml-formatter-output-text-area");
        _indentationSetting = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("yaml-formatter-indentation-setting")).InteractiveElement;
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("yaml-formatter-info-bar");
    }

    [Fact]
    public void StartEmpty()
    {
        _outputTextArea.Text.Should().BeEmpty();
        _inputTextArea.SyntaxColorizationLanguageName.Should().Be("yaml");
        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("yaml");
        _indentationSetting.SelectedItem.Text.Should().Be("2 spaces");
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void FormatWhenInputChanges()
    {
        _inputTextArea.Text(Lines(
            "a:    1",
            "b:",
            "      - x",
            "      - y"));

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().Be(Lines(
            "a: 1",
            "b:",
            "  - x",
            "  - y"));
    }

    [Fact]
    public void ApplySelectedIndentation()
    {
        _inputTextArea.Text(Lines(
            "a: 1",
            "b:",
            "  - x"));
        _outputTextArea.Text.Should().Be(Lines(
            "a: 1",
            "b:",
            "  - x"));

        _indentationSetting.Select(1); // Select FourSpaces
        _outputTextArea.Text.Should().Be(Lines(
            "a: 1",
            "b:",
            "    - x"));
    }

    [Fact]
    public void ShowErrorWithLocationForInvalidYaml()
    {
        _inputTextArea.Text(Lines(
            "a: 1",
            " b: 2"));

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid YAML");
        _infoBar.Description.Should().Be("Line 2, column 3: While scanning a plain scalar value, found invalid mapping.");
        _outputTextArea.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowGenericErrorForPlainScannerError()
    {
        _inputTextArea.Text(Lines(
            "a: [1, 2",
            "b: c"));

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid YAML");
        _infoBar.Description.Should().Be("The input is not valid YAML.");
        _outputTextArea.Text.Should().BeEmpty();
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputTextArea.Text("a: 1\n b: 2");
        _infoBar.IsOpened.Should().BeTrue();

        _inputTextArea.Text(Lines(
            "a: 1",
            "b: 2"));

        _infoBar.IsOpened.Should().BeFalse();
        _outputTextArea.Text.Should().Be(Lines(
            "a: 1",
            "b: 2"));
    }

    [Fact]
    public void ClearOutputForBlankInput()
    {
        _inputTextArea.Text("a: 1");
        _outputTextArea.Text.Should().NotBeEmpty();

        _inputTextArea.Text("   ");

        _outputTextArea.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}
