using System.Text;
using DevToys.Tools.SmartDetection;
using DevToys.Tools.Tools.Graphic.ImageMetadata;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Png.Chunks;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.UnitTests.Tools.Graphic.ImageMetadata;

public sealed class ImageMetadataExtractorGuiToolTests : TestBase, IDisposable
{
    private readonly ImageMetadataExtractorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIFileSelector _fileSelector;
    private readonly IUIInfoBar _infoBar;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly string _tempDirectory;

    public ImageMetadataExtractorGuiToolTests()
    {
        _tool = new ImageMetadataExtractorGuiTool(new MockIFileStorage());
        _toolView = _tool.View;

        _fileSelector = (IUIFileSelector)_toolView.GetChildElementById("image-metadata-file-selector");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("image-metadata-info-bar");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("image-metadata-output");

        _tempDirectory = Path.Combine(Path.GetTempPath(), "DevToys.Tests", "ImageMetadata", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    [Fact]
    public void DefaultState_ShowsNothing()
    {
        _fileSelector.CanSelectManyFiles.Should().BeFalse();
        _fileSelector.AllowedFileExtensions.Should().BeEquivalentTo(StaticImageFileDataTypeDetector.SupportedFileTypes);
        _infoBar.IsOpened.Should().BeFalse();
        _infoBar.Title.Should().Be(ImageMetadataExtractor.ExtractionFailedTitle);
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _outputText.Text.Should().BeEmpty();
        _outputText.IsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task SelectPngFile_WithTextChunk_ShowsMetadata()
    {
        string path = WriteTempFile(
            "sample.png",
            CreatePngBytes(
                2,
                3,
                image => image.Metadata.GetPngMetadata().TextData.Add(new PngTextData("Comment", "Hello", string.Empty, string.Empty))));

        await SelectFileAsync(path);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.IsVisible.Should().BeTrue();
        _outputText.Text.Should().Be(
            "Format: PNG\n"
            + "Width: 2\n"
            + "Height: 3\n"
            + "PNG text:\n"
            + "  Comment: Hello");
    }

    [Fact]
    public async Task SelectJpegFile_WithExifProfile_ShowsMetadata()
    {
        string path = WriteTempFile(
            "photo.jpg",
            CreateJpegBytes(
                4,
                5,
                image =>
                {
                    var exif = new ExifProfile();
                    exif.SetValue(ExifTag.Make, "Contoso");
                    exif.SetValue(ExifTag.Model, "Camera X");
                    image.Metadata.ExifProfile = exif;
                }));

        await SelectFileAsync(path);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.IsVisible.Should().BeTrue();
        _outputText.Text.Should().Be(
            "Format: JPEG\n"
            + "Width: 4\n"
            + "Height: 5\n"
            + "EXIF:\n"
            + "  Make: Contoso\n"
            + "  Model: Camera X");
    }

    [Fact]
    public async Task SelectEmptyFile_ShowsEmptyFileError()
    {
        string path = WriteTempFile("empty.png", Array.Empty<byte>());

        await SelectFileAsync(path);

        _outputText.Text.Should().BeEmpty();
        _outputText.IsVisible.Should().BeFalse();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(ImageMetadataExtractor.EmptyFileMessage);
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
    }

    [Fact]
    public async Task SelectTruncatedImageFile_ShowsInvalidImageError()
    {
        string path = WriteTempFile("truncated.png", CreatePngBytes(16, 16, configure: null)[..24]);

        await SelectFileAsync(path);

        _outputText.Text.Should().BeEmpty();
        _outputText.IsVisible.Should().BeFalse();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Title.Should().Be(ImageMetadataExtractor.ExtractionFailedTitle);
        _infoBar.Description.Should().Be(ImageMetadataExtractor.InvalidImageMessage);
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
    }

    [Fact]
    public async Task SelectNonImageContent_ShowsUnsupportedFormatError()
    {
        string path = WriteTempFile("not-an-image.png", Encoding.UTF8.GetBytes("This is definitely not an image."));

        await SelectFileAsync(path);

        _outputText.Text.Should().BeEmpty();
        _outputText.IsVisible.Should().BeFalse();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Title.Should().Be(ImageMetadataExtractor.ExtractionFailedTitle);
        _infoBar.Description.Should().Be(ImageMetadataExtractor.UnsupportedFormatMessage);
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
    }

    [Fact]
    public async Task SelectInvalidThenValidFile_ShowsMetadataAndClosesError()
    {
        string invalidPath = WriteTempFile("broken.png", Encoding.UTF8.GetBytes("This is definitely not an image."));
        string validPath = WriteTempFile("valid.png", CreatePngBytes(3, 2, configure: null));

        await SelectFileAsync(invalidPath);
        _infoBar.IsOpened.Should().BeTrue();

        await SelectFileAsync(validPath);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.IsVisible.Should().BeTrue();
        _outputText.Text.Should().Be(
            "Format: PNG\n"
            + "Width: 3\n"
            + "Height: 2");
    }

    [Fact]
    public async Task SelectValidThenInvalidFile_HidesMetadataAndShowsError()
    {
        string validPath = WriteTempFile("valid.png", CreatePngBytes(3, 2, configure: null));
        string emptyPath = WriteTempFile("empty.png", Array.Empty<byte>());

        await SelectFileAsync(validPath);
        _outputText.IsVisible.Should().BeTrue();

        await SelectFileAsync(emptyPath);

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(ImageMetadataExtractor.EmptyFileMessage);
        _outputText.Text.Should().BeEmpty();
        _outputText.IsVisible.Should().BeFalse();
    }

    public void Dispose()
    {
        _tool.Dispose();

        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    private async Task SelectFileAsync(string path)
    {
        _tool.OnDataReceived("StaticImageFile", new FileInfo(path));
        if (_tool.WorkTask is not null)
        {
            await _tool.WorkTask;
        }
    }

    private string WriteTempFile(string fileName, byte[] content)
    {
        string path = Path.Combine(_tempDirectory, fileName);
        File.WriteAllBytes(path, content);
        return path;
    }

    private static byte[] CreatePngBytes(int width, int height, Action<Image<Rgba32>> configure)
    {
        using var image = new Image<Rgba32>(width, height);
        configure?.Invoke(image);

        using var stream = new MemoryStream();
        image.Save(stream, PngFormat.Instance);
        return stream.ToArray();
    }

    private static byte[] CreateJpegBytes(int width, int height, Action<Image<Rgba32>> configure)
    {
        using var image = new Image<Rgba32>(width, height);
        configure?.Invoke(image);

        using var stream = new MemoryStream();
        image.Save(stream, JpegFormat.Instance);
        return stream.ToArray();
    }
}
