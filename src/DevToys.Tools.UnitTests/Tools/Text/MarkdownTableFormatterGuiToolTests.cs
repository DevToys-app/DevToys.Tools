using DevToys.Tools.Tools.Text.MarkdownTableFormatter;

namespace DevToys.Tools.UnitTests.Tools.Text;

public sealed class MarkdownTableFormatterGuiToolTests : TestBase
{
    private readonly MarkdownTableFormatterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public MarkdownTableFormatterGuiToolTests()
    {
        _tool = new MarkdownTableFormatterGuiTool();

        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("markdown-table-formatter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("markdown-table-formatter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("markdown-table-formatter-info-bar");
    }

    [Fact]
    public void FormatsTable()
    {
        _inputText.Text("Col1|Col2\n-|-\n1|2");

        _outputText.Text.Should().Be("| Col1 | Col2 |\n|------|------|\n| 1    | 2    |".Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void FormatsAlignmentAndSurroundingText()
    {
        _inputText.Text("# Title\n\n| Left | Right |\n| :--- | ---: |\n| a | bb |\n\nEnd");

        _outputText.Text.Should().Be(
            ("# Title\n\n"
                + "| Left | Right |\n"
                + "|:-----|------:|\n"
                + "| a    |    bb |\n\n"
                + "End").Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void FormatsMultipleTables()
    {
        _inputText.Text("A|B\n-|-\nlongvalue|2\n\nX|Y\n-|-\n1|22");

        _outputText.Text.Should().Be(
            ("| A         | B |\n"
                + "|-----------|---|\n"
                + "| longvalue | 2 |\n\n"
                + "| X | Y  |\n"
                + "|---|----|\n"
                + "| 1 | 22 |").Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void CodeFenceOnlyShowsError()
    {
        _inputText.Text("```\na|b\n-|-\n1|2\n```");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be(MarkdownTableFormatter.InvalidInputTitle);
        _infoBar.Description.Should().Be(MarkdownTableFormatter.NoTableMessage);
    }

    [Fact]
    public void NoTableShowsError()
    {
        _inputText.Text("hello world");

        _outputText.Text.Should().BeEmpty();
        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be(MarkdownTableFormatter.InvalidInputTitle);
        _infoBar.Description.Should().Be(MarkdownTableFormatter.NoTableMessage);
    }

    [Fact]
    public void FixingInputClosesTheError()
    {
        _inputText.Text("a|b\nc|d");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("A|B\n-|-\n1|2");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be("| A | B |\n|---|---|\n| 1 | 2 |".Replace("\n", Environment.NewLine));
    }

    [Fact]
    public void ClearingInputClosesInfoBarAndClearsOutput()
    {
        _inputText.Text("A|B\n-|-\n1|2");
        _inputText.Text("   ");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void ClearingInputAfterErrorClosesInfoBar()
    {
        _inputText.Text("hello");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void AlreadyFormattedTableIsStable()
    {
        const string table = "| A   | B |\n|-----|---|\n| a\\\\ | b |";

        _inputText.Text(table);

        _outputText.Text.Should().Be(table.Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void EscapedPipeIsPreserved()
    {
        _inputText.Text("| Name | Note |\n| --- | --- |\n| a | x \\| y |");

        _outputText.Text.Should().Be(
            ("| Name | Note   |\n"
                + "|------|--------|\n"
                + "| a    | x \\| y |").Replace("\n", Environment.NewLine));
        _infoBar.IsOpened.Should().BeFalse();
    }
}
