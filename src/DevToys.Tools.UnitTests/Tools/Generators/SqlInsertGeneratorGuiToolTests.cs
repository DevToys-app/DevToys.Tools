using DevToys.Tools.Tools.Generators.SqlInsert;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public sealed class SqlInsertGeneratorGuiToolTests : TestBase
{
    private readonly SqlInsertGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _tableText;
    private readonly IUISingleLineTextInput _columnsText;
    private readonly IUISingleLineTextInput _maxRowsText;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public SqlInsertGeneratorGuiToolTests()
    {
        _tool = new SqlInsertGeneratorGuiTool(new MockISettingsProvider());

        _toolView = _tool.View;

        _tableText = (IUISingleLineTextInput)_toolView.GetChildElementById("sql-insert-table-input");
        _columnsText = (IUISingleLineTextInput)_toolView.GetChildElementById("sql-insert-columns-input");
        _maxRowsText = (IUISingleLineTextInput)_toolView.GetChildElementById("sql-insert-max-rows-input");
        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("sql-insert-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("sql-insert-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("sql-insert-info-bar");
    }

    private IUISelectDropDownList DelimiterOptions
        => (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("sql-insert-delimiter-setting")).InteractiveElement;

    private IUISelectDropDownList ModeOptions
        => (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("sql-insert-mode-setting")).InteractiveElement;

    [Fact]
    public void GenerateSingleStatement()
    {
        _tableText.Text("users");
        _columnsText.Text("id, name");
        _inputText.Text("1,Alice\n2,Bob");

        _outputText.Text.Should().Be("INSERT INTO users (id, name) VALUES\n('1', 'Alice'),\n('2', 'Bob');".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SwitchModeToOnePerRow()
    {
        _tableText.Text("users");
        _inputText.Text("1,Alice\n2,Bob");

        ModeOptions.Select(1);

        _outputText.Text.Should().Be("INSERT INTO users VALUES ('1', 'Alice');\nINSERT INTO users VALUES ('2', 'Bob');".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void SwitchDelimiterToTab()
    {
        _tableText.Text("users");
        _inputText.Text("1\tAlice\n2\tBob");

        DelimiterOptions.Select(2);

        _outputText.Text.Should().Be("INSERT INTO users VALUES\n('1', 'Alice'),\n('2', 'Bob');".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ChunkSizeSplitsStatements()
    {
        _tableText.Text("t");
        _maxRowsText.Text("2");
        _inputText.Text("1\n2\n3");

        _outputText.Text.Should().Be("INSERT INTO t VALUES\n('1'),\n('2');\nINSERT INTO t VALUES\n('3');".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void MissingTableNameShowsError()
    {
        _inputText.Text("1,Alice");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be(SqlInsertGenerator.InvalidInputTitle);
        _infoBar.Description.Should().Be(SqlInsertGenerator.MissingTableNameMessage);
    }

    [Fact]
    public void MissingInputShowsError()
    {
        _tableText.Text("users");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Description.Should().Be(SqlInsertGenerator.MissingInputMessage);
    }

    [Fact]
    public void InconsistentColumnCountShowsError()
    {
        _tableText.Text("users");
        _inputText.Text("1,Alice\n2");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(SqlInsertGenerator.InconsistentColumnCountMessage);
    }

    [Fact]
    public void ColumnsMismatchShowsError()
    {
        _tableText.Text("users");
        _columnsText.Text("id");
        _inputText.Text("1,Alice");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(SqlInsertGenerator.ColumnCountMismatchMessage);
    }

    [Fact]
    public void InvalidMaxRowsShowsError()
    {
        _tableText.Text("users");
        _maxRowsText.Text("abc");
        _inputText.Text("1,Alice");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Description.Should().Be(SqlInsertGenerator.InvalidMaxRowsMessage);
    }

    [Fact]
    public void FixingErrorClearsInfoBar()
    {
        _tableText.Text("users");
        _columnsText.Text("id");
        _inputText.Text("1,Alice");
        _infoBar.IsOpened.Should().BeTrue();

        _columnsText.Text("id, name");

        _outputText.Text.Should().Be("INSERT INTO users (id, name) VALUES\n('1', 'Alice');".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ClearingAllInputsClosesInfoBarAndClearsOutput()
    {
        _tableText.Text("users");
        _inputText.Text("1,Alice");
        _infoBar.IsOpened.Should().BeFalse();

        _tableText.Text(string.Empty);
        _inputText.Text(string.Empty);

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeFalse();
    }
}
