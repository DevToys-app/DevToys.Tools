using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class JsonRepairHelperTests
{
    [Theory]
    [InlineData("{ \"foo\": 123 }", "{\"foo\":123}")]
    [InlineData("[1, 2, 3]", "[1,2,3]")]
    [InlineData("{\n  \"a\": true,\n  \"b\": null,\n  \"c\": [\"x\", 1.5]\n}", "{\"a\":true,\"b\":null,\"c\":[\"x\",1.5]}")]
    [InlineData("{\"a\":{\"b\":{\"c\":[1,{\"d\":2}]}}}", "{\"a\":{\"b\":{\"c\":[1,{\"d\":2}]}}}")]
    public void RepairKeepsValidJson(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{ foo: 1, bar: \"hello\", baz: [1, 2], nested: { qux: true } }", "{\"foo\":1,\"bar\":\"hello\",\"baz\":[1,2],\"nested\":{\"qux\":true}}")]
    [InlineData("{ first-name: \"x\", $id: 1, o.n: true }", "{\"first-name\":\"x\",\"$id\":1,\"o.n\":true}")]
    [InlineData("{ a: 1 b: 2 }", "{\"a\":1,\"b\":2}")]
    [InlineData("{ a: 1, }", "{\"a\":1}")]
    [InlineData("[1 2 3]", "[1,2,3]")]
    [InlineData("[1, 2, ]", "[1,2]")]
    [InlineData("{ a: 1 };", "{\"a\":1}")]
    [InlineData("{ a, b: 1 }", "{\"a\":null,\"b\":1}")]
    [InlineData("{1: \"one\", 2: \"two\"}", "{\"1\":\"one\",\"2\":\"two\"}")]
    public void RepairJavaScriptObjectLiterals(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{'name': 'devtoys', 'enabled': True, 'value': None, 'items': [1, 2, 3], 'ratio': 1.5}", "{\"name\":\"devtoys\",\"enabled\":true,\"value\":null,\"items\":[1,2,3],\"ratio\":1.5}")]
    [InlineData("{'t': True, 'f': False, 'n': None}", "{\"t\":true,\"f\":false,\"n\":null}")]
    [InlineData("{'quote': 'it\\'s', 'double': 'say \"hi\"'}", "{\"quote\":\"it's\",\"double\":\"say \\\"hi\\\"\"}")]
    [InlineData("{'a': 'line1\nline2'}", "{\"a\":\"line1\\nline2\"}")]
    public void RepairPythonDictionaries(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("// header comment\n{\n  \"a\": 1, /* inline */\n  \"b\": \"http://example.com\", // trailing\n}", "{\"a\":1,\"b\":\"http://example.com\"}")]
    [InlineData("/* block */ [1, /* two */ 2,]", "[1,2]")]
    [InlineData("{\"a\": 1} // end", "{\"a\":1}")]
    public void RepairCommentsAndTrailingCommas(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{a: undefined, b: NaN, c: Infinity, d: -Infinity, e: inf, f: -inf, g: nan}", "{\"a\":null,\"b\":null,\"c\":null,\"d\":null,\"e\":null,\"f\":null,\"g\":null}")]
    [InlineData("[True, FALSE, None, null, true, false]", "[true,false,null,null,true,false]")]
    public void RepairSpecialValues(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{ status: ok, env: production }", "{\"status\":\"ok\",\"env\":\"production\"}")]
    [InlineData("{ url: https://example.com/a?b=1 }", "{\"url\":\"https://example.com/a?b=1\"}")]
    [InlineData("[hello, world]", "[\"hello\",\"world\"]")]
    public void RepairUnquotedStringValues(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("[+5, .5, -.5, 5., 007, -007, 1e3, 1.5E-2]", "[5,0.5,-0.5,5.0,7,-7,1e3,1.5E-2]")]
    [InlineData("{ big: 123456789012345678901234567890, neg: -42 }", "{\"big\":123456789012345678901234567890,\"neg\":-42}")]
    public void RepairNumbers(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{\"a\": \"hello", "{\"a\":\"hello\"}")]
    [InlineData("{'a': 'hello", "{\"a\":\"hello\"}")]
    [InlineData("{\"a\": [1, 2", "{\"a\":[1,2]}")]
    [InlineData("{\"a\": {\"b\": 1", "{\"a\":{\"b\":1}}")]
    [InlineData("{\"a\": \"abc\\", "{\"a\":\"abc\"}")]
    public void RepairUnterminatedStructures(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{\"a\": \"line1\nline2\ttab\"}", "{\"a\":\"line1\\nline2\\ttab\"}")]
    [InlineData("{\"a\": \"C:\\temp\\q\"}", "{\"a\":\"C:\\tempq\"}")]
    [InlineData("{\"a\": \"\\u00e9\\u0041\"}", "{\"a\":\"\\u00e9\\u0041\"}")]
    [InlineData("{\"a\": \"\\uZZZZ\"}", "{\"a\":\"uZZZZ\"}")]
    [InlineData("{\"a\": \"it\\'s\"}", "{\"a\":\"it's\"}")]
    [InlineData("{\"a\": \"a\\/b\"}", "{\"a\":\"a/b\"}")]
    public void RepairStringEscapes(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("{ 名字: \"豆包\", emoji: \"😀\" }", "{\"名字\":\"豆包\",\"emoji\":\"😀\"}")]
    [InlineData("{a: 1, a: 2}", "{\"a\":1,\"a\":2}")]
    public void RepairUnicodeAndDuplicateKeys(string input, string expected)
    {
        bool repaired = JsonRepairHelper.TryRepair(input, out string result);

        repaired.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Fact]
    public void RepairShouldFailForEmptyInput()
    {
        JsonRepairHelper.TryRepair(null, out string nullResult).Should().BeFalse();
        nullResult.Should().BeNull();

        JsonRepairHelper.TryRepair(string.Empty, out string emptyResult).Should().BeFalse();
        emptyResult.Should().BeNull();

        JsonRepairHelper.TryRepair("   \n\t  ", out string whitespaceResult).Should().BeFalse();
        whitespaceResult.Should().BeNull();
    }

    [Theory]
    [InlineData("}")]
    [InlineData("]")]
    [InlineData("{\"a\": }")]
    [InlineData("{\"a\": 1} extra")]
    [InlineData("{\"a\": 1} {\"b\": 2}")]
    [InlineData("hello world")]
    [InlineData("bar { \"foo\": 123 }")]
    [InlineData("[1, 2]]")]
    [InlineData("// only a comment")]
    [InlineData("/* only a block comment")]
    [InlineData("{,]")]
    public void RepairShouldFailForUnrepairableInput(string input)
    {
        JsonRepairHelper.TryRepair(input, out string result).Should().BeFalse();
        result.Should().BeNull();
    }

    [Fact]
    public void RepairShouldRespectMaxDepth()
    {
        string shallow = new string('[', 50) + "1" + new string(']', 50);
        JsonRepairHelper.TryRepair(shallow, out string shallowResult).Should().BeTrue();
        shallowResult.Should().Be(shallow);

        string deep = new string('[', 100) + new string(']', 100);
        JsonRepairHelper.TryRepair(deep, out string deepResult).Should().BeFalse();
        deepResult.Should().BeNull();
    }
}
