using System.Globalization;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Converters.CurlConverter;

[Export(typeof(IGuiTool))]
[Name("CurlConverter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF45A',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.CurlConverter.CurlConverter",
    ShortDisplayTitleResourceName = nameof(CurlConverter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(CurlConverter.LongDisplayTitle),
    DescriptionResourceName = nameof(CurlConverter.Description),
    AccessibleNameResourceName = nameof(CurlConverter.AccessibleName),
    SearchKeywordsResourceName = nameof(CurlConverter.SearchKeywords))]
[AcceptedDataTypeName(PredefinedCommonDataTypeNames.Text)]
internal sealed class CurlConverterGuiTool : IGuiTool
{
    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("curl-converter-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("curl-converter-output");
    private readonly IUIInfoBar _infoBar = InfoBar("curl-converter-info-bar");

    [ImportingConstructor]
    public CurlConverterGuiTool()
    {
    }

    public UIToolView View
        => new(
            isScrollable: true,
            SplitGrid()
                .Vertical()
                .WithLeftPaneChild(
                    _inputText
                        .Title(CurlConverter.InputTitle)
                        .OnTextChanged(OnInputTextChanged))
                .WithRightPaneChild(
                    Stack()
                        .Vertical()
                        .MediumSpacing()
                        .WithChildren(
                            _infoBar
                                .NonClosable(),
                            _outputText
                                .Title(CurlConverter.OutputTitle)
                                .ReadOnly()
                                .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Text
            && parsedData is string text)
        {
            _inputText.Text(text);
        }
    }

    private void OnInputTextChanged(string text)
    {
        string input = text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        CurlConversionError error = CurlHelper.TryConvert(input, out string request, out string detail);

        if (error != CurlConversionError.None)
        {
            _infoBar.Error();
            _infoBar.Title(CurlConverter.InvalidInputTitle);
            _infoBar.Description(FormatError(error, detail));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(request);
    }

    private static string FormatError(CurlConversionError error, string detail)
    {
        return error switch
        {
            CurlConversionError.Empty => CurlConverter.EmptyMessage,
            CurlConversionError.UnterminatedQuote => string.Format(CultureInfo.CurrentCulture, CurlConverter.UnterminatedQuoteMessage, detail),
            CurlConversionError.InvalidCommand => string.Format(CultureInfo.CurrentCulture, CurlConverter.InvalidCommandMessage, detail),
            CurlConversionError.MissingValue => string.Format(CultureInfo.CurrentCulture, CurlConverter.MissingValueMessage, detail),
            CurlConversionError.MissingUrl => CurlConverter.MissingUrlMessage,
            CurlConversionError.MultipleUrls => string.Format(CultureInfo.CurrentCulture, CurlConverter.MultipleUrlsMessage, detail),
            CurlConversionError.InvalidHeader => string.Format(CultureInfo.CurrentCulture, CurlConverter.InvalidHeaderMessage, detail),
            CurlConversionError.UnsupportedOption => string.Format(CultureInfo.CurrentCulture, CurlConverter.UnsupportedOptionMessage, detail),
            CurlConversionError.UnsupportedFileReference => string.Format(CultureInfo.CurrentCulture, CurlConverter.UnsupportedFileReferenceMessage, detail),
            CurlConversionError.UnsupportedUrl => string.Format(CultureInfo.CurrentCulture, CurlConverter.UnsupportedUrlMessage, detail),
            _ => string.Empty,
        };
    }
}
