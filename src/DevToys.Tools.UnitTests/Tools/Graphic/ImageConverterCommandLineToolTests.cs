using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using DevToys.Tools.Tools.Graphic.ImageConverter;
using OneOf;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

[Collection(nameof(TestParallelizationDisabled))]
public sealed class ImageConverterCommandLineToolTests : TestBase
{
    [Theory]
    [InlineData("JPEG")]
    [InlineData("WEBP")]
    public async Task QualityOptionShouldControlOutputFileSize(string formatName)
    {
        var format = Enum.Parse<ImageConverterSupportedFormat>(formatName);
        string tempDirectoryPath = CreateTempDirectory();
        try
        {
            FileInfo inputFile = await CreateInputFileAsync(tempDirectoryPath);
            DirectoryInfo lowQualityDirectory = CreateOutputDirectory(tempDirectoryPath, "low");
            DirectoryInfo highQualityDirectory = CreateOutputDirectory(tempDirectoryPath, "high");

            int lowQualityExitCode = await ConvertAsync(inputFile, format, lowQualityDirectory, quality: 10);
            int highQualityExitCode = await ConvertAsync(inputFile, format, highQualityDirectory, quality: 95);

            lowQualityExitCode.Should().Be(0);
            highQualityExitCode.Should().Be(0);

            var lowQualityOutput = new FileInfo(Path.Combine(lowQualityDirectory.FullName, "input." + format.ToString().ToLowerInvariant()));
            var highQualityOutput = new FileInfo(Path.Combine(highQualityDirectory.FullName, "input." + format.ToString().ToLowerInvariant()));
            lowQualityOutput.Exists.Should().BeTrue();
            highQualityOutput.Exists.Should().BeTrue();
            lowQualityOutput.Length.Should().BeLessThan(highQualityOutput.Length);
        }
        finally
        {
            Directory.Delete(tempDirectoryPath, recursive: true);
        }
    }

    [Fact]
    public async Task DefaultQualityShouldMatchExplicitDefaultQuality()
    {
        string tempDirectoryPath = CreateTempDirectory();
        try
        {
            FileInfo inputFile = await CreateInputFileAsync(tempDirectoryPath);
            DirectoryInfo defaultDirectory = CreateOutputDirectory(tempDirectoryPath, "default");
            DirectoryInfo explicitDirectory = CreateOutputDirectory(tempDirectoryPath, "explicit");

            int defaultExitCode = await ConvertAsync(inputFile, ImageConverterSupportedFormat.JPEG, defaultDirectory, quality: null);
            int explicitExitCode = await ConvertAsync(inputFile, ImageConverterSupportedFormat.JPEG, explicitDirectory, quality: ImageHelper.DefaultQuality);

            defaultExitCode.Should().Be(0);
            explicitExitCode.Should().Be(0);

            byte[] defaultOutput = File.ReadAllBytes(Path.Combine(defaultDirectory.FullName, "input.jpeg"));
            byte[] explicitOutput = File.ReadAllBytes(Path.Combine(explicitDirectory.FullName, "input.jpeg"));
            defaultOutput.Should().Equal(explicitOutput);
        }
        finally
        {
            Directory.Delete(tempDirectoryPath, recursive: true);
        }
    }

    private static async Task<int> ConvertAsync(FileInfo inputFile, ImageConverterSupportedFormat format, DirectoryInfo outputDirectory, int? quality)
    {
        var tool = new ImageConverterCommandLineTool
        {
            Input = new OneOf<DirectoryInfo, FileInfo>[] { inputFile },
            Format = format,
            Output = outputDirectory,
        };

        if (quality.HasValue)
        {
            tool.Quality = quality.Value;
        }

        return await tool.InvokeAsync(new MockILogger(), CancellationToken.None);
    }

    private static DirectoryInfo CreateOutputDirectory(string tempDirectoryPath, string name)
    {
        string path = Path.Combine(tempDirectoryPath, name);
        Directory.CreateDirectory(path);
        return new DirectoryInfo(path);
    }

    private static string CreateTempDirectory()
    {
        string tempDirectoryPath = Path.Combine(Path.GetTempPath(), "devtoys-image-converter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDirectoryPath);
        return tempDirectoryPath;
    }

    private static async Task<FileInfo> CreateInputFileAsync(string directoryPath)
    {
        string inputDirectoryPath = Path.Combine(directoryPath, "input");
        Directory.CreateDirectory(inputDirectoryPath);
        string inputFilePath = Path.Combine(inputDirectoryPath, "input.png");
        using (var image = new Image<Rgba32>(64, 64))
        {
            var random = new Random(12345);
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    image[x, y] = new Rgba32(
                        (byte)random.Next(256),
                        (byte)random.Next(256),
                        (byte)random.Next(256));
                }
            }

            await image.SaveAsPngAsync(inputFilePath);
        }

        return new FileInfo(inputFilePath);
    }
}
