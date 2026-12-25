using System.Globalization;
using DevToys.Tools.Tools.Formatters.Html;

namespace DevToys.Tools.UnitTests.Tools.Formatters.Html;

public sealed class HtmlMinifierBeautifierGuiToolTests : TestBase
{
    private readonly HtmlMinifierBeautifierGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputTextArea;
    private readonly IUIMultiLineTextInput _outputTextArea;
    private readonly IUISelectDropDownList _modeSetting;
    private readonly IUISelectDropDownList _indentationSetting;

    public HtmlMinifierBeautifierGuiToolTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        _tool = new HtmlMinifierBeautifierGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("html-formatter-input-text-area");
        _outputTextArea = (IUIMultiLineTextInput)_toolView.GetChildElementById("html-formatter-output-text-area");
        _modeSetting = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("html-formatter-mode-setting")).InteractiveElement;
        _indentationSetting = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("html-formatter-indentation-setting")).InteractiveElement;
    }

    [Fact]
    public void StartEmptyInBeautifyMode()
    {
        _outputTextArea.Text.Should().BeEmpty();
        _inputTextArea.SyntaxColorizationLanguageName.Should().Be("html");
        _outputTextArea.SyntaxColorizationLanguageName.Should().Be("html");
        _modeSetting.SelectedItem.Text.Should().Be("Beautify");
        _indentationSetting.SelectedItem.Text.Should().Be("2 spaces");
    }

    [Fact]
    public void BeautifyWhenInputChanges()
    {
        _inputTextArea.Text("<div><p>Hi</p></div>");

        _outputTextArea.Text.Should().Be(Lines(
            "<div>",
            "  <p>",
            "    Hi",
            "  </p>",
            "</div>"));
    }

    [Fact]
    public void MinifyWhenSwitchingMode()
    {
        _inputTextArea.Text("<div>" + Environment.NewLine + "  <p>Hi</p>" + Environment.NewLine + "</div>");
        _outputTextArea.Text.Should().NotBeEmpty();

        _modeSetting.Select(1); // Select Minify

        _outputTextArea.Text.Should().Be("<div><p>Hi</p></div>");
    }

    [Fact]
    public void ApplySelectedIndentation()
    {
        _inputTextArea.Text("<div><span>a</span></div>");
        _outputTextArea.Text.Should().Be(Lines(
            "<div>",
            "  <span>a</span>",
            "</div>"));

        _indentationSetting.Select(1); // Select FourSpaces
        _outputTextArea.Text.Should().Be(Lines(
            "<div>",
            "    <span>a</span>",
            "</div>"));

        _indentationSetting.Select(2); // Select OneTab
        _outputTextArea.Text.Should().Be(Lines(
            "<div>",
            "\t<span>a</span>",
            "</div>"));
    }

    [Fact]
    public void ClearOutputForBlankInput()
    {
        _inputTextArea.Text("<p>a</p>");
        _outputTextArea.Text.Should().NotBeEmpty();

        _inputTextArea.Text("   ");

        _outputTextArea.Text.Should().BeEmpty();
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}
