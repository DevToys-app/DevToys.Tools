using DevToys.Tools.Helpers;

namespace DevToys.Tools.Tools.Generators.Chmod;

[Export(typeof(IGuiTool))]
[Name("ChmodCalculator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uE790',
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Generators.Chmod.ChmodCalculator",
    ShortDisplayTitleResourceName = nameof(ChmodCalculator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(ChmodCalculator.LongDisplayTitle),
    DescriptionResourceName = nameof(ChmodCalculator.Description),
    AccessibleNameResourceName = nameof(ChmodCalculator.AccessibleName),
    SearchKeywordsResourceName = nameof(ChmodCalculator.SearchKeywords))]
internal sealed class ChmodCalculatorGuiTool : IGuiTool
{
    // rw- for the owner.
    private const int DefaultOwnerDigit = 6;

    // r-- for the group.
    private const int DefaultGroupDigit = 4;

    // r-- for others.
    private const int DefaultOtherDigit = 4;

    private enum GridColumn
    {
        Content
    }

    private enum GridRow
    {
        Mode,
        Permissions,
        Result
    }

    private enum PermissionColumn
    {
        Label,
        Owner,
        Group,
        Others
    }

    private enum PermissionRow
    {
        Header,
        Read,
        Write,
        Execute
    }

    private readonly IUISwitch _ownerReadSwitch = Switch("chmod-owner-read-switch");
    private readonly IUISwitch _ownerWriteSwitch = Switch("chmod-owner-write-switch");
    private readonly IUISwitch _ownerExecuteSwitch = Switch("chmod-owner-execute-switch");
    private readonly IUISwitch _groupReadSwitch = Switch("chmod-group-read-switch");
    private readonly IUISwitch _groupWriteSwitch = Switch("chmod-group-write-switch");
    private readonly IUISwitch _groupExecuteSwitch = Switch("chmod-group-execute-switch");
    private readonly IUISwitch _otherReadSwitch = Switch("chmod-other-read-switch");
    private readonly IUISwitch _otherWriteSwitch = Switch("chmod-other-write-switch");
    private readonly IUISwitch _otherExecuteSwitch = Switch("chmod-other-execute-switch");
    private readonly IUISingleLineTextInput _modeInput = SingleLineTextInput("chmod-mode-input");
    private readonly IUIInfoBar _invalidModeInfoBar = InfoBar("chmod-invalid-mode-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("chmod-output");

    [ImportingConstructor]
    public ChmodCalculatorGuiTool()
    {
        _ownerReadSwitch.OnToggle(OnPermissionToggled);
        _ownerWriteSwitch.OnToggle(OnPermissionToggled);
        _ownerExecuteSwitch.OnToggle(OnPermissionToggled);
        _groupReadSwitch.OnToggle(OnPermissionToggled);
        _groupWriteSwitch.OnToggle(OnPermissionToggled);
        _groupExecuteSwitch.OnToggle(OnPermissionToggled);
        _otherReadSwitch.OnToggle(OnPermissionToggled);
        _otherWriteSwitch.OnToggle(OnPermissionToggled);
        _otherExecuteSwitch.OnToggle(OnPermissionToggled);

        SetPermissions(DefaultOwnerDigit, DefaultGroupDigit, DefaultOtherDigit);
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Mode, Auto),
                    (GridRow.Permissions, Auto),
                    (GridRow.Result, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Content, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Mode,
                        GridColumn.Content,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                _modeInput
                                    .Title(ChmodCalculator.ModeInputTitle)
                                    .OnTextChanged(OnModeInputChanged),
                                _invalidModeInfoBar
                                    .NonClosable()
                                    .Title(ChmodCalculator.InvalidModeTitle)
                                    .Error())),
                    Cell(
                        GridRow.Permissions,
                        GridColumn.Content,
                        Grid()
                            .ColumnLargeSpacing()
                            .RowLargeSpacing()
                            .Rows(
                                (PermissionRow.Header, Auto),
                                (PermissionRow.Read, Auto),
                                (PermissionRow.Write, Auto),
                                (PermissionRow.Execute, Auto))
                            .Columns(
                                (PermissionColumn.Label, Auto),
                                (PermissionColumn.Owner, new UIGridLength(1, UIGridUnitType.Fraction)),
                                (PermissionColumn.Group, new UIGridLength(1, UIGridUnitType.Fraction)),
                                (PermissionColumn.Others, new UIGridLength(1, UIGridUnitType.Fraction)))
                            .Cells(
                                Cell(PermissionRow.Header, PermissionColumn.Label, Label().Text(ChmodCalculator.PermissionsLabel)),
                                Cell(PermissionRow.Header, PermissionColumn.Owner, Label().Text(ChmodCalculator.OwnerLabel)),
                                Cell(PermissionRow.Header, PermissionColumn.Group, Label().Text(ChmodCalculator.GroupLabel)),
                                Cell(PermissionRow.Header, PermissionColumn.Others, Label().Text(ChmodCalculator.OthersLabel)),
                                Cell(PermissionRow.Read, PermissionColumn.Label, Label().Text(ChmodCalculator.ReadLabel)),
                                Cell(PermissionRow.Read, PermissionColumn.Owner, _ownerReadSwitch),
                                Cell(PermissionRow.Read, PermissionColumn.Group, _groupReadSwitch),
                                Cell(PermissionRow.Read, PermissionColumn.Others, _otherReadSwitch),
                                Cell(PermissionRow.Write, PermissionColumn.Label, Label().Text(ChmodCalculator.WriteLabel)),
                                Cell(PermissionRow.Write, PermissionColumn.Owner, _ownerWriteSwitch),
                                Cell(PermissionRow.Write, PermissionColumn.Group, _groupWriteSwitch),
                                Cell(PermissionRow.Write, PermissionColumn.Others, _otherWriteSwitch),
                                Cell(PermissionRow.Execute, PermissionColumn.Label, Label().Text(ChmodCalculator.ExecuteLabel)),
                                Cell(PermissionRow.Execute, PermissionColumn.Owner, _ownerExecuteSwitch),
                                Cell(PermissionRow.Execute, PermissionColumn.Group, _groupExecuteSwitch),
                                Cell(PermissionRow.Execute, PermissionColumn.Others, _otherExecuteSwitch))),
                    Cell(
                        GridRow.Result,
                        GridColumn.Content,
                        _outputText
                            .Title(ChmodCalculator.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnPermissionToggled(bool isOn)
    {
        _invalidModeInfoBar.Close();
        UpdateOutput();
    }

    private void OnModeInputChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _invalidModeInfoBar.Close();
            return;
        }

        if (!ChmodHelper.TryParse(value, out int owner, out int group, out int other, out ChmodHelper.ChmodParseError error))
        {
            _invalidModeInfoBar.Description(GetParseErrorMessage(error));
            _invalidModeInfoBar.Open();
            return;
        }

        _invalidModeInfoBar.Close();
        SetPermissions(owner, group, other);
        UpdateOutput();
    }

    private void SetPermissions(int owner, int group, int other)
    {
        SetSwitch(_ownerReadSwitch, ChmodHelper.IsReadSet(owner));
        SetSwitch(_ownerWriteSwitch, ChmodHelper.IsWriteSet(owner));
        SetSwitch(_ownerExecuteSwitch, ChmodHelper.IsExecuteSet(owner));
        SetSwitch(_groupReadSwitch, ChmodHelper.IsReadSet(group));
        SetSwitch(_groupWriteSwitch, ChmodHelper.IsWriteSet(group));
        SetSwitch(_groupExecuteSwitch, ChmodHelper.IsExecuteSet(group));
        SetSwitch(_otherReadSwitch, ChmodHelper.IsReadSet(other));
        SetSwitch(_otherWriteSwitch, ChmodHelper.IsWriteSet(other));
        SetSwitch(_otherExecuteSwitch, ChmodHelper.IsExecuteSet(other));
    }

    private void UpdateOutput()
    {
        int owner = ChmodHelper.GetDigit(_ownerReadSwitch.IsOn, _ownerWriteSwitch.IsOn, _ownerExecuteSwitch.IsOn);
        int group = ChmodHelper.GetDigit(_groupReadSwitch.IsOn, _groupWriteSwitch.IsOn, _groupExecuteSwitch.IsOn);
        int other = ChmodHelper.GetDigit(_otherReadSwitch.IsOn, _otherWriteSwitch.IsOn, _otherExecuteSwitch.IsOn);

        _outputText.Text(
            string.Join(
                Environment.NewLine,
                $"{ChmodCalculator.OctalLabel}: {ChmodHelper.ToOctal(owner, group, other)}",
                $"{ChmodCalculator.SymbolicLabel}: {ChmodHelper.ToSymbolic(owner, group, other)}",
                $"{ChmodCalculator.CommandLabel}: {ChmodHelper.ToCommand(owner, group, other)}"));
    }

    private static void SetSwitch(IUISwitch toggle, bool isOn)
    {
        if (isOn)
        {
            toggle.On();
        }
        else
        {
            toggle.Off();
        }
    }

    private static string GetParseErrorMessage(ChmodHelper.ChmodParseError error)
    {
        return error switch
        {
            ChmodHelper.ChmodParseError.InvalidOctalDigit => ChmodCalculator.InvalidOctalDigitMessage,
            ChmodHelper.ChmodParseError.InvalidFormat => ChmodCalculator.InvalidFormatMessage,
            ChmodHelper.ChmodParseError.InvalidSymbolicFormat => ChmodCalculator.InvalidSymbolicFormatMessage,
            ChmodHelper.ChmodParseError.SpecialBitsNotSupported => ChmodCalculator.SpecialBitsNotSupportedMessage,
            _ => ChmodCalculator.InvalidLengthMessage
        };
    }
}
