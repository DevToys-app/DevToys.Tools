using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class DataSizeHelperTests
{
    [Fact]
    public void ConvertBytesFromIssueExample()
    {
        AssertConversion(
            "788529152",
            "Bytes=788529152",
            "KB=788529.152",
            "MB=788.529152",
            "GB=0.788529152",
            "TB=0.000788529152",
            "PB=0.000000788529152",
            "EB=0.000000000788529152",
            "KiB=770048",
            "MiB=752",
            "GiB=0.734375",
            "TiB=0.0007171630859",
            "PiB=0.0000007003545761",
            "EiB=0.0000000006839400157");
    }

    [Fact]
    public void ConvertMegabytes()
    {
        AssertConversion(
            "1024 MB",
            "Bytes=1024000000",
            "KB=1024000",
            "MB=1024",
            "GB=1.024",
            "TB=0.001024",
            "PB=0.000001024",
            "EB=0.000000001024",
            "KiB=1000000",
            "MiB=976.5625",
            "GiB=0.9536743164",
            "TiB=0.0009313225746",
            "PiB=0.0000009094947018",
            "EiB=0.0000000008881784197");
    }

    [Fact]
    public void ConvertGibibytes()
    {
        AssertConversion(
            "1.5 GiB",
            "Bytes=1610612736",
            "KB=1610612.736",
            "MB=1610.612736",
            "GB=1.610612736",
            "TB=0.001610612736",
            "PB=0.000001610612736",
            "EB=0.000000001610612736",
            "KiB=1572864",
            "MiB=1536",
            "GiB=1.5",
            "TiB=0.00146484375",
            "PiB=0.000001430511475",
            "EiB=0.000000001396983862");
    }

    [Fact]
    public void ConvertTebibytesWithDecimalValue()
    {
        AssertConversion(
            "0.5 TiB",
            "Bytes=549755813888",
            "KB=549755813.9",
            "MB=549755.8139",
            "GB=549.7558139",
            "TB=0.5497558139",
            "PB=0.0005497558139",
            "EB=0.0000005497558139",
            "KiB=536870912",
            "MiB=524288",
            "GiB=512",
            "TiB=0.5",
            "PiB=0.00048828125",
            "EiB=0.0000004768371582");
    }

    [Fact]
    public void ConvertKilobytes()
    {
        AssertConversion(
            "1 KB",
            "Bytes=1000",
            "KB=1",
            "MB=0.001",
            "GB=0.000001",
            "TB=0.000000001",
            "PB=0.000000000001",
            "EB=0.000000000000001",
            "KiB=0.9765625",
            "MiB=0.0009536743164",
            "GiB=0.0000009313225746",
            "TiB=0.0000000009094947018",
            "PiB=0.0000000000008881784197",
            "EiB=0.000000000000000867361738");
    }

    [Fact]
    public void ConvertSingleByte()
    {
        AssertConversion(
            "1 B",
            "Bytes=1",
            "KB=0.001",
            "MB=0.000001",
            "GB=0.000000001",
            "TB=0.000000000001",
            "PB=0.000000000000001",
            "EB=0.000000000000000001",
            "KiB=0.0009765625",
            "MiB=0.0000009536743164",
            "GiB=0.0000000009313225746",
            "TiB=0.0000000000009094947018",
            "PiB=0.0000000000000008881784197",
            "EiB=0.000000000000000000867361738");
    }

    [Fact]
    public void ConvertExbibytesKeepsLargeByteCountExact()
    {
        AssertConversion(
            "2 EiB",
            "Bytes=2305843009213693952",
            "KB=2305843009213693.952",
            "MB=2305843009213.693952",
            "GB=2305843009.213693952",
            "TB=2305843.009",
            "PB=2305.843009",
            "EB=2.305843009",
            "KiB=2251799813685248",
            "MiB=2199023255552",
            "GiB=2147483648",
            "TiB=2097152",
            "PiB=2048",
            "EiB=2");
    }

    [Fact]
    public void ConvertZero()
    {
        AssertConversion(
            "0 B",
            "Bytes=0",
            "KB=0",
            "MB=0",
            "GB=0",
            "TB=0",
            "PB=0",
            "EB=0",
            "KiB=0",
            "MiB=0",
            "GiB=0",
            "TiB=0",
            "PiB=0",
            "EiB=0");
    }

    [Theory]
    [InlineData("1024", "Bytes", "1024")]
    [InlineData("  1024  ", "Bytes", "1024")]
    [InlineData("1024 B", "Bytes", "1024")]
    [InlineData("1024 bytes", "Bytes", "1024")]
    [InlineData("1024 byte", "Bytes", "1024")]
    [InlineData("1024 kb", "KB", "1024")]
    [InlineData("1024 Kb", "KiB", "1000")]
    [InlineData("2.5 gb", "MB", "2500")]
    [InlineData("2.5 gb", "GiB", "2.328306437")]
    [InlineData("1 mib", "Bytes", "1048576")]
    [InlineData("1.0 MB", "MB", "1")]
    [InlineData("007 MB", "MB", "7")]
    internal void ConvertWithDifferentSpellings(string input, string unit, string expectedValue)
    {
        DataSizeHelper.DataSizeConversionError error = DataSizeHelper.TryConvert(input, out DataSizeConversionResult result);

        error.Should().Be(DataSizeHelper.DataSizeConversionError.None);
        result.Entries.Single(e => e.Unit == unit).Value.Should().Be(expectedValue);
    }

    [Fact]
    public void ReportEmptyErrorForNull()
    {
        DataSizeHelper.DataSizeConversionError error = DataSizeHelper.TryConvert(null, out DataSizeConversionResult result);

        error.Should().Be(DataSizeHelper.DataSizeConversionError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("", DataSizeHelper.DataSizeConversionError.Empty)]
    [InlineData("   ", DataSizeHelper.DataSizeConversionError.Empty)]
    [InlineData("abc", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("-5 MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("abc MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("1.2.3 MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("1. MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData(".5 MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("1,024 MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("1e3 MB", DataSizeHelper.DataSizeConversionError.InvalidNumber)]
    [InlineData("1024 MB extra", DataSizeHelper.DataSizeConversionError.InvalidFormat)]
    [InlineData("1024 XB", DataSizeHelper.DataSizeConversionError.InvalidUnit)]
    [InlineData("1024 KBs", DataSizeHelper.DataSizeConversionError.InvalidUnit)]
    [InlineData("99999999999999999999999999999", DataSizeHelper.DataSizeConversionError.OutOfRange)]
    [InlineData("79228162514264337593543950335 EB", DataSizeHelper.DataSizeConversionError.OutOfRange)]
    [InlineData("99999999999999999999999999999999999999 bytes", DataSizeHelper.DataSizeConversionError.OutOfRange)]
    internal void ReportInvalidInput(string input, DataSizeHelper.DataSizeConversionError expectedError)
    {
        DataSizeHelper.DataSizeConversionError error = DataSizeHelper.TryConvert(input, out DataSizeConversionResult result);

        error.Should().Be(expectedError);
        result.Should().BeNull();
    }

    private static void AssertConversion(string input, params string[] expectedEntries)
    {
        DataSizeHelper.DataSizeConversionError error = DataSizeHelper.TryConvert(input, out DataSizeConversionResult result);

        error.Should().Be(DataSizeHelper.DataSizeConversionError.None);
        result.Should().NotBeNull();
        result.Entries.Should().HaveCount(expectedEntries.Length);

        for (int i = 0; i < expectedEntries.Length; i++)
        {
            string[] parts = expectedEntries[i].Split('=', 2);
            result.Entries[i].Should().Be(new DataSizeEntry(parts[0], parts[1]));
        }
    }
}
