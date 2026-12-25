using System.Globalization;
using System.Text;
using DevToys.Tools.Tools.Graphic.SvgMinifier;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

public sealed class SvgMinifierGuiToolTests : TestBase
{
    private readonly SvgMinifierGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public SvgMinifierGuiToolTests()
    {
        _tool = new SvgMinifierGuiTool();

        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("svg-minifier-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("svg-minifier-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("svg-minifier-info-bar");
    }

    [Fact]
    public void MinifyValidSvgAndShowSavings()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <!-- icon -->\n  <rect width=\"10\" height=\"10\"/>\n</svg>";
        string expectedOutput = "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"10\" height=\"10\" /></svg>";

        _inputText.Text(input);

        _outputText.Text.Should().Be(expectedOutput);
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Informational);
        _infoBar.Title.Should().Be("SVG minified");

        int originalBytes = Encoding.UTF8.GetByteCount(input);
        int minifiedBytes = Encoding.UTF8.GetByteCount(expectedOutput);
        double savedPercent = (originalBytes - minifiedBytes) * 100.0 / originalBytes;
        string expectedDescription = string.Format(
            CultureInfo.InvariantCulture,
            "Original: {0} bytes, minified: {1} bytes, {2:0.#}% smaller",
            originalBytes,
            minifiedBytes,
            savedPercent);
        _infoBar.Description.Should().Be(expectedDescription);
    }

    [Fact]
    public void UpdateOutputWhenInputChanges()
    {
        _inputText.Text("<svg xmlns=\"http://www.w3.org/2000/svg\"><g><rect width=\"1\" height=\"1\" /></g></svg>");
        _outputText.Text.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><g><rect width=\"1\" height=\"1\" /></g></svg>");

        _inputText.Text("<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <circle r=\"5\"/>\n</svg>");
        _outputText.Text.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><circle r=\"5\" /></svg>");
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Informational);
    }

    [Fact]
    public void ShowErrorForInvalidXml()
    {
        _infoBar.IsOpened.Should().BeFalse();

        _inputText.Text("<svg xmlns=\"http://www.w3.org/2000/svg\"><g></svg>");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid SVG");
        _infoBar.Description.Should().NotBeNullOrEmpty();
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void ShowErrorForNonSvgDocument()
    {
        _inputText.Text("<html><body /></html>");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid SVG");
        _infoBar.Description.Should().Be("The input is not an SVG document: the root element must be <svg>.");
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void SwitchFromErrorBackToInformational()
    {
        _inputText.Text("<svg><g></svg>");
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _inputText.Text("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\"/></svg>");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Informational);
        _infoBar.Title.Should().Be("SVG minified");
        _outputText.Text.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\" /></svg>");
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\"/></svg>");
        _outputText.Text.Should().NotBeEmpty();
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text(string.Empty);
        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);

        _inputText.Text("   \n  ");
        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}
