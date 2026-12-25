using System.Globalization;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class DurationHelperTests
{
    [Fact]
    public void ReportEmptyInputForNull()
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(null, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ReportEmptyInput(string input)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("1h 30m", 5400000)]
    [InlineData("1h30m", 5400000)]
    [InlineData("1 h 30 m", 5400000)]
    [InlineData("1 hour 30 minutes", 5400000)]
    [InlineData("1 hr, 15 mins", 4500000)]
    [InlineData("2 days 4 hours 30 minutes", 189000000)]
    [InlineData("2 DAYS 4 Hours 30 MINUTES", 189000000)]
    [InlineData("1d 2h 3m 4s 5ms", 93784005)]
    [InlineData("1 week", 604800000)]
    [InlineData("1 wk", 604800000)]
    [InlineData("1 month", 2592000000)]
    [InlineData("1 mo", 2592000000)]
    [InlineData("1 year", 31536000000)]
    [InlineData("1 yr", 31536000000)]
    [InlineData("500ms", 500)]
    [InlineData("10 msec 5 msecs", 15)]
    [InlineData("1.5h", 5400000)]
    [InlineData("90s", 90000)]
    [InlineData("90 sec", 90000)]
    [InlineData("1m", 60000)]
    [InlineData("2 wks 3 days", 1468800000)]
    [InlineData("2 wks, 3 days", 1468800000)]
    [InlineData("1 yr 2 mo", 36720000000)]
    [InlineData("1h 90m", 9000000)]
    [InlineData("+1h", 3600000)]
    [InlineData("-1h 30m", -5400000)]
    [InlineData("0s", 0)]
    [InlineData("0.5 ms", 0.5)]
    [InlineData(".5h", 1800000)]
    [InlineData("10000 years", 315360000000000)]
    public void ConvertUnitCombinations(string input, double expectedMilliseconds)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.None);
        result.Should().NotBeNull();
        result.TotalMilliseconds.Should().Be((decimal)expectedMilliseconds);
    }

    [Theory]
    [InlineData("PT1H30M", 5400000)]
    [InlineData("pt1h30m", 5400000)]
    [InlineData("P1Y2M3DT4H5M6S", 36993906000)]
    [InlineData("P2W", 1209600000)]
    [InlineData("P1W2D", 777600000)]
    [InlineData("PT0S", 0)]
    [InlineData("P0D", 0)]
    [InlineData("-PT1H", -3600000)]
    [InlineData("+PT1H", 3600000)]
    [InlineData("P1.5D", 129600000)]
    [InlineData("PT1,5S", 1500)]
    [InlineData("PT0.5S", 500)]
    [InlineData("P10Y", 315360000000)]
    [InlineData("PT36H", 129600000)]
    [InlineData("P3D", 259200000)]
    public void ConvertIso8601Durations(string input, double expectedMilliseconds)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.None);
        result.Should().NotBeNull();
        result.TotalMilliseconds.Should().Be((decimal)expectedMilliseconds);
    }

    [Fact]
    public void ComputeAllUnitsForOneHourAndAHalf()
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert("1h 30m", out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.None);
        result.TotalMilliseconds.Should().Be(5400000m);
        result.Milliseconds.Should().Be(5400000m);
        result.Seconds.Should().Be(5400m);
        result.Minutes.Should().Be(90m);
        result.Hours.Should().Be(1.5m);
        result.Days.Should().Be(0.0625m);
        result.Weeks.Should().Be(5400000m / 604800000m);
        result.Months.Should().Be(5400000m / 2592000000m);
        result.Years.Should().Be(5400000m / 31536000000m);
        result.Iso8601.Should().Be("PT1H30M");
    }

    [Fact]
    public void ComputeAllUnitsForTwoWeeks()
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert("P2W", out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.None);
        result.Days.Should().Be(14m);
        result.Weeks.Should().Be(2m);
        result.Hours.Should().Be(336m);
        result.Minutes.Should().Be(20160m);
        result.Seconds.Should().Be(1209600m);
        result.Iso8601.Should().Be("P14D");
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("1.5", "1.5")]
    [InlineData("0.0625", "0.0625")]
    [InlineData("5400000", "5400000")]
    [InlineData("-90", "-90")]
    [InlineData("0.0089285714285714285714285714", "0.008928571429")]
    [InlineData("0.0020833333333333333333333333", "0.002083333333")]
    [InlineData("0.0001712328767123287671232877", "0.0001712328767")]
    [InlineData("0.000001", "0.000001")]
    [InlineData("10.0000000001", "10")]
    [InlineData("12345678901", "12345678901")]
    public void FormatValues(string value, string expected)
    {
        DurationHelper.FormatValue(decimal.Parse(value, CultureInfo.InvariantCulture)).Should().Be(expected);
    }

    [Theory]
    [InlineData("0", "PT0S")]
    [InlineData("500", "PT0.5S")]
    [InlineData("1500", "PT1.5S")]
    [InlineData("1000", "PT1S")]
    [InlineData("60000", "PT1M")]
    [InlineData("3600000", "PT1H")]
    [InlineData("5400000", "PT1H30M")]
    [InlineData("86400000", "P1D")]
    [InlineData("129600000", "P1DT12H")]
    [InlineData("1209600000", "P14D")]
    [InlineData("2592000000", "P1M")]
    [InlineData("31536000000", "P1Y")]
    [InlineData("36993906000", "P1Y2M3DT4H5M6S")]
    [InlineData("90061001", "P1DT1H1M1.001S")]
    [InlineData("-3600000", "-PT1H")]
    [InlineData("-5400000", "-PT1H30M")]
    [InlineData("100", "PT0.1S")]
    [InlineData("1", "PT0.001S")]
    public void FormatIso8601Values(string milliseconds, string expected)
    {
        DurationHelper.FormatIso8601(decimal.Parse(milliseconds, CultureInfo.InvariantCulture)).Should().Be(expected);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("-")]
    [InlineData("+")]
    [InlineData("1.2.3h")]
    [InlineData("5.h")]
    [InlineData("h")]
    [InlineData("1 2h")]
    [InlineData("P")]
    [InlineData("-P")]
    [InlineData("PT")]
    [InlineData("P1H")]
    [InlineData("PT1D")]
    [InlineData("P1DT")]
    [InlineData("P1D2Y")]
    [InlineData("P1D1D")]
    [InlineData("PT1S2M")]
    [InlineData("P1S")]
    [InlineData("PT1Y")]
    [InlineData("P1.2.3D")]
    [InlineData("P1.D")]
    [InlineData("P1..2D")]
    [InlineData("P D")]
    [InlineData("P1D 2H")]
    [InlineData("PT1H30")]
    public void ReportInvalidFormat(string input)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.InvalidFormat);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("1")]
    [InlineData("5x")]
    [InlineData("1h 2")]
    [InlineData("1h 2z")]
    [InlineData("1e3s")]

    public void ReportInvalidUnit(string input)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.InvalidUnit);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("10001 years")]
    [InlineData("-10001 years")]
    [InlineData("10001y")]
    [InlineData("P10001Y")]
    [InlineData("99999999999999999999999999999999999999 years")]
    [InlineData("P99999999999999999999999999999999999999Y")]
    [InlineData("99999999999999999999999999999999999999ms")]
    public void ReportOutOfRange(string input)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult result);

        error.Should().Be(DurationHelper.DurationConversionError.OutOfRange);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("1h 30m")]
    [InlineData("PT1H30M")]
    [InlineData("P1Y2M3DT4H5M6S")]
    [InlineData("500ms")]
    [InlineData("-2 days 4 hours")]
    [InlineData("P2W")]
    public void RoundTripIso8601(string input)
    {
        DurationHelper.DurationConversionError error = DurationHelper.TryConvert(input, out DurationConversionResult firstResult);
        error.Should().Be(DurationHelper.DurationConversionError.None);

        error = DurationHelper.TryConvert(firstResult.Iso8601, out DurationConversionResult secondResult);
        error.Should().Be(DurationHelper.DurationConversionError.None);

        secondResult.TotalMilliseconds.Should().Be(firstResult.TotalMilliseconds);
        secondResult.Iso8601.Should().Be(firstResult.Iso8601);
    }
}
