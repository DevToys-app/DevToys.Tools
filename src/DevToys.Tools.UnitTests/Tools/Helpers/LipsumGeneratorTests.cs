using DevToys.Tools.Helpers.LoremIpsum;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class LipsumGeneratorTests
{
    [Theory(DisplayName = "Generate characters from Lorem Ipsum should return the exact requested length")]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(25)]
    [InlineData(100)]
    [InlineData(5000)]
    public void GenerateCharactersFromLoremIpsumShouldReturnExactLength(int count)
    {
        var generator = new LipsumGenerator(LipsumsCorpus.LoremIpsum);

        string result = generator.GenerateLipsum(count, Features.Characters);

        result.Length.Should().Be(count);
        string expectedStart = "lorem ipsum".Substring(0, Math.Min(count, "lorem ipsum".Length));
        result.Should().StartWith(expectedStart);
        char.IsWhiteSpace(result[^1]).Should().BeFalse();
    }

    [Fact(DisplayName = "Generate characters should repeat the corpus when requested length exceeds it")]
    public void GenerateCharactersShouldRepeatCorpusWhenRequestedLengthExceedsIt()
    {
        var generator = new LipsumGenerator("abc", isXml: false);

        string result = generator.GenerateLipsum(7, Features.Characters);

        result.Should().Be("abcabca");
    }

    [Fact(DisplayName = "Generate characters should not end with whitespace")]
    public void GenerateCharactersShouldNotEndWithWhitespace()
    {
        var generator = new LipsumGenerator("ab cd", isXml: false);

        string result = generator.GenerateLipsum(3, Features.Characters);

        result.Should().Be("abc");
        result.Length.Should().Be(3);
    }

    [Fact(DisplayName = "Generate characters should trim leading and trailing whitespace from the corpus")]
    public void GenerateCharactersShouldTrimCorpusWhitespace()
    {
        var generator = new LipsumGenerator("  ab  ", isXml: false);

        string result = generator.GenerateLipsum(5, Features.Characters);

        result.Should().Be("ababa");
    }

    [Theory(DisplayName = "Generate characters with empty corpus or non-positive count should return empty string")]
    [InlineData("", 10)]
    [InlineData("   ", 10)]
    [InlineData("abc", 0)]
    [InlineData("abc", -5)]
    public void GenerateCharactersWithEmptyCorpusOrNonPositiveCountShouldReturnEmptyString(string rawData, int count)
    {
        var generator = new LipsumGenerator(rawData, isXml: false);

        string result = generator.GenerateLipsum(count, Features.Characters);

        result.Should().BeEmpty();
    }

    [Fact(DisplayName = "Generate characters with count equal to corpus length should return the whole corpus")]
    public void GenerateCharactersWithCountEqualToCorpusLengthShouldReturnWholeCorpus()
    {
        var generator = new LipsumGenerator("abc", isXml: false);

        string result = generator.GenerateLipsum(3, Features.Characters);

        result.Should().Be("abc");
    }
}
