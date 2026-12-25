using System.Globalization;
using System.Text;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Graphic.SvgMinifier;

[Export(typeof(IGuiTool))]
[Name("SvgMinifier")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF488',
    GroupName = PredefinedCommonToolGroupNames.Graphic,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Graphic.SvgMinifier.SvgMinifier",
    ShortDisplayTitleResourceName = nameof(SvgMinifier.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(SvgMinifier.LongDisplayTitle),
    DescriptionResourceName = nameof(SvgMinifier.Description),
    AccessibleNameResourceName = nameof(SvgMinifier.AccessibleName),
    SearchKeywordsResourceName = nameof(SvgMinifier.SearchKeywords))]
internal sealed class SvgMinifierGuiTool : IGuiTool
{
    private enum GridRow
    {
        Input,
        Output,
        InfoBar
    }

    private enum GridColumn
    {
        Stretch
    }

    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("svg-minifier-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("svg-minifier-output");
    private readonly IUIInfoBar _infoBar = InfoBar("svg-minifier-info-bar");

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Input, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.InfoBar, Auto))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(SvgMinifier.InputTitle)
                            .Language("xml")
                            .OnTextChanged(OnInputTextChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(SvgMinifier.OutputTitle)
                            .Language("xml")
                            .ReadOnly()
                            .Extendable()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        ResultInfo<string> result = SvgMinifierHelper.Minify(value);

        if (!result.HasSucceeded || result.Data is null)
        {
            _infoBar.Error();
            _infoBar.Title(SvgMinifier.InvalidInputTitle);
            _infoBar.Description(result.Data ?? string.Empty);
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        string minified = result.Data;
        int originalBytes = Encoding.UTF8.GetByteCount(value);
        int minifiedBytes = Encoding.UTF8.GetByteCount(minified);
        double savedPercent = originalBytes == 0 ? 0 : (originalBytes - minifiedBytes) * 100.0 / originalBytes;

        _infoBar.Informational();
        _infoBar.Title(SvgMinifier.MinifiedTitle);
        _infoBar.Description(string.Format(CultureInfo.InvariantCulture, SvgMinifier.MinifiedSummary, originalBytes, minifiedBytes, savedPercent));
        _infoBar.Open();
        _outputText.Text(minified);
    }
}
