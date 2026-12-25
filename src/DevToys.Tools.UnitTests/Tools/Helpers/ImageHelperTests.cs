using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class ImageHelperTests : TestBase
{
    [Theory]
    [InlineData(null, 75)]
    [InlineData(0, 1)]
    [InlineData(-10, 1)]
    [InlineData(1, 1)]
    [InlineData(50, 50)]
    [InlineData(100, 100)]
    [InlineData(101, 100)]
    [InlineData(500, 100)]
    public void NormalizeQualityClampsToSupportedRange(int? quality, int expected)
    {
        ImageHelper.NormalizeQuality(quality).Should().Be(expected);
    }

    [Theory]
    [InlineData("JPEG")]
    [InlineData("WEBP")]
    public async Task LowerQualityProducesSmallerLossyFile(string formatName)
    {
        ImageConverterSupportedFormat format = ParseFormat(formatName);
        using Image<Rgba32> image = CreateNoisyImage();

        byte[] lowQuality = await SaveToBytesAsync(image, format, quality: 10);
        byte[] highQuality = await SaveToBytesAsync(image, format, quality: 95);

        lowQuality.Length.Should().BeLessThan(highQuality.Length);
    }

    [Theory]
    [InlineData("JPEG")]
    [InlineData("WEBP")]
    public async Task EncodingWithoutQualityMatchesDefaultQuality(string formatName)
    {
        ImageConverterSupportedFormat format = ParseFormat(formatName);
        using Image<Rgba32> image = CreateNoisyImage();

        byte[] withoutQuality = await SaveToBytesAsync(image, format, quality: null);
        byte[] withDefaultQuality = await SaveToBytesAsync(image, format, quality: ImageHelper.DefaultQuality);

        withoutQuality.Should().Equal(withDefaultQuality);
    }

    [Theory]
    [InlineData("JPEG", 0, 1)]
    [InlineData("JPEG", -5, 1)]
    [InlineData("JPEG", 250, 100)]
    [InlineData("WEBP", 0, 1)]
    [InlineData("WEBP", 250, 100)]
    public async Task LossyQualityIsClampedToSupportedRange(string formatName, int requestedQuality, int expectedQuality)
    {
        ImageConverterSupportedFormat format = ParseFormat(formatName);
        using Image<Rgba32> image = CreateNoisyImage();

        byte[] clamped = await SaveToBytesAsync(image, format, quality: requestedQuality);
        byte[] expected = await SaveToBytesAsync(image, format, quality: expectedQuality);

        clamped.Should().Equal(expected);
    }

    [Theory]
    [InlineData("PNG")]
    [InlineData("BMP")]
    [InlineData("PBM")]
    [InlineData("TGA")]
    [InlineData("TIFF")]
    public async Task LosslessFormatsIgnoreQuality(string formatName)
    {
        ImageConverterSupportedFormat format = ParseFormat(formatName);
        using Image<Rgba32> image = CreateNoisyImage();

        byte[] lowestQuality = await SaveToBytesAsync(image, format, quality: 1);
        byte[] highestQuality = await SaveToBytesAsync(image, format, quality: 100);

        lowestQuality.Should().Equal(highestQuality);
    }

    [Theory]
    [InlineData("JPEG")]
    [InlineData("WEBP")]
    public async Task LossyOutputIsStillDecodable(string formatName)
    {
        ImageConverterSupportedFormat format = ParseFormat(formatName);
        using Image<Rgba32> image = CreateNoisyImage();

        byte[] encoded = await SaveToBytesAsync(image, format, quality: 30);
        using var decoded = Image.Load<Rgba32>(encoded);

        decoded.Width.Should().Be(64);
        decoded.Height.Should().Be(64);
    }

    private static ImageConverterSupportedFormat ParseFormat(string formatName)
        => Enum.Parse<ImageConverterSupportedFormat>(formatName);

    private static Image<Rgba32> CreateNoisyImage(int size = 64)
    {
        var image = new Image<Rgba32>(size, size);
        var random = new Random(12345);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                image[x, y] = new Rgba32(
                    (byte)random.Next(256),
                    (byte)random.Next(256),
                    (byte)random.Next(256));
            }
        }

        return image;
    }

    private static async Task<byte[]> SaveToBytesAsync(Image<Rgba32> image, ImageConverterSupportedFormat format, int? quality)
    {
        using var stream = new MemoryStream();
        await ImageHelper.SaveAsync(stream, image, format, CancellationToken.None, quality);
        return stream.ToArray();
    }
}
