using DevToys.Tools.Helpers;
using Newtonsoft.Json.Linq;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class ColorPaletteHelperTests
{
    // ---- Full palette JSON ----
    [Fact]
    public void GenerateTintsAndShadesPalette()
    {
        AssertJson(
            "#3498DB",
            ColorPaletteScheme.TintsAndShades,
            "{\n"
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
            + "}");
    }

    [Fact]
    public void GenerateComplementaryPalette()
    {
        AssertJson(
            "#3399DB",
            ColorPaletteScheme.Complementary,
            "{\n"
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
            + "}");
    }

    [Fact]
    public void GenerateAnalogousPalette()
    {
        AssertJson(
            "#E74C3C",
            ColorPaletteScheme.Analogous,
            "{\n"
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
            + "}");
    }

    [Fact]
    public void GenerateTriadicPalette()
    {
        AssertJson(
            "#3498DB",
            ColorPaletteScheme.Triadic,
            "{\n"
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
            + "}");
    }

    [Fact]
    public void GenerateTetradicPalette()
    {
        AssertJson(
            "#3498DB",
            ColorPaletteScheme.Tetradic,
            "{\n"
            + "  \"baseColor\": \"#3498DB\",\n"
            + "  \"scheme\": \"Tetradic\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#3498DB\",\n"
            + "      \"rgb\": \"rgb(52, 152, 219)\",\n"
            + "      \"rgba\": \"rgba(52, 152, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tetradic +90°\",\n"
            + "      \"hex\": \"#CB34DB\",\n"
            + "      \"rgb\": \"rgb(203, 52, 219)\",\n"
            + "      \"rgba\": \"rgba(203, 52, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(294, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tetradic +180°\",\n"
            + "      \"hex\": \"#DB7734\",\n"
            + "      \"rgb\": \"rgb(219, 119, 52)\",\n"
            + "      \"rgba\": \"rgba(219, 119, 52, 1)\",\n"
            + "      \"hsl\": \"hsl(24, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Tetradic +270°\",\n"
            + "      \"hex\": \"#45DB34\",\n"
            + "      \"rgb\": \"rgb(69, 219, 52)\",\n"
            + "      \"rgba\": \"rgba(69, 219, 52, 1)\",\n"
            + "      \"hsl\": \"hsl(114, 70%, 53%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void GenerateSplitComplementaryPalette()
    {
        AssertJson(
            "#3498DB",
            ColorPaletteScheme.SplitComplementary,
            "{\n"
            + "  \"baseColor\": \"#3498DB\",\n"
            + "  \"scheme\": \"Split complementary\",\n"
            + "  \"colors\": [\n"
            + "    {\n"
            + "      \"label\": \"Base\",\n"
            + "      \"hex\": \"#3498DB\",\n"
            + "      \"rgb\": \"rgb(52, 152, 219)\",\n"
            + "      \"rgba\": \"rgba(52, 152, 219, 1)\",\n"
            + "      \"hsl\": \"hsl(204, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Split complementary +150°\",\n"
            + "      \"hex\": \"#DB3444\",\n"
            + "      \"rgb\": \"rgb(219, 52, 68)\",\n"
            + "      \"rgba\": \"rgba(219, 52, 68, 1)\",\n"
            + "      \"hsl\": \"hsl(354, 70%, 53%)\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"label\": \"Split complementary +210°\",\n"
            + "      \"hex\": \"#DBCA34\",\n"
            + "      \"rgb\": \"rgb(219, 202, 52)\",\n"
            + "      \"rgba\": \"rgba(219, 202, 52, 1)\",\n"
            + "      \"hsl\": \"hsl(54, 70%, 53%)\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    // ---- HEX input ----
    [Fact]
    public void LowerCaseHexIsNormalizedToUpperCase()
    {
        JObject result = Generate("#3498db", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
        result["colors"]![0]!["hex"]!.Value<string>().Should().Be("#3498DB");
    }

    [Fact]
    public void ShortHexIsExpanded()
    {
        JObject result = Generate("#39C", ColorPaletteScheme.TintsAndShades);

        result["baseColor"]!.Value<string>().Should().Be("#3399CC");
        result["colors"]![4]!["hex"]!.Value<string>().Should().Be("#3399CC");
        result["colors"]![4]!["hsl"]!.Value<string>().Should().Be("hsl(200, 60%, 50%)");
    }

    [Fact]
    public void ShortHexWithAlphaIsExpanded()
    {
        JObject result = Generate("#39C8", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3399CC88");
        result["colors"]![0]!["hex"]!.Value<string>().Should().Be("#3399CC88");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(51, 153, 204, 0.53)");
        result["colors"]![1]!["rgba"]!.Value<string>().Should().Be("rgba(204, 102, 51, 0.53)");
    }

    [Fact]
    public void HexWithAlphaIsPreserved()
    {
        JObject result = Generate("#3498DB80", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB80");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(52, 152, 219, 0.5)");
    }

    [Fact]
    public void TransparentHexKeepsZeroAlpha()
    {
        JObject result = Generate("#00000000", ColorPaletteScheme.TintsAndShades);

        result["baseColor"]!.Value<string>().Should().Be("#00000000");
        result["colors"]![0]!["label"]!.Value<string>().Should().Be("Tint 80%");
        result["colors"]![0]!["hex"]!.Value<string>().Should().Be("#CCCCCC00");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(204, 204, 204, 0)");
    }

    [Fact]
    public void HexWithoutHashIsAccepted()
    {
        JObject result = Generate("3498DB", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
        result["colors"]![0]!["hsl"]!.Value<string>().Should().Be("hsl(204, 70%, 53%)");
    }

    [Fact]
    public void SmallAlphaIsRoundedToTwoDecimals()
    {
        JObject result = Generate("#3498DB0A", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB0A");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(52, 152, 219, 0.04)");
    }

    // ---- rgb() / rgba() input ----
    [Fact]
    public void ParseRgbFunction()
    {
        JObject result = Generate("rgb(52, 152, 219)", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
        result["colors"]![0]!["hex"]!.Value<string>().Should().Be("#3498DB");
        result["colors"]![0]!["rgb"]!.Value<string>().Should().Be("rgb(52, 152, 219)");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(52, 152, 219, 1)");
        result["colors"]![0]!["hsl"]!.Value<string>().Should().Be("hsl(204, 70%, 53%)");
    }

    [Fact]
    public void ParseRgbFunctionWithFloatComponentsIsRounded()
    {
        JObject result = Generate("rgb(51.6, 151.5, 218.5)", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
    }

    [Theory]
    [InlineData("rgba(52, 152, 219, 0.5)", "#3498DB80", "rgba(52, 152, 219, 0.5)")]
    [InlineData("rgba(52, 152, 219, 50%)", "#3498DB80", "rgba(52, 152, 219, 0.5)")]
    [InlineData("rgba(52, 152, 219, 0)", "#3498DB00", "rgba(52, 152, 219, 0)")]
    [InlineData("rgba(52, 152, 219, 1)", "#3498DB", "rgba(52, 152, 219, 1)")]
    [InlineData("rgba(52, 152, 219, 100%)", "#3498DB", "rgba(52, 152, 219, 1)")]
    [InlineData("rgba(52, 152, 219, 0.25)", "#3498DB40", "rgba(52, 152, 219, 0.25)")]
    public void ParseRgbaFunctionAlpha(string input, string expectedHex, string expectedRgba)
    {
        JObject result = Generate(input, ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be(expectedHex);
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be(expectedRgba);
    }

    [Fact]
    public void ParseRgbFunctionWithFunctionNameRgbaAndThreeComponents()
    {
        JObject result = Generate("rgba(52, 152, 219)", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
    }

    [Fact]
    public void ParseFunctionNameCaseInsensitiveWithSpaces()
    {
        JObject result = Generate("  RGBA( 52 , 152 , 219 , 1 )  ", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3498DB");
    }

    // ---- hsl() / hsla() input ----
    [Theory]
    [InlineData("hsl(204, 70%, 53%)")]
    [InlineData("hsl(204, 70, 53)")]
    [InlineData("HSL(204, 70%, 53%)")]
    public void ParseHslFunction(string input)
    {
        JObject result = Generate(input, ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3398DB");
        result["colors"]![0]!["rgb"]!.Value<string>().Should().Be("rgb(51, 152, 219)");
    }

    [Fact]
    public void ParseHslaFunction()
    {
        JObject result = Generate("hsla(204, 70%, 53%, 0.25)", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3398DB40");
        result["colors"]![0]!["rgba"]!.Value<string>().Should().Be("rgba(51, 152, 219, 0.25)");
    }

    [Fact]
    public void ParseHslaFunctionWithPercentAlpha()
    {
        JObject result = Generate("hsla(204, 70%, 53%, 50%)", ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be("#3398DB80");
    }

    [Theory]
    [InlineData("hsl(360, 100%, 50%)", "#FF0000")]
    [InlineData("hsl(0, 100%, 50%)", "#FF0000")]
    [InlineData("hsl(120, 0%, 50%)", "#808080")]
    [InlineData("hsl(204, 70%, 0%)", "#000000")]
    [InlineData("hsl(204, 70%, 100%)", "#FFFFFF")]
    public void ParseHslSpecialCases(string input, string expectedHex)
    {
        JObject result = Generate(input, ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be(expectedHex);
    }

    // ---- Palette structure ----
    [Fact]
    public void TintsAndShadesLadderForWhite()
    {
        JObject result = Generate("#FFFFFF", ColorPaletteScheme.TintsAndShades);
        var colors = (JArray)result["colors"]!;

        colors.Count.Should().Be(9);
        colors[0]!["label"]!.Value<string>().Should().Be("Tint 80%");
        colors[4]!["label"]!.Value<string>().Should().Be("Base");
        colors[8]!["label"]!.Value<string>().Should().Be("Shade 80%");
        string[] expectedHex = { "#FFFFFF", "#FFFFFF", "#FFFFFF", "#FFFFFF", "#FFFFFF", "#CCCCCC", "#999999", "#666666", "#333333" };
        for (int i = 0; i < expectedHex.Length; i++)
        {
            colors[i]!["hex"]!.Value<string>().Should().Be(expectedHex[i]);
        }
    }

    [Fact]
    public void TintsAndShadesLadderForBlack()
    {
        JObject result = Generate("#000000", ColorPaletteScheme.TintsAndShades);
        var colors = (JArray)result["colors"]!;

        string[] expectedHex = { "#CCCCCC", "#999999", "#666666", "#333333", "#000000", "#000000", "#000000", "#000000", "#000000" };
        for (int i = 0; i < expectedHex.Length; i++)
        {
            colors[i]!["hex"]!.Value<string>().Should().Be(expectedHex[i]);
        }
    }

    [Fact]
    public void TintsAndShadesPreserveAlpha()
    {
        JObject result = Generate("rgba(52, 152, 219, 0.5)", ColorPaletteScheme.TintsAndShades);
        var colors = (JArray)result["colors"]!;

        colors.Count.Should().Be(9);
        foreach (JToken color in colors)
        {
            color["hex"]!.Value<string>().Should().EndWith("80");
            color["rgba"]!.Value<string>().Should().EndWith(", 0.5)");
        }

        colors[0]!["hex"]!.Value<string>().Should().Be("#D6EAF880");
    }

    [Fact]
    public void RotatingHuePreservesAlpha()
    {
        JObject result = Generate("rgba(52, 152, 219, 0.5)", ColorPaletteScheme.Triadic);

        result["colors"]![1]!["hex"]!.Value<string>().Should().Be("#DB349880");
        result["colors"]![1]!["rgba"]!.Value<string>().Should().Be("rgba(219, 52, 152, 0.5)");
        result["colors"]![1]!["hsl"]!.Value<string>().Should().Be("hsl(324, 70%, 53%)");
    }

    [Theory]
    [InlineData("rgb(0, 0, 0)", "#000000")]
    [InlineData("rgb(255, 255, 255)", "#FFFFFF")]
    [InlineData("rgba(0, 0, 0, 0)", "#00000000")]
    [InlineData("hsl(0, 100%, 50%)", "#FF0000")]
    public void AcceptedBoundaryValues(string input, string expectedHex)
    {
        JObject result = Generate(input, ColorPaletteScheme.Complementary);

        result["baseColor"]!.Value<string>().Should().Be(expectedHex);
    }

    [Theory]
    [InlineData("TintsAndShades", "Tints and shades")]
    [InlineData("Complementary", "Complementary")]
    [InlineData("Analogous", "Analogous")]
    [InlineData("Triadic", "Triadic")]
    [InlineData("Tetradic", "Tetradic")]
    [InlineData("SplitComplementary", "Split complementary")]
    public void SchemeNames(string schemeName, string expectedName)
    {
        ColorPaletteHelper.GetSchemeName(Enum.Parse<ColorPaletteScheme>(schemeName)).Should().Be(expectedName);
    }

    [Theory]
    [InlineData("TintsAndShades", 9)]
    [InlineData("Complementary", 2)]
    [InlineData("Analogous", 3)]
    [InlineData("Triadic", 3)]
    [InlineData("Tetradic", 4)]
    [InlineData("SplitComplementary", 3)]
    public void SchemeColorCounts(string schemeName, int expectedCount)
    {
        ColorPaletteScheme scheme = Enum.Parse<ColorPaletteScheme>(schemeName);
        JObject result = Generate("#3498DB", scheme);
        var colors = (JArray)result["colors"]!;

        result["scheme"]!.Value<string>().Should().Be(ColorPaletteHelper.GetSchemeName(scheme));
        colors.Count.Should().Be(expectedCount);
        foreach (JToken color in colors)
        {
            color["label"]!.Value<string>().Should().NotBeNullOrWhiteSpace();
            color["hex"]!.Value<string>().Should().MatchRegex("^#[0-9A-F]{6}$");
            color["rgb"]!.Value<string>().Should().MatchRegex(@"^rgb\(\d{1,3}, \d{1,3}, \d{1,3}\)$");
            color["rgba"]!.Value<string>().Should().MatchRegex(@"^rgba\(\d{1,3}, \d{1,3}, \d{1,3}, [0-9.]+\)$");
            color["hsl"]!.Value<string>().Should().MatchRegex(@"^hsl\(\d{1,3}, \d{1,3}%, \d{1,3}%\)$");
        }
    }

    [Fact]
    public void EveryGeneratedColorCanBeUsedAsInput()
    {
        JObject result = Generate("#E74C3C", ColorPaletteScheme.Tetradic);
        var colors = (JArray)result["colors"]!;

        foreach (JToken color in colors)
        {
            JObject parsed = Generate(color["hex"]!.Value<string>(), ColorPaletteScheme.Tetradic);
            parsed["baseColor"]!.Value<string>().Should().Be(color["hex"]!.Value<string>());
            parsed["colors"]![0]!["rgb"]!.Value<string>().Should().Be(color["rgb"]!.Value<string>());
        }
    }

    // ---- Errors ----
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyInputReturnsEmptyError(string input)
    {
        AssertError(input, ColorPaletteError.Empty, null);
    }

    [Fact]
    public void NullInputReturnsEmptyError()
    {
        AssertError(null, ColorPaletteError.Empty, null);
    }

    [Theory]
    [InlineData("not-a-color")]
    [InlineData("#12")]
    [InlineData("#GGG")]
    [InlineData("#3498DB1")]
    [InlineData("#3498DBZZ")]
    [InlineData("12345")]
    [InlineData("rgb(52, 152)")]
    [InlineData("rgb(52, 152, 219, 0.5, 1)")]
    [InlineData("rgb(52 152 219)")]
    [InlineData("rgb()")]
    [InlineData("cmyk(0, 0, 0, 100)")]
    [InlineData("rgb(52, 152, 219")]
    [InlineData("hsl(204, 70%, 53%")]
    [InlineData("rgb(52, 152, 219))")]
    public void InvalidFormatReturnsInvalidFormatError(string input)
    {
        AssertError(input, ColorPaletteError.InvalidFormat, input);
    }

    [Theory]
    [InlineData("rgb(a, 152, 219)", "a")]
    [InlineData("rgb(52, 1x2, 219)", "1x2")]
    [InlineData("rgb(52, 152, 219, abc)", "abc")]
    [InlineData("rgb(52, , 219)", "")]
    [InlineData("rgb(52, 152, 219, %)", "%")]
    [InlineData("hsl(abc, 70%, 53%)", "abc")]
    [InlineData("hsl(204, x%, 53%)", "x%")]
    [InlineData("hsl(204, 70%, 53%x)", "53%x")]
    public void InvalidComponentReturnsInvalidComponentError(string input, string expectedDetail)
    {
        AssertError(input, ColorPaletteError.InvalidComponent, expectedDetail);
    }

    [Theory]
    [InlineData("rgb(256, 0, 0)", "256")]
    [InlineData("rgb(255.4, 0, 0)", "255.4")]
    [InlineData("rgb(-1, 0, 0)", "-1")]
    [InlineData("rgba(0, 0, 0, 1.5)", "1.5")]
    [InlineData("rgba(0, 0, 0, -0.1)", "-0.1")]
    [InlineData("rgba(0, 0, 0, 101%)", "101%")]
    [InlineData("hsl(361, 70%, 53%)", "361")]
    [InlineData("hsl(-1, 70%, 53%)", "-1")]
    [InlineData("hsl(204, 101%, 53%)", "101%")]
    [InlineData("hsl(204, -1%, 53%)", "-1%")]
    [InlineData("hsl(204, 70%, 101%)", "101%")]
    [InlineData("hsl(204, 70%, -0.5%)", "-0.5%")]
    public void OutOfRangeReturnsOutOfRangeError(string input, string expectedDetail)
    {
        AssertError(input, ColorPaletteError.OutOfRange, expectedDetail);
    }

    [Fact]
    public void ErrorDetailIsTrimmedInput()
    {
        AssertError("  nope  ", ColorPaletteError.InvalidFormat, "nope");
    }

    // ---- Color conversions and formatting ----
    [Theory]
    [InlineData(0, 255, 0, 0)]
    [InlineData(60, 255, 255, 0)]
    [InlineData(120, 0, 255, 0)]
    [InlineData(180, 0, 255, 255)]
    [InlineData(240, 0, 0, 255)]
    [InlineData(300, 255, 0, 255)]
    [InlineData(360, 255, 0, 0)]
    [InlineData(420, 255, 255, 0)]
    [InlineData(-60, 255, 0, 255)]
    public void HslToRgbConvertsHues(double hue, byte expectedR, byte expectedG, byte expectedB)
    {
        (byte r, byte g, byte b) = ColorPaletteHelper.HslToRgb(hue, 100.0, 50.0);

        r.Should().Be(expectedR);
        g.Should().Be(expectedG);
        b.Should().Be(expectedB);
    }

    [Theory]
    [InlineData(255, 0, 0, 0.0, 100.0, 50.0)]
    [InlineData(255, 255, 0, 60.0, 100.0, 50.0)]
    [InlineData(0, 255, 0, 120.0, 100.0, 50.0)]
    [InlineData(0, 255, 255, 180.0, 100.0, 50.0)]
    [InlineData(0, 0, 255, 240.0, 100.0, 50.0)]
    [InlineData(255, 0, 255, 300.0, 100.0, 50.0)]
    [InlineData(0, 0, 0, 0.0, 0.0, 0.0)]
    [InlineData(255, 255, 255, 0.0, 0.0, 100.0)]
    public void RgbToHslConvertsPrimaries(byte r, byte g, byte b, double expectedH, double expectedS, double expectedL)
    {
        (double hue, double saturation, double lightness) = ColorPaletteHelper.RgbToHsl(new ColorPaletteColor(r, g, b, 1.0));

        hue.Should().BeApproximately(expectedH, 0.0001);
        saturation.Should().BeApproximately(expectedS, 0.0001);
        lightness.Should().BeApproximately(expectedL, 0.0001);
    }

    [Fact]
    public void RgbToHslOfGrayHasNoSaturation()
    {
        (double hue, double saturation, double lightness) = ColorPaletteHelper.RgbToHsl(new ColorPaletteColor(128, 128, 128, 1.0));

        hue.Should().Be(0.0);
        saturation.Should().Be(0.0);
        lightness.Should().BeApproximately(50.196078, 0.0001);
    }

    [Theory]
    [InlineData(52, 152, 219, 1.0, "#3498DB", "rgba(52, 152, 219, 1)", "hsl(204, 70%, 53%)")]
    [InlineData(52, 152, 219, 0.5, "#3498DB80", "rgba(52, 152, 219, 0.5)", "hsl(204, 70%, 53%)")]
    [InlineData(52, 152, 219, 0.25, "#3498DB40", "rgba(52, 152, 219, 0.25)", "hsl(204, 70%, 53%)")]
    [InlineData(0, 0, 0, 0.0, "#00000000", "rgba(0, 0, 0, 0)", "hsl(0, 0%, 0%)")]
    [InlineData(255, 255, 255, 1.0, "#FFFFFF", "rgba(255, 255, 255, 1)", "hsl(0, 0%, 100%)")]
    public void FormattingHelpers(byte r, byte g, byte b, double a, string expectedHex, string expectedRgba, string expectedHsl)
    {
        var color = new ColorPaletteColor(r, g, b, a);

        ColorPaletteHelper.ToHex(color).Should().Be(expectedHex);
        ColorPaletteHelper.ToRgbString(color).Should().Be(string.Format("rgb({0}, {1}, {2})", r, g, b));
        ColorPaletteHelper.ToRgbaString(color).Should().Be(expectedRgba);
        ColorPaletteHelper.ToHslString(color).Should().Be(expectedHsl);
    }

    // ---- Helpers ----
    private static void AssertJson(string input, ColorPaletteScheme scheme, string expectedJson)
    {
        ColorPaletteError error
            = ColorPaletteHelper.TryGeneratePalette(input, scheme, out string json, out string errorDetail);

        error.Should().Be(ColorPaletteError.None);
        errorDetail.Should().BeNull();
        json.Should().NotBeNull();
        json.Should().Be(expectedJson.Replace("\n", Environment.NewLine));
    }

    private static void AssertError(string input, ColorPaletteError expectedError, string expectedDetail)
    {
        ColorPaletteError error
            = ColorPaletteHelper.TryGeneratePalette(input, ColorPaletteScheme.TintsAndShades, out string json, out string errorDetail);

        error.Should().Be(expectedError);
        errorDetail.Should().Be(expectedDetail);
        json.Should().BeNull();
    }

    private static JObject Generate(string input, ColorPaletteScheme scheme)
    {
        ColorPaletteError error
            = ColorPaletteHelper.TryGeneratePalette(input, scheme, out string json, out string errorDetail);

        error.Should().Be(ColorPaletteError.None);
        errorDetail.Should().BeNull();
        json.Should().NotBeNull();
        return JObject.Parse(json);
    }
}
