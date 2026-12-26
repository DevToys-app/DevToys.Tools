using DevToys.Tools.Models;
using DevToys.Tools.Tools.Converters.SvgToCss;

namespace DevToys.Tools.UnitTests.Tools.Converters.SvgToCss;

public sealed class SvgToCssConverterGuiToolTests : TestBase
{
    private const string SimpleSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><rect width=\"10\" height=\"10\" fill=\"#ff0000\"/></svg>";

    private readonly ISettingsProvider _settingsProvider;
    private readonly SvgToCssConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public SvgToCssConverterGuiToolTests()
    {
        _settingsProvider = new MockISettingsProvider();
        _tool = new SvgToCssConverterGuiTool(_settingsProvider);
        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("svg-to-css-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("svg-to-css-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("svg-to-css-info-bar");
    }

    [Fact]
    public void ConvertUrlEncodedByDefault()
    {
        _inputText.Text(SimpleSvg);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "background-image: url(\"data:image/svg+xml,"
            + "%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%20width%3D%2210%22%20height%3D%2210%22%3E"
            + "%3Crect%20width%3D%2210%22%20height%3D%2210%22%20fill%3D%22%23ff0000%22%2F%3E%3C%2Fsvg%3E\");");
    }

    [Fact]
    public void ConvertBase64WhenSelected()
    {
        _settingsProvider.SetSetting(SvgToCssConverterGuiTool.encoding, SvgToCssEncoding.Base64);

        _inputText.Text(SimpleSvg);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "background-image: url(\"data:image/svg+xml;base64,"
            + "PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIxMCIgaGVpZ2h0PSIxMCI+"
            + "PHJlY3Qgd2lkdGg9IjEwIiBoZWlnaHQ9IjEwIiBmaWxsPSIjZmYwMDAwIi8+PC9zdmc+\");");
    }

    [Fact]
    public void InvalidSvgShowsErrorAndClearsOutput()
    {
        _inputText.Text(SimpleSvg);
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text("<svg><rect></svg>");

        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void CorrectingInvalidSvgClosesError()
    {
        _inputText.Text("<svg><rect></svg>");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("<svg/>");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("background-image: url(\"data:image/svg+xml,%3Csvg%2F%3E\");");
    }

    [Fact]
    public void ClearingInputClearsOutputAndError()
    {
        _inputText.Text("<svg><rect></svg>");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().BeEmpty();
    }
}