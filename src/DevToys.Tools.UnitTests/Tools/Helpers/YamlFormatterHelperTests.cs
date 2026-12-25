using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class YamlFormatterHelperTests
{
    [Fact]
    public void FormatsMessyMappingWithTwoSpaces()
    {
        bool succeeded = YamlFormatterHelper.TryFormat(
            Lines(
                "a:    1",
                "b:",
                "      - x",
                "      -   y",
                "c: {d: e}"),
            Indentation.TwoSpaces,
            out string formatted,
            out string errorMessage,
            out int errorLine,
            out int errorColumn);

        succeeded.Should().BeTrue();
        errorMessage.Should().BeEmpty();
        errorLine.Should().Be(0);
        errorColumn.Should().Be(0);
        formatted.Should().Be(Lines(
            "a: 1",
            "b:",
            "  - x",
            "  - y",
            "c: {d: e}"));
    }

    [Fact]
    public void FormatsMessyMappingWithFourSpaces()
    {
        bool succeeded = YamlFormatterHelper.TryFormat(
            Lines(
                "a:    1",
                "b:",
                "      - x",
                "      -   y",
                "c: {d: e}"),
            Indentation.FourSpaces,
            out string formatted,
            out string errorMessage,
            out _,
            out _);

        succeeded.Should().BeTrue();
        errorMessage.Should().BeEmpty();
        formatted.Should().Be(Lines(
            "a: 1",
            "b:",
            "    - x",
            "    - y",
            "c: {d: e}"));
    }

    [Fact]
    public void FormatsSequenceOfMappings()
    {
        string input = Lines(
            "name:   demo",
            "servers:",
            "    - host:   a.local",
            "      port: 80",
            "    - host: b.local",
            "      port: 443");

        YamlFormatterHelper.TryFormat(input, Indentation.TwoSpaces, out string twoSpaces, out _, out _, out _);
        twoSpaces.Should().Be(Lines(
            "name: demo",
            "servers:",
            "  - host: a.local",
            "    port: 80",
            "  - host: b.local",
            "    port: 443"));

        YamlFormatterHelper.TryFormat(input, Indentation.FourSpaces, out string fourSpaces, out _, out _, out _);
        fourSpaces.Should().Be(Lines(
            "name: demo",
            "servers:",
            "    -   host: a.local",
            "        port: 80",
            "    -   host: b.local",
            "        port: 443"));
    }

    [Fact]
    public void NormalizesBlockSequenceIndentation()
    {
        YamlFormatterHelper.TryFormat(
            Lines(
                "top:",
                "- a",
                "- b"),
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "top:",
            "  - a",
            "  - b"));
    }

    [Fact]
    public void RemovesCommentsAndBlankLines()
    {
        YamlFormatterHelper.TryFormat(
            Lines(
                "# leading comment",
                "a: 1",
                "",
                "",
                "  # indented comment",
                "b: 2 # trailing comment"),
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "a: 1",
            "b: 2"));
    }

    [Fact]
    public void PreservesScalarStylesAndValues()
    {
        YamlFormatterHelper.TryFormat(
            Lines(
                "single: 'single'",
                "double: \"double\"",
                "block: |",
                "    line1",
                "    line2",
                "number: 1.50",
                "flag: true",
                "nothing: null"),
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "single: 'single'",
            "double: \"double\"",
            "block: |",
            "  line1",
            "  line2",
            "number: 1.50",
            "flag: true",
            "nothing: null"));
    }

    [Fact]
    public void PreservesAnchorsAliasesAndMergeKeys()
    {
        YamlFormatterHelper.TryFormat(
            Lines(
                "anchors:",
                "  base: &base",
                "     x: 1",
                "  derived:",
                "     <<: *base",
                "     y: 2"),
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "anchors:",
            "  base: &base",
            "    x: 1",
            "  derived:",
            "    <<: *base",
            "    y: 2"));
    }

    [Fact]
    public void HandlesMultipleDocuments()
    {
        YamlFormatterHelper.TryFormat(
            Lines(
                "---",
                "a: 1",
                "---",
                "b: 2"),
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "a: 1",
            "---",
            "b: 2"));
    }

    [Fact]
    public void HandlesCrlfInput()
    {
        YamlFormatterHelper.TryFormat(
            "a:    1\r\nb:\r\n   - x\r\n",
            Indentation.TwoSpaces,
            out string formatted,
            out _,
            out _,
            out _);

        formatted.Should().Be(Lines(
            "a: 1",
            "b:",
            "  - x"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\n")]
    [InlineData("\r\n")]
    public void ReturnsEmptyForBlankInput(string input)
    {
        bool succeeded = YamlFormatterHelper.TryFormat(input, Indentation.TwoSpaces, out string formatted, out string errorMessage, out int errorLine, out int errorColumn);

        succeeded.Should().BeTrue();
        formatted.Should().BeEmpty();
        errorMessage.Should().BeEmpty();
        errorLine.Should().Be(0);
        errorColumn.Should().Be(0);
    }

    [Fact]
    public void ReturnsEmptyForCommentOnlyDocument()
    {
        bool succeeded = YamlFormatterHelper.TryFormat("# comment only", Indentation.TwoSpaces, out string formatted, out string errorMessage, out _, out _);

        succeeded.Should().BeTrue();
        formatted.Should().BeEmpty();
        errorMessage.Should().BeEmpty();
    }

    [Fact]
    public void ReportsLocationForInvalidIndentation()
    {
        bool succeeded = YamlFormatterHelper.TryFormat("a: 1\n b: 2", Indentation.TwoSpaces, out string formatted, out string errorMessage, out int errorLine, out int errorColumn);

        succeeded.Should().BeFalse();
        formatted.Should().BeEmpty();
        errorMessage.Should().Contain("invalid mapping");
        errorLine.Should().Be(2);
        errorColumn.Should().Be(3);
    }

    [Fact]
    public void ReportsLocationForUnterminatedQuotedScalar()
    {
        bool succeeded = YamlFormatterHelper.TryFormat("foo: \"unterminated", Indentation.TwoSpaces, out string formatted, out string errorMessage, out int errorLine, out int errorColumn);

        succeeded.Should().BeFalse();
        formatted.Should().BeEmpty();
        errorMessage.Should().Contain("unexpected end of stream");
        errorLine.Should().Be(1);
        errorColumn.Should().Be(6);
    }

    [Fact]
    public void ReportsDuplicateKeys()
    {
        bool succeeded = YamlFormatterHelper.TryFormat("a: 1\na: 2", Indentation.TwoSpaces, out string formatted, out string errorMessage, out int errorLine, out int errorColumn);

        succeeded.Should().BeFalse();
        formatted.Should().BeEmpty();
        errorMessage.Should().Contain("Duplicate key");
        errorLine.Should().Be(2);
        errorColumn.Should().Be(1);
    }

    [Fact]
    public void ReportsFailureWithoutDetailsForPlainScannerError()
    {
        bool succeeded = YamlFormatterHelper.TryFormat("a: [1, 2\nb: c", Indentation.TwoSpaces, out string formatted, out string errorMessage, out int errorLine, out int errorColumn);

        succeeded.Should().BeFalse();
        formatted.Should().BeEmpty();
        errorMessage.Should().BeEmpty();
        errorLine.Should().Be(0);
        errorColumn.Should().Be(0);
    }

    [Fact]
    public void FormattingIsIdempotent()
    {
        const string Input = "a:    1\nb:\n      - x\n      - y\nc: {d: e}\n";

        YamlFormatterHelper.TryFormat(Input, Indentation.TwoSpaces, out string first, out _, out _, out _);
        YamlFormatterHelper.TryFormat(first, Indentation.TwoSpaces, out string second, out _, out _, out _);

        first.Should().NotBeEmpty();
        second.Should().Be(first);
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}
