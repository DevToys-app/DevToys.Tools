using DevToys.Tools.Tools.Graphic.ColorContrast;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

public sealed class ColorContrastCheckerGuiToolTests : TestBase
{
    private readonly ColorContrastCheckerGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _foregroundInput;
    private readonly IUISingleLineTextInput _backgroundInput;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public ColorContrastCheckerGuiToolTests()
    {
        _tool = new ColorContrastCheckerGuiTool();

        _toolView = _tool.View;

        _foregroundInput = (IUISingleLineTextInput)_toolView.GetChildElementById("color-contrast-foreground-input");
        _backgroundInput = (IUISingleLineTextInput)_toolView.GetChildElementById("color-contrast-background-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("color-contrast-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("color-contrast-info-bar");
    }

    [Fact]
    public void ShowPassAndFailForAccessiblePair()
    {
        _foregroundInput.Text("#767676");
        _backgroundInput.Text("#FFFFFF");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Contrast ratio: 4.54:1" + Environment.NewLine +
            "Foreground: #767676" + Environment.NewLine +
            "Background: #FFFFFF" + Environment.NewLine +
            "Normal text, AA (4.5:1): Pass" + Environment.NewLine +
            "Normal text, AAA (7:1): Fail" + Environment.NewLine +
            "Large text, AA (3:1): Pass" + Environment.NewLine +
            "Large text, AAA (4.5:1): Pass");
    }

    [Fact]
    public void ShowMaximumContrastForBlackOnWhite()
    {
        _foregroundInput.Text("#000");
        _backgroundInput.Text("#FFF");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Contrast ratio: 21.00:1" + Environment.NewLine +
            "Foreground: #000000" + Environment.NewLine +
            "Background: #FFFFFF" + Environment.NewLine +
            "Normal text, AA (4.5:1): Pass" + Environment.NewLine +
            "Normal text, AAA (7:1): Pass" + Environment.NewLine +
            "Large text, AA (3:1): Pass" + Environment.NewLine +
            "Large text, AAA (4.5:1): Pass");
    }

    [Fact]
    public void ShowCompositeColorsForTranslucentForeground()
    {
        _foregroundInput.Text("#00000080");
        _backgroundInput.Text("#FFFFFF");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Contrast ratio: 4.00:1" + Environment.NewLine +
            "Foreground: #7F7F7F" + Environment.NewLine +
            "Background: #FFFFFF" + Environment.NewLine +
            "Normal text, AA (4.5:1): Fail" + Environment.NewLine +
            "Normal text, AAA (7:1): Fail" + Environment.NewLine +
            "Large text, AA (3:1): Pass" + Environment.NewLine +
            "Large text, AAA (4.5:1): Fail");
    }

    [Fact]
    public void WaitForBothColorsBeforeComputing()
    {
        _backgroundInput.Text("#FFFFFF");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);

        _foregroundInput.Text("#000000");
        _outputText.Text.Should().Contain("Contrast ratio: 21.00:1");

        _foregroundInput.Text(string.Empty);
        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }

    [Theory]
    [InlineData("red", "The foreground color is not a valid hexadecimal color. Use #RGB, #RGBA, #RRGGBB or #RRGGBBAA (for example #1E90FF or #FFF).")]
    [InlineData("#12345", "The foreground color is not a valid hexadecimal color. Use #RGB, #RGBA, #RRGGBB or #RRGGBBAA (for example #1E90FF or #FFF).")]
    public void ShowErrorForInvalidForeground(string foreground, string expectedDescription)
    {
        _infoBar.IsOpened.Should().BeFalse();

        _foregroundInput.Text(foreground);
        _backgroundInput.Text("#FFFFFF");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid color");
        _infoBar.Description.Should().Be(expectedDescription);
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void ShowErrorForInvalidBackground()
    {
        _foregroundInput.Text("#000000");
        _backgroundInput.Text("nope");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid color");
        _infoBar.Description.Should().Be("The background color is not a valid hexadecimal color. Use #RGB, #RGBA, #RRGGBB or #RRGGBBAA (for example #1E90FF or #FFF).");
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _foregroundInput.Text("bad!");
        _backgroundInput.Text("#FFFFFF");
        _infoBar.IsOpened.Should().BeTrue();

        _foregroundInput.Text("#FFFFFF");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("Contrast ratio: 1.00:1");
        _outputText.Text.Should().Contain("Normal text, AA (4.5:1): Fail");

        _backgroundInput.Text("bad again");

        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().Be(string.Empty);
    }
}
