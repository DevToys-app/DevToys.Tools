using System.Text;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class UnifiedDiffHelperTests
{
    private static string Lines(params string[] lines)
        => string.Join("\n", lines) + "\n";

    [Fact]
    public void CreatePatch_IdenticalTexts_ReturnsEmptyString()
    {
        UnifiedDiffHelper.CreatePatch("one\ntwo\n", "one\ntwo\n").Should().BeEmpty();
    }

    [Fact]
    public void CreatePatch_BothTextsEmpty_ReturnsEmptyString()
    {
        UnifiedDiffHelper.CreatePatch(string.Empty, string.Empty).Should().BeEmpty();
    }

    [Fact]
    public void CreatePatch_NullTextsAreTreatedAsEmpty()
    {
        UnifiedDiffHelper.CreatePatch(null, null).Should().BeEmpty();

        UnifiedDiffHelper.CreatePatch(null, "a\n").Should().Be(Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -0,0 +1 @@",
            "+a"));
    }

    [Fact]
    public void CreatePatch_SingleLineChanged()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,3 +1,3 @@",
            " one",
            "-two",
            "+TWO",
            " three");

        UnifiedDiffHelper.CreatePatch("one\ntwo\nthree\n", "one\nTWO\nthree\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_LineAddedAtStart()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,3 @@",
            "+zero",
            " one",
            " two");

        UnifiedDiffHelper.CreatePatch("one\ntwo\n", "zero\none\ntwo\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_LineAddedAtEnd()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,3 @@",
            " one",
            " two",
            "+three");

        UnifiedDiffHelper.CreatePatch("one\ntwo\n", "one\ntwo\nthree\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_LineRemoved()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,3 +1,2 @@",
            " one",
            "-two",
            " three");

        UnifiedDiffHelper.CreatePatch("one\ntwo\nthree\n", "one\nthree\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_FirstLineRemoved()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,4 +1,3 @@",
            "-a",
            " b",
            " c",
            " d");

        UnifiedDiffHelper.CreatePatch("a\nb\nc\nd\ne\n", "b\nc\nd\ne\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_LastLineRemoved()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -2,4 +2,3 @@",
            " b",
            " c",
            " d",
            "-e");

        UnifiedDiffHelper.CreatePatch("a\nb\nc\nd\ne\n", "a\nb\nc\nd\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_AllLinesRemoved()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +0,0 @@",
            "-one",
            "-two");

        UnifiedDiffHelper.CreatePatch("one\ntwo\n", string.Empty).Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_AllLinesAdded()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -0,0 +1,2 @@",
            "+one",
            "+two");

        UnifiedDiffHelper.CreatePatch(string.Empty, "one\ntwo\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_TwoHunksWhenChangesAreFarApart()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,5 +1,5 @@",
            " l1",
            "-l2",
            "+X2",
            " l3",
            " l4",
            " l5",
            "@@ -7,5 +7,5 @@",
            " l7",
            " l8",
            " l9",
            "-l10",
            "+X10",
            " l11");

        UnifiedDiffHelper.CreatePatch(
                "l1\nl2\nl3\nl4\nl5\nl6\nl7\nl8\nl9\nl10\nl11\n",
                "l1\nX2\nl3\nl4\nl5\nl6\nl7\nl8\nl9\nX10\nl11\n")
            .Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_ChangesSeparatedBySixLinesAreMergedInOneHunk()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,10 +1,10 @@",
            " l1",
            "-l2",
            "+X2",
            " l3",
            " l4",
            " l5",
            " l6",
            " l7",
            " l8",
            "-l9",
            "+X9",
            " l10");

        UnifiedDiffHelper.CreatePatch(
                "l1\nl2\nl3\nl4\nl5\nl6\nl7\nl8\nl9\nl10\n",
                "l1\nX2\nl3\nl4\nl5\nl6\nl7\nl8\nX9\nl10\n")
            .Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_MissingNewLineAtEndOfOriginal()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,2 @@",
            " one",
            "-two",
            "\\ No newline at end of file",
            "+two");

        UnifiedDiffHelper.CreatePatch("one\ntwo", "one\ntwo\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_MissingNewLineAtEndOfModified()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,2 @@",
            " one",
            "-two",
            "+two",
            "\\ No newline at end of file");

        UnifiedDiffHelper.CreatePatch("one\ntwo\n", "one\ntwo").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_MissingNewLineInBothTexts()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,2 @@",
            " one",
            "-two",
            "\\ No newline at end of file",
            "+TWO",
            "\\ No newline at end of file");

        UnifiedDiffHelper.CreatePatch("one\ntwo", "one\nTWO").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_OnlyTrailingNewLineAdded()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1 +1 @@",
            "-b",
            "\\ No newline at end of file",
            "+b");

        UnifiedDiffHelper.CreatePatch("b", "b\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_CrlfLinesArePreserved()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,2 +1,2 @@",
            " one\r",
            "-two\r",
            "+TWO\r");

        UnifiedDiffHelper.CreatePatch("one\r\ntwo\r\n", "one\r\nTWO\r\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_BlankLines()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,3 +1,3 @@",
            " a",
            " ",
            "-b",
            "+c");

        UnifiedDiffHelper.CreatePatch("a\n\nb\n", "a\n\nc\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_InsertedBlankLine()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1 +1,2 @@",
            " ",
            "+");

        UnifiedDiffHelper.CreatePatch("\n", "\n\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_ContextLastLineWithoutNewLine()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,5 +1,5 @@",
            " l1",
            "-l2",
            "+X2",
            " l3",
            " l4",
            " l5",
            "\\ No newline at end of file");

        UnifiedDiffHelper.CreatePatch("l1\nl2\nl3\nl4\nl5", "l1\nX2\nl3\nl4\nl5").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_PrependLineToUnterminatedText()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1 +1,2 @@",
            "-b",
            "\\ No newline at end of file",
            "+a",
            "+b");

        UnifiedDiffHelper.CreatePatch("b", "a\nb\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_UnterminatedContextChangedEarlier()
    {
        string expected = Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,6 +1,6 @@",
            " l1",
            "-l2",
            "+X2",
            " l3",
            " l4",
            " l5",
            "-l6",
            "\\ No newline at end of file",
            "+l6");

        UnifiedDiffHelper.CreatePatch("l1\nl2\nl3\nl4\nl5\nl6", "l1\nX2\nl3\nl4\nl5\nl6\n").Should().Be(expected);
    }

    [Fact]
    public void CreatePatch_LargeUnrelatedTexts_FallsBackToSingleReplacementBlock()
    {
        var original = new StringBuilder();
        var modified = new StringBuilder();
        for (int i = 0; i < 1100; i++)
        {
            original.Append("old ").Append(i).Append('\n');
            modified.Append("new ").Append(i).Append('\n');
        }

        string patch = UnifiedDiffHelper.CreatePatch(original.ToString(), modified.ToString());

        patch.Should().StartWith(Lines(
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,1100 +1,1100 @@",
            "-old 0",
            "-old 1"));
        patch.Should().Contain("\n+new 0\n+new 1\n");
        patch.Should().EndWith("+new 1099\n");
    }
}
