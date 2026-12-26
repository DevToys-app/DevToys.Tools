using DevToys.Tools.Tools.Testers.RegExTester;

namespace DevToys.Tools.UnitTests.Tools.Testers.RegExTester;

public sealed class RegExTesterGuiToolTests : TestBase
{
    private readonly RegExTesterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _regexInput;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUISingleLineTextInput _replacementInput;
    private readonly IUIMultiLineTextInput _replacedText;
    private readonly IUIDataGrid _matchesDataGrid;
    private readonly IUISelectDropDownList _modeDropDownList;

    public RegExTesterGuiToolTests()
    {
        var settingsProvider = new MockISettingsProvider();
        _tool = new RegExTesterGuiTool(settingsProvider);
        _toolView = _tool.View;

        _regexInput = (IUISingleLineTextInput)_toolView.GetChildElementById("regex-tester-regular-expression-input");
        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("regex-tester-text-input");
        _replacementInput = (IUISingleLineTextInput)_toolView.GetChildElementById("regex-tester-replacement-input");
        _replacedText = (IUIMultiLineTextInput)_toolView.GetChildElementById("regex-tester-replace-result");
        _matchesDataGrid = (IUIDataGrid)_toolView.GetChildElementById("regex-tester-match-information-data-grid");
        _modeDropDownList = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("regex-tester-mode-setting")).InteractiveElement;
    }

    [Fact]
    public void DefaultModeIsMatchList()
    {
        _modeDropDownList.SelectedItem.Should().NotBeNull();
        _modeDropDownList.SelectedItem!.Text.Should().Be("Match list");
        _replacementInput.IsVisible.Should().BeFalse();
        _replacedText.IsVisible.Should().BeFalse();
        _matchesDataGrid.IsVisible.Should().BeTrue();
    }

    [Fact]
    public async Task SelectingReplaceModeShowsReplacementUiAndHidesMatchGrid()
    {
        _modeDropDownList.Select(1);

        _replacementInput.IsVisible.Should().BeTrue();
        _replacedText.IsVisible.Should().BeTrue();
        _matchesDataGrid.IsVisible.Should().BeFalse();
        await _tool.WorkTask;

        _modeDropDownList.Select(0);

        _replacementInput.IsVisible.Should().BeFalse();
        _replacedText.IsVisible.Should().BeFalse();
        _matchesDataGrid.IsVisible.Should().BeTrue();
        await _tool.WorkTask;
    }

    [Fact]
    public async Task IssueExampleReplacesFirstCharacterOfEveryWord()
    {
        _modeDropDownList.Select(1);
        _regexInput.Text(@"\b\w");
        _inputText.Text("The quick brown fox jumps over the lazy dog");
        _replacementInput.Text("<<$&>>");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("<<T>>he <<q>>uick <<b>>rown <<f>>ox <<j>>umps <<o>>ver <<t>>he <<l>>azy <<d>>og");
    }

    [Fact]
    public async Task NumberedAndNamedSubstitutionTokensAreReplaced()
    {
        _modeDropDownList.Select(1);
        _regexInput.Text(@"(?<user>\w+)@(?<host>\w+)");
        _inputText.Text("alice@example bob@test");
        _replacementInput.Text(@"${host}/${user} ($2.$1)");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("example/alice (example.alice) test/bob (test.bob)");
    }

    [Fact]
    public async Task EscapedNewlineAndTabCharactersAreSupported()
    {
        _modeDropDownList.Select(1);
        _regexInput.Text(",");
        _inputText.Text("a,b,c");
        _replacementInput.Text(@"\n");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("a\nb\nc");

        _replacementInput.Text(@"[\t]");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("a[\t]b[\t]c");

        _replacementInput.Text(@"[\u0009]");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("a[\t]b[\t]c");
    }

    [Fact]
    public async Task UpdatingInputTextUpdatesReplacedText()
    {
        _modeDropDownList.Select(1);
        _regexInput.Text("o");
        _inputText.Text("foo bar");
        _replacementInput.Text("0");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("f00 bar");

        _inputText.Text("hello world");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("hell0 w0rld");
    }

    [Fact]
    public async Task RegexOptionsAreAppliedWhenReplacing()
    {
        var ignoreCaseSwitch = (IUISwitch)((IUISetting)_toolView.GetChildElementById("regex-tester-ignore-case-setting")).InteractiveElement;
        ignoreCaseSwitch.On();
        _modeDropDownList.Select(1);
        _regexInput.Text("foo");
        _inputText.Text("FOO foo");
        _replacementInput.Text("x");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("x x");
    }

    [Fact]
    public async Task AllMatchesOffReplacesOnlyTheFirstMatch()
    {
        var allMatchesSwitch = (IUISwitch)((IUISetting)_toolView.GetChildElementById("regex-tester-all-matches-setting")).InteractiveElement;
        allMatchesSwitch.Off();
        _modeDropDownList.Select(1);
        _regexInput.Text(@"\d");
        _inputText.Text("1 2 3");
        _replacementInput.Text("#");
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("# 2 3");
    }

    [Fact]
    public async Task EmptyReplacementRemovesMatchedText()
    {
        _modeDropDownList.Select(1);
        _regexInput.Text(@"\s+");
        _inputText.Text("a  b\tc");
        _replacementInput.Text(string.Empty);
        await _tool.WorkTask;

        _replacedText.Text.Should().Be("abc");
    }
}
