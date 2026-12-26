using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Testers.JsonComparer;

[Export(typeof(IGuiTool))]
[Name("JsonComparer")]
[ToolDisplayInformation(
    IconFontName = "DevToys-Tools-Icons",
    IconGlyph = '\u0108',
    GroupName = PredefinedCommonToolGroupNames.Testers,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Testers.JsonComparer.JsonComparer",
    ShortDisplayTitleResourceName = nameof(JsonComparer.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(JsonComparer.LongDisplayTitle),
    DescriptionResourceName = nameof(JsonComparer.Description),
    AccessibleNameResourceName = nameof(JsonComparer.AccessibleName),
    SearchKeywordsResourceName = nameof(JsonComparer.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Json)]
internal sealed class JsonComparerGuiTool : IGuiTool, IDisposable
{
    private const string JsonLanguage = "json";

    private enum GridRow
    {
        Error,
        Output
    }

    private enum GridColumn
    {
        Content
    }

    private readonly DisposableSemaphore _semaphore = new();
    private readonly IUIMultiLineTextInput _originalInput = MultiLineTextInput("json-comparer-original-input");
    private readonly IUIMultiLineTextInput _modifiedInput = MultiLineTextInput("json-comparer-modified-input");
    private readonly IUIMultiLineTextInput _output = MultiLineTextInput("json-comparer-output");
    private readonly IUIInfoBar _invalidJsonInfoBar = InfoBar("json-comparer-error-info-bar");

    private CancellationTokenSource? _cancellationTokenSource;

    [ImportingConstructor]
    public JsonComparerGuiTool()
    {
    }

    internal Task? WorkTask { get; private set; }

    public UIToolView View
        => new(
            isScrollable: false,
            SplitGrid()
                .Horizontal()
                .TopPaneLength(new UIGridLength(1, UIGridUnitType.Fraction))
                .BottomPaneLength(new UIGridLength(2, UIGridUnitType.Fraction))

                .WithTopPaneChild(
                    SplitGrid()
                        .Vertical()
                        .WithLeftPaneChild(
                            _originalInput
                                .Title(JsonComparer.OriginalJsonTitle)
                                .Language(JsonLanguage)
                                .OnTextChanged(OnInputChanged))
                        .WithRightPaneChild(
                            _modifiedInput
                                .Title(JsonComparer.ModifiedJsonTitle)
                                .Language(JsonLanguage)
                                .OnTextChanged(OnInputChanged)))

                .WithBottomPaneChild(
                    Grid()
                        .RowSmallSpacing()
                        .Rows(
                            (GridRow.Error, Auto),
                            (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                        .Columns(
                            (GridColumn.Content, new UIGridLength(1, UIGridUnitType.Fraction)))
                        .Cells(
                            Cell(
                                GridRow.Error,
                                GridColumn.Content,
                                _invalidJsonInfoBar
                                    .NonClosable()
                                    .Title(JsonComparer.InvalidJsonTitle)
                                    .Error()),
                            Cell(
                                GridRow.Output,
                                GridColumn.Content,
                                _output
                                    .Title(JsonComparer.DifferencesTitle)
                                    .ReadOnly()
                                    .Extendable()))));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Json && parsedData is string json)
        {
            _originalInput.Text(json);
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _semaphore.Dispose();
    }

    private void OnInputChanged(string text)
    {
        StartCompare();
    }

    private void StartCompare()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = new CancellationTokenSource();

        WorkTask = CompareAsync(
            _originalInput.Text,
            _modifiedInput.Text,
            _cancellationTokenSource.Token);
    }

    private async Task CompareAsync(string originalJson, string modifiedJson, CancellationToken cancellationToken)
    {
        using (await _semaphore.WaitAsync(cancellationToken))
        {
            await TaskSchedulerAwaiter.SwitchOffMainThreadAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(originalJson) || string.IsNullOrWhiteSpace(modifiedJson))
            {
                _output.Text(string.Empty);
                _invalidJsonInfoBar.Close();
                return;
            }

            if (JsonComparerHelper.TryCompare(
                originalJson,
                modifiedJson,
                out string result,
                out JsonComparerHelper.JsonComparerError error,
                out string errorMessage))
            {
                _output.Text(result);
                _invalidJsonInfoBar.Close();
            }
            else
            {
                _output.Text(string.Empty);
                string description = error == JsonComparerHelper.JsonComparerError.InvalidOriginalJson
                    ? string.Format(CultureInfo.InvariantCulture, JsonComparer.InvalidOriginalJsonDescription, errorMessage)
                    : string.Format(CultureInfo.InvariantCulture, JsonComparer.InvalidModifiedJsonDescription, errorMessage);
                _invalidJsonInfoBar.Description(description);
                _invalidJsonInfoBar.Open();
            }
        }
    }
}
