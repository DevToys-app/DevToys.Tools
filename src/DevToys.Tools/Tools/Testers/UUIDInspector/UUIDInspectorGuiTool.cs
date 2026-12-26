using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Testers.UUIDInspector;

[Export(typeof(IGuiTool))]
[Name("UUIDInspector")]
[ToolDisplayInformation(
    IconFontName = "DevToys-Tools-Icons",
    IconGlyph = '\u0106',
    GroupName = PredefinedCommonToolGroupNames.Testers,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Testers.UUIDInspector.UUIDInspector",
    ShortDisplayTitleResourceName = nameof(UUIDInspector.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(UUIDInspector.LongDisplayTitle),
    DescriptionResourceName = nameof(UUIDInspector.Description),
    SearchKeywordsResourceName = nameof(UUIDInspector.SearchKeywords),
    AccessibleNameResourceName = nameof(UUIDInspector.AccessibleName))]
internal sealed class UUIDInspectorGuiTool : IGuiTool
{
    private enum GridColumn
    {
        Stretch
    }

    private enum GridRow
    {
        Input,
        InfoBar,
        Output
    }

    private readonly IUIMultiLineTextInput _inputText = MultiLineTextInput("uuid-inspector-input");
    private readonly IUIInfoBar _infoBar = InfoBar("uuid-inspector-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("uuid-inspector-output");

    [ImportingConstructor]
    public UUIDInspectorGuiTool()
    {
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Input, Auto),
                    (GridRow.InfoBar, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        _inputText
                            .Title(UUIDInspector.InputTitle)
                            .CanCopyWhenEditable()
                            .OnTextChanged(OnInputChanged)),

                    Cell(
                        GridRow.InfoBar,
                        GridColumn.Stretch,
                        _infoBar
                            .NonClosable()
                            .Error()
                            .Close()),

                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(UUIDInspector.OutputTitle)
                            .ReadOnly())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputChanged(string _)
    {
        if (string.IsNullOrWhiteSpace(_inputText.Text))
        {
            _outputText.Text(string.Empty);
            _infoBar.Close();
            return;
        }

        if (UuidInspectorHelper.TryInspect(_inputText.Text, out string report, out string errorMessage))
        {
            _outputText.Text(report);
            _infoBar.Close();
        }
        else
        {
            _outputText.Text(string.Empty);
            _infoBar.Title(UUIDInspector.InvalidUuidTitle);
            _infoBar.Description(errorMessage);
            _infoBar.Open();
        }
    }
}
