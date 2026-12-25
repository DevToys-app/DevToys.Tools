using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Text.MarkdownTableFormatter;

[Export(typeof(IGuiTool))]
[Name("MarkdownTableFormatter")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE7DB',
    GroupName = PredefinedCommonToolGroupNames.Text,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Text.MarkdownTableFormatter.MarkdownTableFormatter",
    ShortDisplayTitleResourceName = nameof(MarkdownTableFormatter.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(MarkdownTableFormatter.LongDisplayTitle),
    DescriptionResourceName = nameof(MarkdownTableFormatter.Description),
    AccessibleNameResourceName = nameof(MarkdownTableFormatter.AccessibleName),
    SearchKeywordsResourceName = nameof(MarkdownTableFormatter.SearchKeywords))]
internal sealed class MarkdownTableFormatterGuiTool : IGuiTool
{
    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Input,
        Output,
        InfoBar
    }

    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("markdown-table-formatter-input");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("markdown-table-formatter-output");
    private readonly IUIInfoBar _infoBar = InfoBar("markdown-table-formatter-info-bar");

    [ImportingConstructor]
    public MarkdownTableFormatterGuiTool()
    {
    }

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
                            .Title(MarkdownTableFormatter.InputTitle)
                            .OnTextChanged(OnInputChanged)),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(MarkdownTableFormatter.OutputTitle)
                            .ReadOnly()),
                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar.NonClosable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputChanged(string value)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        string input = _inputText.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(input, out string output);
        if (error != MarkdownTableError.None)
        {
            _infoBar.Error();
            _infoBar.Title(MarkdownTableFormatter.InvalidInputTitle);
            _infoBar.Description(MarkdownTableFormatter.NoTableMessage);
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(output);
    }
}
