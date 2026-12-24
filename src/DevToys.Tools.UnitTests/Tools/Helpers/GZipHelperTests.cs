using System.Text;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class GZipHelperTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("", "H4sIAAAAAAAACgMAAAAAAAAAAAA=")]
    [InlineData("  ", "H4sIAAAAAAAAClNQAACVFjPvAgAAAA==")]
    [InlineData("Hello World!", "H4sIAAAAAAAACvNIzcnJVwjPL8pJUQQAoxwpHAwAAAA=")]
    [InlineData("Hello World! é)à", "H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=")]
    [InlineData("H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=", "H4sIAAAAAAAACvMwKfZ0hALnMj/PquQ8r7DyrAAfiwKv0LBAkzI3nyoLR0/HVK9cc6MKsFJbAI7LDrY0AAAA")]
    internal async Task CompressToGZipWindows(string input, string expectedResult)
    {
        if (OperatingSystem.IsWindows())
        {
            (await GZipHelper.CompressGZipDataAsync(
                    input,
                    new MockILogger(),
                    CancellationToken.None))
                .compressedData
                .Should()
                .Be(expectedResult);
        }
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "H4sIAAAAAAAAEwMAAAAAAAAAAAA=")]
    [InlineData("  ", "H4sIAAAAAAAAE1NQAACVFjPvAgAAAA==")]
    [InlineData("Hello World!", "H4sIAAAAAAAAE/NIzcnJVwjPL8pJUQQAoxwpHAwAAAA=")]
    [InlineData("Hello World! é)à", "H4sIAAAAAAAAE/NIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=")]
    [InlineData("H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=", "H4sIAAAAAAAAE/MwKfZ0hALnMj/PquQ8r7DyrAAfiwKv0LBAkzI3nyoLR0/HVK9cc6MKsFJbAI7LDrY0AAAA")]
    internal async Task CompressToGZipMacOS(string input, string expectedResult)
    {
        if (OperatingSystem.IsMacOS())
        {
            (await GZipHelper.CompressGZipDataAsync(
                    input,
                    new MockILogger(),
                    CancellationToken.None))
                .compressedData
                .Should()
                .Be(expectedResult);
        }
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "H4sIAAAAAAAAAwMAAAAAAAAAAAA=")]
    [InlineData("  ", "H4sIAAAAAAAAA1NQAACVFjPvAgAAAA==")]
    [InlineData("Hello World!", "H4sIAAAAAAAAA/NIzcnJVwjPL8pJUQQAoxwpHAwAAAA=")]
    [InlineData("Hello World! é)à", "H4sIAAAAAAAAA/NIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=")]
    [InlineData("H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=", "H4sIAAAAAAAAA/MwKfZ0hALnMj/PquQ8r7DyrAAfiwKv0LBAkzI3nyoLR0/HVK9cc6MKsFJbAI7LDrY0AAAA")]
    internal async Task CompressToGZipLinux(string input, string expectedResult)
    {
        if (OperatingSystem.IsLinux())
        {
            (await GZipHelper.CompressGZipDataAsync(
                    input,
                    new MockILogger(),
                    CancellationToken.None))
                .compressedData
                .Should()
                .Be(expectedResult);
        }
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("H4sIAAAAAAAACgMAAAAAAAAAAAA=", "")]
    [InlineData("H4sIAAAAAAAAClNQAACVFjPvAgAAAA==", "  ")]
    [InlineData("H4sIAAAAAAAACvNIzcnJVwjPL8pJUQQAoxwpHAwAAAA=", "Hello World!")]
    [InlineData("H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=", "Hello World! é)à")]
    [InlineData("H4sIAAAAAAAACvMwKfZ0hALnMj/PquQ8r7DyrAAfiwKv0LBAkzI3nyoLR0/HVK9cc6MKsFJbAI7LDrY0AAAA", "H4sIAAAAAAAACvNIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=")]
    [InlineData("Hello", "<Invalid GZip data>")]
    internal async Task DecompressGZip(string input, string expectedResult)
    {
        (await GZipHelper.DecompressGZipDataAsync(
            input,
            new MockILogger(),
            CancellationToken.None))
            .decompressedData
            .Should()
            .Be(expectedResult);
    }

    [Fact]
    internal async Task CompressReportsUncompressedAndCompressedSizes()
    {
        const string input = "Hello World! é)à";

        var result = await GZipHelper.CompressGZipDataAsync(
            input,
            new MockILogger(),
            CancellationToken.None);

        int expectedUncompressedSize = Encoding.UTF8.GetByteCount(input);
        int expectedCompressedSize = Convert.FromBase64String(result.compressedData).Length;

        result.uncompressedSize.Should().Be(expectedUncompressedSize);
        result.compressedSize.Should().Be(expectedCompressedSize);
        result.compressionPercentage.Should().Be((double)(expectedUncompressedSize - expectedCompressedSize) / expectedUncompressedSize * 100);
    }

    [Fact]
    internal async Task DecompressReportsUncompressedAndCompressedSizes()
    {
        const string compressedData = "H4sIAAAAAAAAE/NIzcnJVwjPL8pJUVQ4vFLz8AIAeJm72xIAAAA=";
        const string expectedResult = "Hello World! é)à";

        var result = await GZipHelper.DecompressGZipDataAsync(
            compressedData,
            new MockILogger(),
            CancellationToken.None);

        int expectedUncompressedSize = Encoding.UTF8.GetByteCount(expectedResult);
        int expectedCompressedSize = Convert.FromBase64String(compressedData).Length;

        result.decompressedData.Should().Be(expectedResult);
        result.uncompressedSize.Should().Be(expectedUncompressedSize);
        result.compressedSize.Should().Be(expectedCompressedSize);
        result.compressionPercentage.Should().Be((double)(expectedUncompressedSize - expectedCompressedSize) / expectedUncompressedSize * 100);
    }

    [Fact]
    internal async Task InvalidGZipDataReportsZeroSizes()
    {
        var result = await GZipHelper.DecompressGZipDataAsync(
            "Hello",
            new MockILogger(),
            CancellationToken.None);

        result.decompressedData.Should().Be("<Invalid GZip data>");
        result.uncompressedSize.Should().Be(0);
        result.compressedSize.Should().Be(0);
        result.compressionPercentage.Should().Be(0);
    }
}
