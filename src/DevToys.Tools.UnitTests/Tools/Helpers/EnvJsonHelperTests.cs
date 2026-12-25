using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class EnvJsonHelperTests
{
    [Fact]
    public void ConvertIssueExample()
    {
        AssertJson(
            "Usage=Direct\nLimitRequests=25\nConnectionString=whatever",
            "{\n  \"Usage\": \"Direct\",\n  \"LimitRequests\": \"25\",\n  \"ConnectionString\": \"whatever\"\n}");
    }

    [Fact]
    public void ConvertPrintenvOutputWithCrLfAndTrailingNewLine()
    {
        AssertJson(
            "Usage=Direct\r\nLimitRequests=25\r\nConnectionString=whatever\r\n",
            "{\n  \"Usage\": \"Direct\",\n  \"LimitRequests\": \"25\",\n  \"ConnectionString\": \"whatever\"\n}");
    }

    [Fact]
    public void SkipBlankLinesAndComments()
    {
        AssertJson(
            "# Database settings\n\n  Usage=Direct\n   # indented comment\nLimitRequests=25\n",
            "{\n  \"Usage\": \"Direct\",\n  \"LimitRequests\": \"25\"\n}");
    }

    [Fact]
    public void OnlyCommentsProducesEmptyObject()
    {
        AssertJson(
            "# just a comment\n\n# another one",
            "{}");
    }

    [Fact]
    public void StripExportPrefix()
    {
        AssertJson(
            "export FOO=bar\nexport\tBAZ=qux\n  export  SPACED=1\n",
            "{\n  \"FOO\": \"bar\",\n  \"BAZ\": \"qux\",\n  \"SPACED\": \"1\"\n}");
    }

    [Fact]
    public void KeepEqualsSignsInsideValue()
    {
        AssertJson(
            "DATABASE_URL=postgres://user:pass@host/db?ssl=true&x=1\nTOKEN=abc==\n",
            "{\n  \"DATABASE_URL\": \"postgres://user:pass@host/db?ssl=true&x=1\",\n  \"TOKEN\": \"abc==\"\n}");
    }

    [Fact]
    public void ConvertEmptyValue()
    {
        AssertJson(
            "EMPTY=\nSPACES=   \nCOMMENT_ONLY= # note\n",
            "{\n  \"EMPTY\": \"\",\n  \"SPACES\": \"\",\n  \"COMMENT_ONLY\": \"\"\n}");
    }

    [Fact]
    public void ConvertDoubleQuotedValueWithEscapes()
    {
        AssertJson(
            "MESSAGE=\"hello\\nworld\\t\\\"quoted\\\" \\\\ end\"\n",
            "{\n  \"MESSAGE\": \"hello\\nworld\\t\\\"quoted\\\" \\\\ end\"\n}");
    }

    [Fact]
    public void ConvertDoubleQuotedValueWithCarriageReturnAndSingleQuoteEscapes()
    {
        AssertJson(
            "VALUE=\"line1\\rline2\\'x\"\n",
            "{\n  \"VALUE\": \"line1\\rline2'x\"\n}");
    }

    [Fact]
    public void KeepUnknownEscapeSequencesInDoubleQuotedValue()
    {
        AssertJson(
            "WINDOWS_PATH=\"C:\\data\\settings\"\n",
            "{\n  \"WINDOWS_PATH\": \"C:\\\\data\\\\settings\"\n}");
    }

    [Fact]
    public void StopDoubleQuotedValueAtClosingQuoteAndIgnoreTrailingComment()
    {
        AssertJson(
            "FOO=\"bar # not a comment\" # real comment\nBAZ=\"qux\"\n",
            "{\n  \"FOO\": \"bar # not a comment\",\n  \"BAZ\": \"qux\"\n}");
    }

    [Fact]
    public void ConvertSingleQuotedValueLiterally()
    {
        AssertJson(
            "LITERAL='a\\nb \"c\" # d' # comment\n",
            "{\n  \"LITERAL\": \"a\\\\nb \\\"c\\\" # d\"\n}");
    }

    [Fact]
    public void StopUnquotedValueAtInlineComment()
    {
        AssertJson(
            "PORT=8080 # default port\nHOST=localhost\t# tab before comment\n",
            "{\n  \"PORT\": \"8080\",\n  \"HOST\": \"localhost\"\n}");
    }

    [Fact]
    public void KeepHashInsideUnquotedValueWhenNotPrecededByWhitespace()
    {
        AssertJson(
            "COLOR=#ff0000\nPASSWORD=abc#123\n",
            "{\n  \"COLOR\": \"#ff0000\",\n  \"PASSWORD\": \"abc#123\"\n}");
    }

    [Fact]
    public void TrimTrailingWhitespaceOfUnquotedValue()
    {
        AssertJson(
            "FOO=bar   \nBAZ=qux\t\t\n",
            "{\n  \"FOO\": \"bar\",\n  \"BAZ\": \"qux\"\n}");
    }

    [Fact]
    public void TrimSpacesAroundKey()
    {
        AssertJson(
            "  FOO  =bar\n\tBAZ\t=qux\n",
            "{\n  \"FOO\": \"bar\",\n  \"BAZ\": \"qux\"\n}");
    }

    [Fact]
    public void LastDuplicateKeyWinsAndKeepsFirstPosition()
    {
        AssertJson(
            "A=1\nB=2\nA=3\n",
            "{\n  \"A\": \"3\",\n  \"B\": \"2\"\n}");
    }

    [Fact]
    public void KeysAreCaseSensitive()
    {
        AssertJson(
            "path=/usr/bin\nPATH=/bin\n",
            "{\n  \"path\": \"/usr/bin\",\n  \"PATH\": \"/bin\"\n}");
    }

    [Fact]
    public void AllowDotsDashesAndUnderscoresInKeys()
    {
        AssertJson(
            "my.key-1=value\n_private=1\nname2=two\n",
            "{\n  \"my.key-1\": \"value\",\n  \"_private\": \"1\",\n  \"name2\": \"two\"\n}");
    }

    [Fact]
    public void ConvertUnicodeValuesWithoutEscaping()
    {
        AssertJson(
            "GREETING=\u4f60\u597d\n",
            "{\n  \"GREETING\": \"\u4f60\u597d\"\n}");
    }

    [Fact]
    public void EscapeCharactersThatAreSpecialInJson()
    {
        AssertJson(
            "JSON={\"a\":1}\nQUOTE=he said \"hi\"\nBACKSLASH=a\\b\n",
            "{\n  \"JSON\": \"{\\\"a\\\":1}\",\n  \"QUOTE\": \"he said \\\"hi\\\"\",\n  \"BACKSLASH\": \"a\\\\b\"\n}");
    }

    [Fact]
    public void ConvertLoneCarriageReturnLineEndings()
    {
        AssertJson(
            "A=1\rB=2\r",
            "{\n  \"A\": \"1\",\n  \"B\": \"2\"\n}");
    }

    [Fact]
    public void KeepExportLookingKeyWhenFollowedByEquals()
    {
        AssertJson(
            "export=1\nexported=2\n",
            "{\n  \"export\": \"1\",\n  \"exported\": \"2\"\n}");
    }

    [Fact]
    public void ReportEmptyInput()
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(null, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.Empty);
        json.Should().BeNull();
        line.Should().Be(0);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\n  \t \n")]
    internal void ReportEmptyForWhitespaceOnlyInput(string input)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.Empty);
        json.Should().BeNull();
        line.Should().Be(0);
    }

    [Theory]
    [InlineData("JUST_A_KEY", 1)]
    [InlineData("export", 1)]
    [InlineData("A=1\nBAD LINE\nB=2", 2)]
    [InlineData("A=1\n\nBROKEN\n", 3)]
    internal void ReportMissingEquals(string input, int expectedLine)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.MissingEquals);
        json.Should().BeNull();
        line.Should().Be(expectedLine);
    }

    [Theory]
    [InlineData("=value", 1)]
    [InlineData("  =value", 1)]
    [InlineData("A=1\nexport =1", 2)]
    [InlineData("A=1\n  =  ", 2)]
    internal void ReportMissingKey(string input, int expectedLine)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.MissingKey);
        json.Should().BeNull();
        line.Should().Be(expectedLine);
    }

    [Theory]
    [InlineData("KEY WITH SPACE=1", 1)]
    [InlineData("KEY$=1", 1)]
    [InlineData("KEY/NAME=1", 1)]
    [InlineData("A=1\n\nB=\"ok\"\nBAD KEY=2", 4)]
    internal void ReportInvalidKey(string input, int expectedLine)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.InvalidKey);
        json.Should().BeNull();
        line.Should().Be(expectedLine);
    }

    [Theory]
    [InlineData("A=\"unterminated", 1)]
    [InlineData("A='unterminated", 1)]
    [InlineData("A=\"abc\\", 1)]
    [InlineData("A=1\nB='oops", 2)]
    internal void ReportUnterminatedQuote(string input, int expectedLine)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.UnterminatedQuote);
        json.Should().BeNull();
        line.Should().Be(expectedLine);
    }

    [Theory]
    [InlineData("A=\"value\" extra", 1)]
    [InlineData("A=\"value\"extra", 1)]
    [InlineData("A='value' extra", 1)]
    [InlineData("A='value'extra", 1)]
    [InlineData("A=1\nB=\"ok\" junk", 2)]
    internal void ReportInvalidValue(string input, int expectedLine)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.InvalidValue);
        json.Should().BeNull();
        line.Should().Be(expectedLine);
    }

    private static void AssertJson(string input, string expectedJson)
    {
        EnvJsonHelper.EnvJsonParseError error = EnvJsonHelper.TryConvert(input, out string json, out int line);

        error.Should().Be(EnvJsonHelper.EnvJsonParseError.None);
        line.Should().Be(0);
        json.Should().NotBeNull();
        json.Should().Be(expectedJson.Replace("\n", Environment.NewLine));
    }
}
