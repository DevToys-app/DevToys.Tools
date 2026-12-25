using DevToys.Tools.Helpers;
using DevToys.Tools.SmartDetection;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.Tools.Graphic.ImageMetadata;

[Export(typeof(IGuiTool))]
[Name("ImageMetadataExtractor")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF499',
    GroupName = PredefinedCommonToolGroupNames.Graphic,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Graphic.ImageMetadata.ImageMetadataExtractor",
    ShortDisplayTitleResourceName = nameof(ImageMetadataExtractor.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(ImageMetadataExtractor.LongDisplayTitle),
    DescriptionResourceName = nameof(ImageMetadataExtractor.Description),
    SearchKeywordsResourceName = nameof(ImageMetadataExtractor.SearchKeywords),
    AccessibleNameResourceName = nameof(ImageMetadataExtractor.AccessibleName))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Image)]
[AcceptedDataTypeName("StaticImageFile")]
internal sealed class ImageMetadataExtractorGuiTool : IGuiTool, IDisposable
{
    private enum GridRows
    {
        FileInput,
        Result,
    }

    private enum GridColumns
    {
        Stretch,
    }

    private readonly ILogger _logger;
    private readonly IFileStorage _fileStorage;
    private readonly IUIFileSelector _fileSelector = FileSelector("image-metadata-file-selector");
    private readonly IUIInfoBar _infoBar = InfoBar("image-metadata-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("image-metadata-output");

    private CancellationTokenSource? _cancellationTokenSource;
    private SandboxedFileReader? _selectedFile;

    [ImportingConstructor]
    public ImageMetadataExtractorGuiTool(IFileStorage fileStorage)
    {
        _logger = this.Log();
        _fileStorage = fileStorage;
    }

    // For unit tests.
    internal Task? WorkTask { get; private set; }

    public UIToolView View
        => new(
            isScrollable: false,
            Grid()
                .RowLargeSpacing()
                .ColumnLargeSpacing()

                .Rows(
                    (GridRows.FileInput, Auto),
                    (GridRows.Result, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Columns(
                    (GridColumns.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))

                .Cells(
                    Cell(
                        GridRows.FileInput,
                        GridColumns.Stretch,

                        _fileSelector
                            .CanSelectOneFile()
                            .LimitFileTypesTo(StaticImageFileDataTypeDetector.SupportedFileTypes)
                            .OnFilesSelected(OnFilesSelected)),

                    Cell(
                        GridRows.Result,
                        GridColumns.Stretch,

                        Stack()
                            .Vertical()
                            .MediumSpacing()

                            .WithChildren(
                                _infoBar
                                    .Title(ImageMetadataExtractor.ExtractionFailedTitle)
                                    .NonClosable()
                                    .Error()
                                    .Close(),

                                _outputText
                                    .Title(ImageMetadataExtractor.MetadataTitle)
                                    .ReadOnly()
                                    .Extendable()
                                    .Hide()))));

    public async void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Image && parsedData is Image<Rgba32> image)
        {
            FileInfo temporaryFile = _fileStorage.CreateSelfDestroyingTempFile("png");

            using (image)
            {
                using Stream fileStream = _fileStorage.OpenWriteFile(temporaryFile.FullName, replaceIfExist: true);
                await image.SaveAsPngAsync(fileStream);
            }

            _fileSelector.WithFiles(SandboxedFileReader.FromFileInfo(temporaryFile)); // This will trigger a new extraction.
        }
        else if (dataTypeName == "StaticImageFile" && parsedData is FileInfo file)
        {
            _fileSelector.WithFiles(SandboxedFileReader.FromFileInfo(file)); // This will trigger a new extraction.
        }
    }

    public void Dispose()
    {
        _selectedFile?.Dispose();
        CancelExtraction();
    }

    private void OnFilesSelected(SandboxedFileReader[] files)
    {
        Guard.HasSizeEqualTo(files, 1);

        _selectedFile?.Dispose();
        _selectedFile = files[0];

        CancelExtraction();

        _cancellationTokenSource = new CancellationTokenSource();
        WorkTask = ExtractAsync(_selectedFile, _cancellationTokenSource.Token);
    }

    private void CancelExtraction()
    {
        try
        {
            _cancellationTokenSource?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // Ignore.
        }
        finally
        {
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }

        _infoBar.Close();
    }

    private async Task ExtractAsync(SandboxedFileReader file, CancellationToken cancellationToken)
    {
        string metadata = string.Empty;
        ImageMetadataError error;

        try
        {
            using Stream fileStream = await file.GetNewAccessToFileContentAsync(cancellationToken);
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            error = ImageMetadataHelper.TryExtract(fileStream, out metadata);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract the image metadata.");
            metadata = string.Empty;
            error = ImageMetadataError.InvalidImage;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (error == ImageMetadataError.None)
        {
            _infoBar.Close();
            _outputText.Text(metadata).Show();
        }
        else
        {
            _outputText.Text(string.Empty).Hide();
            _infoBar
                .Description(GetErrorMessage(error))
                .Open();
        }
    }

    private static string GetErrorMessage(ImageMetadataError error)
    {
        return error switch
        {
            ImageMetadataError.Empty => ImageMetadataExtractor.EmptyFileMessage,
            ImageMetadataError.UnsupportedFormat => ImageMetadataExtractor.UnsupportedFormatMessage,
            _ => ImageMetadataExtractor.InvalidImageMessage,
        };
    }
}
