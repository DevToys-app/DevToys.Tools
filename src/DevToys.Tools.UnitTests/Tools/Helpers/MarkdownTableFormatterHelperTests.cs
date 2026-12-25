using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class MarkdownTableFormatterHelperTests
{
    [Fact]
    public void IssueExampleIsFormatted()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "Col1|Col2|Col3\n-|-|-\nabc | def abc | ghi def\njkl | mno | pqr",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| Col1 | Col2    | Col3    |\n"
            + "|------|---------|---------|\n"
            + "| abc  | def abc | ghi def |\n"
            + "| jkl  | mno     | pqr     |");
    }

    [Fact]
    public void AlignmentIsPreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| Left | Center | Right |\n| :--- | :---: | ---: |\n| a | b | c |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| Left | Center | Right |\n"
            + "|:-----|:------:|------:|\n"
            + "| a    |   b    |     c |");
    }

    [Fact]
    public void ShortColumnsGetMinimumWidth()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "a|b\n-|-\n1|2",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| a | b |\n|---|---|\n| 1 | 2 |");
    }

    [Fact]
    public void AlreadyFormattedTableIsUnchanged()
    {
        const string table =
            "| Col1 | Col2    | Col3    |\n"
            + "|------|---------|---------|\n"
            + "| abc  | def abc | ghi def |\n"
            + "| jkl  | mno     | pqr     |";

        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(table, out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(table);
    }

    [Fact]
    public void RowsWithFewerCellsArePadded()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| A | B | C |\n| --- | --- | --- |\n| 1 |\n| 2 | 3 |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A | B | C |\n"
            + "|---|---|---|\n"
            + "| 1 |   |   |\n"
            + "| 2 | 3 |   |");
    }

    [Fact]
    public void RowsWithExtraCellsExtendTheTable()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| A | B |\n| --- | --- |\n| 1 | 2 | 3 |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A | B |   |\n"
            + "|---|---|---|\n"
            + "| 1 | 2 | 3 |");
    }

    [Fact]
    public void EscapedPipeStaysInsideCell()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| Name | Note |\n| --- | --- |\n| a | x \\| y |\n| b | z |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| Name | Note   |\n"
            + "|------|--------|\n"
            + "| a    | x \\| y |\n"
            + "| b    | z      |");
    }

    [Fact]
    public void EscapedTrailingPipeIsNotTreatedAsDelimiter()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| A |\n| --- |\n| a \\|\n| b |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A    |\n"
            + "|------|\n"
            + "| a \\| |\n"
            + "| b    |");
    }

    [Fact]
    public void EscapedBackslashBeforePipeStillSplitsCells()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| A | B |\n| --- | --- |\n| a\\\\ | b |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A   | B |\n"
            + "|-----|---|\n"
            + "| a\\\\ | b |");
    }

    [Fact]
    public void TableInsideCodeFenceIsNotFormatted()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "```\na|b\n-|-\n1|2\n```\n\nA|B\n-|-\n1|2",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "```\na|b\n-|-\n1|2\n```\n\n"
            + "| A | B |\n"
            + "|---|---|\n"
            + "| 1 | 2 |");
    }

    [Fact]
    public void TildeCodeFenceIsNotFormatted()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "~~~\na|b\n-|-\n1|2\n~~~",
            out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void TextAroundTableIsPreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "# Title\n\nCol1|Col2\n-|-\n1|2\n\nFooter text",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "# Title\n\n"
            + "| Col1 | Col2 |\n"
            + "|------|------|\n"
            + "| 1    | 2    |\n\n"
            + "Footer text");
    }

    [Fact]
    public void TrailingWhitespaceOutsideTableIsPreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "text  \nA|B\n-|-\n1|2",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("text  \n| A | B |\n|---|---|\n| 1 | 2 |");
    }

    [Fact]
    public void MultipleTablesAreFormattedIndependently()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\n-|-\nlongvalue|2\n\ntext\n\nX|Y\n-|-\n1|22",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A         | B |\n"
            + "|-----------|---|\n"
            + "| longvalue | 2 |\n\n"
            + "text\n\n"
            + "| X | Y  |\n"
            + "|---|----|\n"
            + "| 1 | 22 |");
    }

    [Fact]
    public void CrLfLineEndingsArePreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\r\n-|-\r\n1|2",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A | B |\r\n|---|---|\r\n| 1 | 2 |");
    }

    [Fact]
    public void CellsAreTrimmed()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "|  A  |  B  |\n| --- | --- |\n|  1  |  2  |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A | B |\n|---|---|\n| 1 | 2 |");
    }

    [Fact]
    public void InternalWhitespaceInsideCellIsPreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\n-|-\nfoo   bar|2",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be(
            "| A         | B |\n"
            + "|-----------|---|\n"
            + "| foo   bar | 2 |");
    }

    [Fact]
    public void BlankLineEndsTheTable()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\n-|-\n1|2\n\nC|D",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A | B |\n|---|---|\n| 1 | 2 |\n\nC|D");
    }

    [Fact]
    public void SingleColumnTableIsFormatted()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| A |\n| --- |\n| hello |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A     |\n|-------|\n| hello |");
    }

    [Fact]
    public void HeaderAndDelimiterOnlyTableIsFormatted()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\n-|-\n",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A | B |\n|---|---|\n");
    }

    [Fact]
    public void CenterAlignmentPadsBothSides()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| H |\n| :-: |\n| abcd |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("|  H   |\n|:----:|\n| abcd |");
    }

    [Fact]
    public void EmptyBodyCellsArePreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "A|B\n-|-\n|",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("| A | B |\n|---|---|\n|   |   |");
    }

    [Fact]
    public void EmptyHeaderCellIsPreserved()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(
            "| | B |\n| --- | --- |\n| 1 | 2 |",
            out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().Be("|   | B |\n|---|---|\n| 1 | 2 |");
    }

    [Fact]
    public void PlainTextReturnsNoTableFound()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("hello world", out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void PipesWithoutDelimiterRowReturnNoTableFound()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("a|b\nc|d", out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void DelimiterColumnCountMismatchReturnsNoTableFound()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("A|B|C\n-|-\n1|2|3", out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void DelimiterWithInvalidCharactersReturnsNoTableFound()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("A|B\n-|x\n1|2", out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void DelimiterWithColonOnlyReturnsNoTableFound()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("A|B\n:|-\n1|2", out string output);

        error.Should().Be(MarkdownTableError.NoTableFound);
        output.Should().BeEmpty();
    }

    [Fact]
    public void EmptyInputReturnsEmptyInput()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(string.Empty, out string output);

        error.Should().Be(MarkdownTableError.EmptyInput);
        output.Should().BeEmpty();
    }

    [Fact]
    public void NullInputReturnsEmptyInput()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat(null, out string output);

        error.Should().Be(MarkdownTableError.EmptyInput);
        output.Should().BeEmpty();
    }

    [Fact]
    public void WhitespaceOnlyInputReturnsEmptyInput()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("  \n\t ", out string output);

        error.Should().Be(MarkdownTableError.EmptyInput);
        output.Should().BeEmpty();
    }

    [Fact]
    public void MissingTrailingNewlineIsNotAdded()
    {
        MarkdownTableError error = MarkdownTableFormatterHelper.TryFormat("A|B\n-|-\n1|2", out string output);

        error.Should().Be(MarkdownTableError.None);
        output.Should().EndWith("| 1 | 2 |");
        output.Should().NotEndWith("\n");
    }
}
