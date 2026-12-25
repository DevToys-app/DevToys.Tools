using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class ColorContrastHelperTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("   ", "#FFFFFF")]
    [InlineData("#FFFFFF", "   ")]
    [InlineData(null, "#FFFFFF")]
    public void ReportEmptyInput(string foreground, string background)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(foreground, background, out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("zzz")]
    [InlineData("red")]
    [InlineData("rgb(0, 0, 0)")]
    [InlineData("#12")]
    [InlineData("#12345")]
    [InlineData("#1234567")]
    [InlineData("#123456789")]
    [InlineData("##FFFFFF")]
    [InlineData("#GGGGGG")]
    [InlineData("#12 34 56")]
    [InlineData("#ab cd ef")]
    [InlineData("0xFFFFFF")]
    public void ReportInvalidForeground(string foreground)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(foreground, "#FFFFFF", out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.InvalidForeground);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("nope")]
    [InlineData("#12")]
    [InlineData("#GGGGGG")]
    [InlineData("white")]
    public void ReportInvalidBackground(string background)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute("#000000", background, out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.InvalidBackground);
        result.Should().BeNull();
    }

    [Fact]
    public void ReportForegroundErrorFirstWhenBothColorsAreInvalid()
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute("bad!", "also bad", out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.InvalidForeground);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("#000000", "#FFFFFF", 21.0d, "21.00:1", true, true, true, true)]
    [InlineData("#FFFFFF", "#FFFFFF", 1.0d, "1.00:1", false, false, false, false)]
    [InlineData("#767676", "#FFFFFF", 4.5422d, "4.54:1", true, false, true, true)]
    [InlineData("#777777", "#FFFFFF", 4.4781d, "4.48:1", false, false, true, false)]
    [InlineData("#595959", "#FFFFFF", 7.0047d, "7.00:1", true, true, true, true)]
    [InlineData("#1E90FF", "#FFFFFF", 3.2365d, "3.24:1", false, false, true, false)]
    [InlineData("#0000FF", "#FFFFFF", 8.5925d, "8.59:1", true, true, true, true)]
    [InlineData("#1E90FF", "#000000", 6.4885d, "6.49:1", true, false, true, true)]
    [InlineData("#FF0000", "#FFFFFF", 3.9985d, "4.00:1", false, false, true, false)]
    public void ComputeContrast(
        string foreground,
        string background,
        double expectedRatio,
        string expectedFormattedRatio,
        bool expectedNormalTextAA,
        bool expectedNormalTextAAA,
        bool expectedLargeTextAA,
        bool expectedLargeTextAAA)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(foreground, background, out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.None);
        result.Should().NotBeNull();
        result!.ContrastRatio.Should().BeApproximately(expectedRatio, 0.0001d);
        ColorContrastHelper.FormatContrastRatio(result.ContrastRatio).Should().Be(expectedFormattedRatio);
        result.Foreground.Should().Be(foreground);
        result.Background.Should().Be(background);
        result.NormalTextAA.Should().Be(expectedNormalTextAA);
        result.NormalTextAAA.Should().Be(expectedNormalTextAAA);
        result.LargeTextAA.Should().Be(expectedLargeTextAA);
        result.LargeTextAAA.Should().Be(expectedLargeTextAAA);
    }

    [Theory]
    [InlineData("#FFF", "#000")]
    [InlineData("FFF", "000")]
    [InlineData("abc", "000")]
    [InlineData("#fff", "#000000")]
    [InlineData("#AbCdEf", "#123456")]
    [InlineData("  #ffffff  ", "#000000")]
    [InlineData("#FA0F", "#000000")]
    [InlineData("#123456FF", "#000000FF")]
    public void AcceptEquivalentHexFormats(string foreground, string background)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(foreground, background, out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.None);
        result.Should().NotBeNull();
        result!.Foreground.Should().Be(result.Foreground.ToUpperInvariant());
        result.Background.Should().Be(result.Background.ToUpperInvariant());
        result.Foreground.Should().StartWith("#").And.HaveLength(7);
        result.Background.Should().StartWith("#").And.HaveLength(7);
    }

    [Fact]
    public void NormalizeEquivalentHexFormatsToSameResult()
    {
        ColorContrastHelper.TryCompute("#FFF", "#000", out ColorContrastResult shorthand);
        ColorContrastHelper.TryCompute("ffffff", "000000", out ColorContrastResult canonical);

        shorthand.Should().Be(canonical);
        shorthand!.Foreground.Should().Be("#FFFFFF");
        shorthand.Background.Should().Be("#000000");
    }

    [Fact]
    public void AcceptFourDigitHexWithOpaqueAlpha()
    {
        ColorContrastHelper.TryCompute("#FA0F", "#000F", out ColorContrastResult result);

        result.Should().NotBeNull();
        result!.Foreground.Should().Be("#FFAA00");
        result.Background.Should().Be("#000000");
    }

    [Theory]
    [InlineData("#00000080", "#FFFFFF", "#7F7F7F", "#FFFFFF", "4.00:1", false, false, true, false)]
    [InlineData("#00000000", "#FFFFFF", "#FFFFFF", "#FFFFFF", "1.00:1", false, false, false, false)]
    [InlineData("#000000", "#00000080", "#000000", "#7F7F7F", "5.24:1", true, false, true, true)]
    [InlineData("#0008", "#FFFFFF", "#777777", "#FFFFFF", "4.48:1", false, false, true, false)]
    [InlineData("#FFFFFF80", "#000000", "#808080", "#000000", "5.32:1", true, false, true, true)]
    [InlineData("#00000080", "#00000080", "#3F3F3F", "#7F7F7F", "2.63:1", false, false, false, false)]
    [InlineData("#FF000080", "#FFFFFF", "#FF7F7F", "#FFFFFF", "2.44:1", false, false, false, false)]
    public void CompositeTranslucentColors(
        string foreground,
        string background,
        string expectedForeground,
        string expectedBackground,
        string expectedFormattedRatio,
        bool expectedNormalTextAA,
        bool expectedNormalTextAAA,
        bool expectedLargeTextAA,
        bool expectedLargeTextAAA)
    {
        ColorContrastHelper.ColorContrastError error
            = ColorContrastHelper.TryCompute(foreground, background, out ColorContrastResult result);

        error.Should().Be(ColorContrastHelper.ColorContrastError.None);
        result.Should().NotBeNull();
        result!.Foreground.Should().Be(expectedForeground);
        result.Background.Should().Be(expectedBackground);
        ColorContrastHelper.FormatContrastRatio(result.ContrastRatio).Should().Be(expectedFormattedRatio);
        result.NormalTextAA.Should().Be(expectedNormalTextAA);
        result.NormalTextAAA.Should().Be(expectedNormalTextAAA);
        result.LargeTextAA.Should().Be(expectedLargeTextAA);
        result.LargeTextAAA.Should().Be(expectedLargeTextAAA);
    }

    [Fact]
    public void ContrastRatioIsSymmetric()
    {
        ColorContrastHelper.TryCompute("#1E90FF", "#000000", out ColorContrastResult direct);
        ColorContrastHelper.TryCompute("#000000", "#1E90FF", out ColorContrastResult swapped);

        direct.Should().NotBeNull();
        swapped.Should().NotBeNull();
        swapped!.ContrastRatio.Should().Be(direct!.ContrastRatio);
        swapped.NormalTextAA.Should().Be(direct.NormalTextAA);
        swapped.NormalTextAAA.Should().Be(direct.NormalTextAAA);
        swapped.LargeTextAA.Should().Be(direct.LargeTextAA);
        swapped.LargeTextAAA.Should().Be(direct.LargeTextAAA);
        swapped.Foreground.Should().Be("#000000");
        swapped.Background.Should().Be("#1E90FF");
    }

    [Theory]
    [InlineData(21.0d, "21.00:1")]
    [InlineData(1.0d, "1.00:1")]
    [InlineData(4.542224959605253d, "4.54:1")]
    [InlineData(4.478089453577214d, "4.48:1")]
    [InlineData(7.004729208035935d, "7.00:1")]
    [InlineData(3.2364916476061145d, "3.24:1")]
    [InlineData(12.345d, "12.35:1")]
    public void FormatContrastRatio(double contrastRatio, string expected)
    {
        ColorContrastHelper.FormatContrastRatio(contrastRatio).Should().Be(expected);
    }
}
