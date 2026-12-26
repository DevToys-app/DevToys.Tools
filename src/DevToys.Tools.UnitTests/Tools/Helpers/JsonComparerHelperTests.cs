using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class JsonComparerHelperTests
{
    private static string Nl => Environment.NewLine;

    private static void AssertSuccess(string original, string modified, string expected)
    {
        bool succeeded = JsonComparerHelper.TryCompare(
            original,
            modified,
            out string result,
            out JsonComparerHelper.JsonComparerError error,
            out string errorMessage);

        succeeded.Should().BeTrue();
        error.Should().Be(JsonComparerHelper.JsonComparerError.None);
        errorMessage.Should().Be(string.Empty);
        result.Should().Be(expected);
    }

    private static void AssertInvalid(
        string original,
        string modified,
        JsonComparerHelper.JsonComparerError expectedError)
    {
        bool succeeded = JsonComparerHelper.TryCompare(
            original,
            modified,
            out string result,
            out JsonComparerHelper.JsonComparerError error,
            out string errorMessage);

        succeeded.Should().BeFalse();
        result.Should().Be(string.Empty);
        error.Should().Be(expectedError);
        errorMessage.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData("{}", "{}")]
    [InlineData("{\"a\":1,\"b\":true}", "{\n  \"b\": true,\n  \"a\": 1\n}")]
    [InlineData("{\"a\":1}", "{\"a\":1.0}")]
    [InlineData("{\"a\":1e2}", "{\"a\":100}")]
    [InlineData("{\"a\":1.5}", "{\"a\":1.50}")]
    [InlineData("{\"a\":-0}", "{\"a\":0}")]
    [InlineData("{\"a\":\"2020-01-01T00:00:00Z\"}", "{\"a\":\"2020-01-01T00:00:00Z\"}")]
    [InlineData("[1,2,{\"a\":null}]", "[1, 2, {\"a\": null}]")]
    [InlineData("null", "null")]
    [InlineData("true", "true")]
    [InlineData("  \"x\"  ", "\"x\"")]
    [InlineData("{\"items\":[{\"id\":1},{\"id\":2}]}", "{\n  \"items\": [\n    {\n      \"id\": 1\n    },\n    {\n      \"id\": 2\n    }\n  ]\n}")]
    public void EqualDocumentsReturnNoDifferences(string original, string modified)
    {
        AssertSuccess(original, modified, "No differences found.");
    }

    [Fact]
    public void EqualLargeNumbersReturnNoDifferences()
    {
        AssertSuccess(
            "{\"big\":9007199254740993,\"huge\":1e100}",
            "{\"huge\":1E+100,\"big\":9007199254740993}",
            "No differences found.");
    }

    [Fact]
    public void ReportsAddedRemovedAndChangedProperties()
    {
        string original = "{\"name\":\"app\",\"port\":8080,\"old\":true,\"nested\":{\"keep\":1,\"remove\":\"x\",\"change\":[1,2]}}";
        string modified = "{\"name\":\"app\",\"port\":9090,\"nested\":{\"keep\":1,\"add\":null,\"change\":[1,3,4]},\"extra\":{\"x\":1}}";

        string expected = string.Join(
            Nl,
            "Differences: 3 added, 2 removed, 2 changed.",
            "~ /port: 8080 -> 9090",
            "- /old: true",
            "- /nested/remove: \"x\"",
            "~ /nested/change/1: 2 -> 3",
            "+ /nested/change/2: 4",
            "+ /nested/add: null",
            "+ /extra: {\"x\":1}");

        AssertSuccess(original, modified, expected);
    }

    [Fact]
    public void ReportsRootValueChange()
    {
        AssertSuccess(
            "1",
            "2",
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /: 1 -> 2"));
    }

    [Fact]
    public void ReportsRootTypeChange()
    {
        AssertSuccess(
            "{\"a\":1}",
            "[1]",
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /: {\"a\":1} -> [1]"));
    }

    [Fact]
    public void EscapesJsonPointerSpecialCharactersInPropertyNames()
    {
        string original = "{\"a/b\":1,\"c~d\":2,\"plain\":3}";
        string modified = "{\"a/b\":9,\"c~d\":2,\"plain\":3}";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /a~1b: 1 -> 9"));
    }

    [Fact]
    public void ReportsArrayElementChangesAndLengthDifferences()
    {
        string original = "[1,2,3]";
        string modified = "[1,4]";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 0 added, 1 removed, 1 changed.",
                "~ /1: 2 -> 4",
                "- /2: 3"));
    }

    [Fact]
    public void ReportsAddedArrayElements()
    {
        string original = "[1]";
        string modified = "[1,2,{\"x\":true}]";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 2 added, 0 removed, 0 changed.",
                "+ /1: 2",
                "+ /2: {\"x\":true}"));
    }

    [Fact]
    public void ComparesObjectsInsideArraysByIndex()
    {
        string original = "{\"items\":[{\"id\":1,\"name\":\"a\"},{\"id\":2,\"name\":\"b\"}]}";
        string modified = "{\"items\":[{\"id\":1,\"name\":\"a\"},{\"id\":3,\"name\":\"b\"}]}";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /items/1/id: 2 -> 3"));
    }

    [Fact]
    public void ReportsNullValueChangesAndAddedAndRemovedKeys()
    {
        string original = "{\"a\":null,\"b\":1}";
        string modified = "{\"a\":1,\"c\":null}";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 1 added, 1 removed, 1 changed.",
                "~ /a: null -> 1",
                "- /b: 1",
                "+ /c: null"));
    }

    [Fact]
    public void ReportsTypeChangesBetweenPrimitiveValues()
    {
        string original = "{\"value\":\"1\"}";
        string modified = "{\"value\":1}";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /value: \"1\" -> 1"));
    }

    [Fact]
    public void DoesNotTreatDifferentDateStringsAsEqual()
    {
        string original = "{\"when\":\"2020-01-01T00:00:00Z\"}";
        string modified = "{\"when\":\"2020-01-01T00:00:00+00:00\"}";

        AssertSuccess(
            original,
            modified,
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /when: \"2020-01-01T00:00:00Z\" -> \"2020-01-01T00:00:00+00:00\""));
    }

    [Fact]
    public void ReportsLargeIntegerDifferenceWithoutPrecisionLoss()
    {
        AssertSuccess(
            "9007199254740993",
            "9007199254740992",
            string.Join(
                Nl,
                "Differences: 0 added, 0 removed, 1 changed.",
                "~ /: 9007199254740993 -> 9007199254740992"));
    }

    [Theory]
    [InlineData(null, "{}")]
    [InlineData("{}", null)]
    [InlineData("", "{}")]
    [InlineData("{}", "")]
    [InlineData("   ", "{\"a\":1}")]
    [InlineData("{\"a\":1}", "\r\n\t")]
    [InlineData("", "")]
    [InlineData(null, null)]
    public void EmptyOrWhitespaceInputReturnsEmptyResultWithoutError(string original, string modified)
    {
        bool succeeded = JsonComparerHelper.TryCompare(
            original,
            modified,
            out string result,
            out JsonComparerHelper.JsonComparerError error,
            out string errorMessage);

        succeeded.Should().BeTrue();
        result.Should().Be(string.Empty);
        error.Should().Be(JsonComparerHelper.JsonComparerError.None);
        errorMessage.Should().Be(string.Empty);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"a\":}")]
    [InlineData("{\"a\":1} trailing")]
    [InlineData("{\"a\":1}{\"b\":2}")]
    [InlineData("{invalid}")]
    public void InvalidOriginalJsonReturnsOriginalError(string original)
    {
        AssertInvalid(original, "{}", JsonComparerHelper.JsonComparerError.InvalidOriginalJson);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"a\":}")]
    [InlineData("{\"a\":1} trailing")]
    [InlineData("{\"a\":1}{\"b\":2}")]
    [InlineData("{invalid}")]
    public void InvalidModifiedJsonReturnsModifiedError(string modified)
    {
        AssertInvalid("{}", modified, JsonComparerHelper.JsonComparerError.InvalidModifiedJson);
    }

    [Fact]
    public void ReportsOriginalErrorFirstWhenBothDocumentsAreInvalid()
    {
        AssertInvalid("{", "{", JsonComparerHelper.JsonComparerError.InvalidOriginalJson);
    }
}
