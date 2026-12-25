using DevToys.Tools.Helpers;
using DevToys.Tools.Tools.Graphic.ColorPalette;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

public sealed class ColorPaletteGuiToolTests : TestBase
{
    private readonly ColorPaletteGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;
    private readonly IUISelectDropDownList _schemeDropDownList;

    public ColorPaletteGuiToolTests()
    {
        _tool = new ColorPaletteGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("color-palette-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("color-palette-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("color-palette-info-bar");
        var schemeSetting = (IUISetting)_toolView.GetChildElementById("color-palette-scheme-setting");
        _schemeDropDownList = (IUISelectDropDownList)schemeSetting.InteractiveElement;
    }

    [Fact]
    public void GenerateDefaultTintsAndShadesPalette()
    {
        _inputText.Text("#3498DB");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("{\n"
            + "  \"baseColor\": \"#3498DB\",\n"
            + "  \"scheme\": \"Tints and shades\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Tint 80%\",\n"
            + "      \"hex\": \"#D6EAF8\",\n"
            + "      \"rgb\": \"rgb(214, 234, 248)\",\n"
            + "      \"rgba\": \"rgba(214, 234, 248, 1)\",\n"
            + "      \"hsl\": \"hsl(205, 71%, 91%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 60%\",\n"
            + "      \"hex\": \"#AED6F1\",\n"
            + "      \"rgb\": \"rgb(174, 214, 241)\",\n"
            + "      \"rgba\": \"rgba(174, 214, 241, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 71%, 81%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 40%\",\n"
            + "      \"hex\": \"#85C1E9\",\n"
            + "      \"rgb\": \"rgb(133, 193, 233)\",\n"
            + "      \"rgba\": \"rgba(133, 193, 233, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 69%, 72%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 20%\",\n"
            + "      \"hex\": \"#5DADE2\",\n"
            + "      \"rgb\": \"rgb(93, 173, 226)\",\n"
            + "      \"rgba\": \"rgba(93, 173, 226, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 63%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#3498DB\",\n"
            + "      \"rgb\": \"rgb(52, 152, 219)\",\n"
            + "      \"rgba\": \"rgba(52, 152, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 20%\",\n"
            + "      \"hex\": \"#2A7AAF\",\n"
            + "      \"rgb\": \"rgb(42, 122, 175)\",\n"
            + "      \"rgba\": \"rgba(42, 122, 175, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 61%, 43%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 40%\",\n"
            + "      \"hex\": \"#1F5B83\",\n"
            + "      \"rgb\": \"rgb(31, 91, 131)\",\n"
            + "      \"rgba\": \"rgba(31, 91, 131, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 62%, 32%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 60%\",\n"
            + "      \"hex\": \"#153D58\",\n"
            + "      \"rgb\": \"rgb(21, 61, 88)\",\n"
            + "      \"rgba\": \"rgba(21, 61, 88, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 61%, 21%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 80%\",\n"
            + "      \"hex\": \"#0A1E2C\",\n"
            + "      \"rgb\": \"rgb(10, 30, 44)\",\n"
            + "      \"rgba\": \"rgba(10, 30, 44, 1)\",\n"
            + "      \"hsl\": \"hsl(205, 63%, 11%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}".Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void SelectComplementaryScheme()
    {
        SelectScheme(ColorPaletteScheme.Complementary);
        _inputText.Text("#3399DB");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("{\n"
            + "  \"baseColor\": \"#3399DB\",\n"
            + "  \"scheme\": \"Complementary\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#3399DB\",\n"
            + "      \"rgb\": \"rgb(51, 153, 219)\",\n"
            + "      \"rgba\": \"rgba(51, 153, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Complementary\",\n"
            + "      \"hex\": \"#DB7533\",\n"
            + "      \"rgb\": \"rgb(219, 117, 51)\",\n"
            + "      \"rgba\": \"rgba(219, 117, 51, 1)\",\n"
            + "      \"hsl\": \"hsl(24, 70%, 53%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}".Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void ChangeSchemeRegeneratesPalette()
    {
        _inputText.Text("#3498DB");
        _outputText.Text.Should().Contain("Tints and shades");

        SelectScheme(ColorPaletteScheme.Triadic);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("{\n"
            + "  \"baseColor\": \"#3498DB\",\n"
            + "  \"scheme\": \"Triadic\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#3498DB\",\n"
            + "      \"rgb\": \"rgb(52, 152, 219)\",\n"
            + "      \"rgba\": \"rgba(52, 152, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Triadic +120°\",\n"
            + "      \"hex\": \"#DB3498\",\n"
            + "      \"rgb\": \"rgb(219, 52, 152)\",\n"
            + "      \"rgba\": \"rgba(219, 52, 152, 1)\",\n"
            + "      \"hsl\": \"hsl(324, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Triadic +240°\",\n"
            + "      \"hex\": \"#98DB34\",\n"
            + "      \"rgb\": \"rgb(152, 219, 52)\",\n"
            + "      \"rgba\": \"rgba(152, 219, 52, 1)\",\n"
            + "      \"hsl\": \"hsl(84, 70%, 53%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}".Replace("\n", Environment.NewLine));
    }

    [Theory]
    [InlineData("Complementary")]
    [InlineData("Analogous")]
    [InlineData("Triadic")]
    [InlineData("Tetradic")]
    [InlineData("SplitComplementary")]
    public void EverySchemeProducesOutput(string schemeName)
    {
        Enum.TryParse(schemeName, out ColorPaletteScheme scheme);
        SelectScheme(scheme);
        _inputText.Text("#3498DB");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("\"scheme\": \"" + ColorPaletteHelper.GetSchemeName(scheme) + "\"");
        _outputText.Text.Should().Contain("\"colors\": [");
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("#3498DB");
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
    public void ShowErrorForInvalidColor()
    {
        _inputText.Text("not-a-color");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Cannot read color");
        _infoBar.Description.Should().Be("Unsupported color format \"not-a-color\". Use HEX (#RGB, #RRGGBB, #RRGGBBAA), rgb()/rgba() or hsl()/hsla().");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorForInvalidComponent()
    {
        _inputText.Text("rgb(x, 0, 0)");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Title.Should().Be("Cannot read color");
        _infoBar.Description.Should().Be("\"x\" is not a valid number.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ShowErrorForOutOfRangeComponent()
    {
        _inputText.Text("rgb(300, 0, 0)");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Title.Should().Be("Cannot read color");
        _infoBar.Description.Should().Be("\"300\" is out of range. RGB components must be 0-255, HSL saturation and lightness 0-100%, alpha 0-1 (or 0-100%) and hue 0-360.");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputText.Text("not-a-color");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("hsl(204, 70%, 53%)");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("\"baseColor\": \"#3398DB\"");

        _inputText.Text("not-a-color");
        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ChangingSchemeKeepsErrorForInvalidInput()
    {
        _inputText.Text("not-a-color");
        _infoBar.IsOpened.Should().BeTrue();

        SelectScheme(ColorPaletteScheme.Analogous);

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Title.Should().Be("Cannot read color");
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ChangingSchemeWithEmptyInputKeepsInfoBarClosed()
    {
        SelectScheme(ColorPaletteScheme.Tetradic);

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceivedLoadsTextAndGeneratesPalette()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "#E74C3C");

        _inputText.Text.Should().Be("#E74C3C");
        _outputText.Text.Should().Be("{\n"
            + "  \"baseColor\": \"#E74C3C\",\n"
            + "  \"scheme\": \"Tints and shades\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Tint 80%\",\n"
            + "      \"hex\": \"#FADBD8\",\n"
            + "      \"rgb\": \"rgb(250, 219, 216)\",\n"
            + "      \"rgba\": \"rgba(250, 219, 216, 1)\",\n"
            + "      \"hsl\": \"hsl(5, 77%, 91%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 60%\",\n"
            + "      \"hex\": \"#F5B7B1\",\n"
            + "      \"rgb\": \"rgb(245, 183, 177)\",\n"
            + "      \"rgba\": \"rgba(245, 183, 177, 1)\",\n"
            + "      \"hsl\": \"hsl(5, 77%, 83%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 40%\",\n"
            + "      \"hex\": \"#F1948A\",\n"
            + "      \"rgb\": \"rgb(241, 148, 138)\",\n"
            + "      \"rgba\": \"rgba(241, 148, 138, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 79%, 74%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tint 20%\",\n"
            + "      \"hex\": \"#EC7063\",\n"
            + "      \"rgb\": \"rgb(236, 112, 99)\",\n"
            + "      \"rgba\": \"rgba(236, 112, 99, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 78%, 66%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#E74C3C\",\n"
            + "      \"rgb\": \"rgb(231, 76, 60)\",\n"
            + "      \"rgba\": \"rgba(231, 76, 60, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 78%, 57%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 20%\",\n"
            + "      \"hex\": \"#B93D30\",\n"
            + "      \"rgb\": \"rgb(185, 61, 48)\",\n"
            + "      \"rgba\": \"rgba(185, 61, 48, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 59%, 46%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 40%\",\n"
            + "      \"hex\": \"#8B2E24\",\n"
            + "      \"rgb\": \"rgb(139, 46, 36)\",\n"
            + "      \"rgba\": \"rgba(139, 46, 36, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 59%, 34%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 60%\",\n"
            + "      \"hex\": \"#5C1E18\",\n"
            + "      \"rgb\": \"rgb(92, 30, 24)\",\n"
            + "      \"rgba\": \"rgba(92, 30, 24, 1)\",\n"
            + "      \"hsl\": \"hsl(5, 59%, 23%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Shade 80%\",\n"
            + "      \"hex\": \"#2E0F0C\",\n"
            + "      \"rgb\": \"rgb(46, 15, 12)\",\n"
            + "      \"rgba\": \"rgba(46, 15, 12, 1)\",\n"
            + "      \"hsl\": \"hsl(5, 59%, 11%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void OnDataReceivedUsesSelectedScheme()
    {
        SelectScheme(ColorPaletteScheme.Analogous);
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Text, "#E74C3C");

        _outputText.Text.Should().Be("{\n"
            + "  \"baseColor\": \"#E74C3C\",\n"
            + "  \"scheme\": \"Analogous\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Analogous -30°\",\n"
            + "      \"hex\": \"#E73C82\",\n"
            + "      \"rgb\": \"rgb(231, 60, 130)\",\n"
            + "      \"rgba\": \"rgba(231, 60, 130, 1)\",\n"
            + "      \"hsl\": \"hsl(335, 78%, 57%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#E74C3C\",\n"
            + "      \"rgb\": \"rgb(231, 76, 60)\",\n"
            + "      \"rgba\": \"rgba(231, 76, 60, 1)\",\n"
            + "      \"hsl\": \"hsl(6, 78%, 57%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Analogous +30°\",\n"
            + "      \"hex\": \"#E7A13C\",\n"
            + "      \"rgb\": \"rgb(231, 161, 60)\",\n"
            + "      \"rgba\": \"rgba(231, 161, 60, 1)\",\n"
            + "      \"hsl\": \"hsl(35, 78%, 57%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}".Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void OnDataReceivedIgnoresOtherDataTypes()
    {
        _tool.OnDataReceived(PredefinedCommonDataTypeNames.Json, "{\"color\":\"#3498DB\"}");

        _inputText.Text.Should().BeEmpty();
        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SchemeListContainsEveryScheme()
    {
        _schemeDropDownList.Items.Length.Should().Be(6);
        foreach (ColorPaletteScheme scheme in Enum.GetValues<ColorPaletteScheme>())
        {
            Array.FindIndex(_schemeDropDownList.Items, item => item.Value.Equals(scheme)).Should().BeGreaterThanOrEqualTo(0);
        }
    }

    private void SelectScheme(ColorPaletteScheme scheme)
    {
        int index = Array.FindIndex(_schemeDropDownList.Items, item => item.Value.Equals(scheme));
        index.Should().BeGreaterThanOrEqualTo(0);
        _schemeDropDownList.Select(index);
    }
}
