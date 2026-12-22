using DevToys.Tools.Tools.Graphic.ImageConverter;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

public sealed class ImageConverterGuiToolTests : TestBase
{
    private readonly MockIFileStorage _fileStorage = new();
    private readonly ImageConverterGuiTool _tool;

    public ImageConverterGuiToolTests()
    {
        _tool = new ImageConverterGuiTool(new MockISettingsProvider(), _fileStorage);
        _ = _tool.View;
    }

    [Fact(DisplayName = "Receiving a file that no longer exists should be ignored instead of crashing")]
    public async Task OnDataReceivedWithMissingFileShouldBeIgnored()
    {
        var missingFile = new FileInfo(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png"));

        _tool.OnDataReceived("StaticImageFile", missingFile);
        _tool.OnDataReceived("StaticImageFiles", new[] { missingFile });

        await Task.Delay(100, TestContext.Current.CancellationToken);
        _tool.ItemList.Items.Should().BeEmpty();
    }

    [Fact(DisplayName = "Receiving existing files should add a task for each of them")]
    public async Task OnDataReceivedWithExistingFilesShouldAddTasks()
    {
        string filePath = Path.Combine("Tools", "TestData", "Base64ImageEncoderDecoder", "PNG_transparency_demonstration_1.png");
        FileInfo inputFile = TestDataProvider.GetFile(filePath);

        _tool.OnDataReceived("StaticImageFile", inputFile);
        _tool.OnDataReceived("StaticImageFiles", new[] { inputFile });

        await Task.Delay(100, TestContext.Current.CancellationToken);
        _tool.ItemList.Items.Should().HaveCount(2);
    }
}