using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class DmsHelperTests
{
    [Fact]
    public void ConvertDecimalDegreesToDms()
    {
        AssertConversion("40.446389", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertNegativeDecimalDegreesToDms()
    {
        AssertConversion("-73.985664", "-73.985664", "-73°59′08.39″");
    }

    [Fact]
    public void ConvertZero()
    {
        AssertConversion("0", "0", "0°00′00″");
    }

    [Fact]
    public void ConvertDmsToDecimalDegrees()
    {
        AssertConversion("40°26′47″", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertDmsWithAsciiSymbols()
    {
        AssertConversion("40°26'47\"", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertDmsWithDoubleApostropheSeconds()
    {
        AssertConversion("40°26'47''", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertSpaceSeparatedDms()
    {
        AssertConversion("40 26 47", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertColonSeparatedDms()
    {
        AssertConversion("40:26:47", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertDegreesAndDecimalMinutes()
    {
        AssertConversion("40°26.783′", "40.446383", "40°26′46.98″");
    }

    [Fact]
    public void ConvertDegreesMinutes()
    {
        AssertConversion("40°26′", "40.433333", "40°26′00″");
    }

    [Fact]
    public void ConvertDegreesWithSymbolOnly()
    {
        AssertConversion("40°", "40", "40°00′00″");
    }

    [Theory]
    [InlineData("40°26′47″N", "40.446389", "40°26′47″N")]
    [InlineData("N 40°26′47″", "40.446389", "40°26′47″N")]
    [InlineData("N40.446389", "40.446389", "40°26′47″N")]
    [InlineData("40.446389 N", "40.446389", "40°26′47″N")]
    [InlineData("40.446389s", "-40.446389", "40°26′47″S")]
    [InlineData("73°59′08.39″W", "-73.985664", "73°59′08.39″W")]
    [InlineData("111.5W", "-111.5", "111°30′00″W")]
    [InlineData("E111.5", "111.5", "111°30′00″E")]
    [InlineData("33.8688S", "-33.8688", "33°52′07.68″S")]
    internal void ConvertHemispheres(string input, string expectedDecimal, string expectedDms)
    {
        AssertConversion(input, expectedDecimal, expectedDms);
    }

    [Fact]
    public void ConvertNegativeDms()
    {
        AssertConversion("-40°26′47″", "-40.446389", "-40°26′47″");
    }

    [Fact]
    public void ConvertUnicodeMinusSign()
    {
        AssertConversion("−40.446389", "-40.446389", "-40°26′47″");
    }

    [Fact]
    public void ConvertLeadingPlusSign()
    {
        AssertConversion("+40.446389", "40.446389", "40°26′47″");
    }

    [Fact]
    public void ConvertIgnoringSurroundingWhiteSpace()
    {
        AssertConversion("  40° 26′ 47″  ", "40.446389", "40°26′47″");
    }

    [Fact]
    public void RoundSecondsUpAndCarryIntoMinutes()
    {
        AssertConversion("40°59′59.999″", "41", "41°00′00″");
    }

    [Fact]
    public void RoundSecondsUpAndCarryIntoDegrees()
    {
        AssertConversion("29.9999999", "30", "30°00′00″");
    }

    [Theory]
    [InlineData("180", "180", "180°00′00″")]
    [InlineData("-180", "-180", "-180°00′00″")]
    [InlineData("90N", "90", "90°00′00″N")]
    [InlineData("0°0′0″", "0", "0°00′00″")]
    internal void ConvertBoundaryValues(string input, string expectedDecimal, string expectedDms)
    {
        AssertConversion(input, expectedDecimal, expectedDms);
    }

    [Theory]
    [InlineData("12.345678")]
    [InlineData("-45.5")]
    [InlineData("0.5")]
    [InlineData("45.123456")]
    internal void RoundTripDecimalDegrees(string input)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult firstResult);
        error.Should().Be(DmsHelper.DmsConversionError.None);
        firstResult.Should().NotBeNull();

        string dms = DmsHelper.FormatDms(firstResult);

        error = DmsHelper.TryConvert(dms, out DmsConversionResult secondResult);
        error.Should().Be(DmsHelper.DmsConversionError.None);
        secondResult.Should().NotBeNull();

        DmsHelper.FormatDecimalDegrees(secondResult).Should().Be(DmsHelper.FormatDecimalDegrees(firstResult));
        DmsHelper.FormatDms(secondResult).Should().Be(dms);
    }

    [Fact]
    public void ReportEmptyInputForNull()
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(null, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    internal void ReportEmptyInput(string input)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("40.5°26′")]
    [InlineData("40°26.5′47″")]
    [InlineData("40°26′47″12")]
    [InlineData("40.5.5")]
    [InlineData("40-26")]
    [InlineData("40.5 X")]
    [InlineData("40° X")]
    [InlineData("40°26′47\"X")]
    [InlineData("N")]
    [InlineData("40..5")]
    [InlineData("40°26′47.5.5″")]
    internal void ReportInvalidFormat(string input)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.InvalidFormat);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("-40.5N")]
    [InlineData("-40°26′S")]
    [InlineData("N40S")]
    [InlineData("40.5NW")]
    [InlineData("40.5 N E")]
    internal void ReportInvalidHemisphere(string input)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.InvalidHemisphere);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("181")]
    [InlineData("-180.5")]
    [InlineData("180.000001")]
    [InlineData("180°0′1″")]
    [InlineData("40°60′")]
    [InlineData("40°99′")]
    [InlineData("40°0′60″")]
    [InlineData("40°26′60″")]
    [InlineData("95N")]
    [InlineData("90.0001S")]
    [InlineData("90°0′1″N")]
    [InlineData("180°0′1″E")]
    [InlineData("180.0001E")]
    [InlineData("180.0001W")]
    internal void ReportOutOfRange(string input)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.OutOfRange);
        result.Should().BeNull();
    }

    private static void AssertConversion(string input, string expectedDecimal, string expectedDms)
    {
        DmsHelper.DmsConversionError error = DmsHelper.TryConvert(input, out DmsConversionResult result);

        error.Should().Be(DmsHelper.DmsConversionError.None);
        result.Should().NotBeNull();
        DmsHelper.FormatDecimalDegrees(result).Should().Be(expectedDecimal);
        DmsHelper.FormatDms(result).Should().Be(expectedDms);
    }
}