using System.Text.RegularExpressions;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class RegexReplaceHelperTests
{
    [Fact]
    public void UnescapeReplacementKeepsNullUnchanged()
    {
        RegexReplaceHelper.UnescapeReplacement(null).Should().BeNull();
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("plain text", "plain text")]
    [InlineData(@"\n", "\n")]
    [InlineData(@"\r", "\r")]
    [InlineData(@"\t", "\t")]
    [InlineData(@"\0", "\0")]
    [InlineData(@"\\", "\\")]
    [InlineData(@"\u0009", "\t")]
    [InlineData(@"\u0041", "A")]
    [InlineData(@"\u00e9", "\u00e9")]
    [InlineData(@"\u00E9", "\u00e9")]
    [InlineData("line1\\nline2", "line1\nline2")]
    [InlineData(@"\\n", @"\n")]
    [InlineData(@"\x", @"\x")]
    [InlineData(@"\u12", @"\u12")]
    [InlineData(@"\u12G4", @"\u12G4")]
    [InlineData("abc\\", "abc\\")]
    public void UnescapeReplacement(string input, string expectedResult)
    {
        RegexReplaceHelper.UnescapeReplacement(input).Should().Be(expectedResult);
    }

    [Fact]
    public void ReplaceIssueExampleWithWholeMatchToken()
    {
        var regex = new Regex(@"\b\w");

        string result = RegexReplaceHelper.Replace(
            regex,
            "The quick brown fox jumps over the lazy dog",
            "<<$&>>",
            allMatches: true);

        result.Should().Be("<<T>>he <<q>>uick <<b>>rown <<f>>ox <<j>>umps <<o>>ver <<t>>he <<l>>azy <<d>>og");
    }

    [Fact]
    public void ReplaceWithNumberedCaptureGroups()
    {
        var regex = new Regex(@"(\w+)-(\d+)");

        string result = RegexReplaceHelper.Replace(regex, "abc-123 def-45", "$2:$1", allMatches: true);

        result.Should().Be("123:abc 45:def");
    }

    [Fact]
    public void ReplaceWithNamedCaptureGroups()
    {
        var regex = new Regex(@"(?<user>\w+)@(?<host>\w+)");

        string result = RegexReplaceHelper.Replace(regex, "alice@example", "${host}/${user}", allMatches: true);

        result.Should().Be("example/alice");
    }

    [Fact]
    public void ReplaceWithEscapedCharacters()
    {
        var regex = new Regex(",");

        string result = RegexReplaceHelper.Replace(regex, "a,b,c", @"\n", allMatches: true);

        result.Should().Be("a\nb\nc");
    }

    [Fact]
    public void ReplaceWithTabAndUnicodeEscape()
    {
        var regex = new Regex("-");
        string expected = "a[\t]b[\t]c";

        RegexReplaceHelper.Replace(regex, "a-b-c", @"[\t]", allMatches: true).Should().Be(expected);
        RegexReplaceHelper.Replace(regex, "a-b-c", @"[\u0009]", allMatches: true).Should().Be(expected);
    }

    [Fact]
    public void ReplaceWithEscapedBackslashProducesLiteralBackslash()
    {
        var regex = new Regex(@"\d");

        string result = RegexReplaceHelper.Replace(regex, "a1b", @"\\", allMatches: true);

        result.Should().Be(@"a\b");
    }

    [Fact]
    public void ReplaceWithEscapedDollarSignProducesLiteralDollar()
    {
        var regex = new Regex(@"\d+");

        string result = RegexReplaceHelper.Replace(regex, "price 5", "$$$&", allMatches: true);

        result.Should().Be("price $5");
    }

    [Fact]
    public void ReplaceOnlyFirstMatchWhenAllMatchesIsFalse()
    {
        var regex = new Regex(@"\d");

        string result = RegexReplaceHelper.Replace(regex, "1 2 3", "#", allMatches: false);

        result.Should().Be("# 2 3");
    }

    [Fact]
    public void ReplaceRespectsRegexOptions()
    {
        var regex = new Regex("foo", RegexOptions.IgnoreCase);

        string result = RegexReplaceHelper.Replace(regex, "FOO foo", "x", allMatches: true);

        result.Should().Be("x x");
    }

    [Fact]
    public void ReplaceWithoutMatchesReturnsInputUnchanged()
    {
        var regex = new Regex(@"\d+");

        string result = RegexReplaceHelper.Replace(regex, "no digits here", "#", allMatches: true);

        result.Should().Be("no digits here");
    }

    [Fact]
    public void ReplaceWithEmptyReplacementRemovesMatches()
    {
        var regex = new Regex(@"\s+");

        string result = RegexReplaceHelper.Replace(regex, "a  b\tc", string.Empty, allMatches: true);

        result.Should().Be("abc");
    }
}
