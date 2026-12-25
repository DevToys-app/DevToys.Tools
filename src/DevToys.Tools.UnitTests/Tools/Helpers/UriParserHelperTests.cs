using DevToys.Tools.Helpers;
using Newtonsoft.Json.Linq;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class UriParserHelperTests
{
    [Fact]
    public void ParseFullUri()
    {
        AssertJson(
            "https://user:pass@example.com:8080/path/to/page?q=devtoys&lang=en&lang=fr#section",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": \"https\",\n"
            + "  \"userInfo\": \"user:pass\",\n"
            + "  \"host\": \"example.com\",\n"
            + "  \"port\": 8080,\n"
            + "  \"path\": \"/path/to/page\",\n"
            + "  \"query\": \"q=devtoys&lang=en&lang=fr\",\n"
            + "  \"fragment\": \"section\",\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"q\",\n"
            + "      \"value\": \"devtoys\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"name\": \"lang\",\n"
            + "      \"value\": \"en\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"name\": \"lang\",\n"
            + "      \"value\": \"fr\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseSimpleAbsoluteUri()
    {
        AssertJson(
            "https://example.com",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": \"https\",\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": \"example.com\",\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"\",\n"
            + "  \"query\": null,\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": []\n"
            + "}");
    }

    [Fact]
    public void ParseRelativeReference()
    {
        AssertJson(
            "/docs/page?tab=api#top",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": null,\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"/docs/page\",\n"
            + "  \"query\": \"tab=api\",\n"
            + "  \"fragment\": \"top\",\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"tab\",\n"
            + "      \"value\": \"api\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseQueryOnlyReference()
    {
        AssertJson(
            "?a=1&flag",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": null,\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"\",\n"
            + "  \"query\": \"a=1&flag\",\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"a\",\n"
            + "      \"value\": \"1\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"name\": \"flag\",\n"
            + "      \"value\": \"\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseSchemeRelativeReference()
    {
        AssertJson(
            "//cdn.example.com/lib.js",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": null,\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": \"cdn.example.com\",\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"/lib.js\",\n"
            + "  \"query\": null,\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": []\n"
            + "}");
    }

    [Fact]
    public void ParseIpv6HostWithPort()
    {
        AssertJson(
            "http://[2001:db8::1]:8080/status?ok=1",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": \"http\",\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": \"[2001:db8::1]\",\n"
            + "  \"port\": 8080,\n"
            + "  \"path\": \"/status\",\n"
            + "  \"query\": \"ok=1\",\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"ok\",\n"
            + "      \"value\": \"1\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseIpv6HostWithoutPort()
    {
        JObject result = Parse("http://[::1]/", queryStringMode: false);

        result["host"]!.Value<string>().Should().Be("[::1]");
        result["port"]!.Type.Should().Be(JTokenType.Null);
        result["path"]!.Value<string>().Should().Be("/");
    }

    [Fact]
    public void ParseMailtoUri()
    {
        AssertJson(
            "mailto:someone@example.com",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": \"mailto\",\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"someone@example.com\",\n"
            + "  \"query\": null,\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": []\n"
            + "}");
    }

    [Fact]
    public void ParseFileUri()
    {
        AssertJson(
            "file:///home/user/file.txt",
            queryStringMode: false,
            "{\n"
            + "  \"scheme\": \"file\",\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"/home/user/file.txt\",\n"
            + "  \"query\": null,\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": []\n"
            + "}");
    }

    [Fact]
    public void ParseUriWithoutScheme()
    {
        JObject result = Parse("example.com/path", queryStringMode: false);

        result["scheme"]!.Type.Should().Be(JTokenType.Null);
        result["host"]!.Type.Should().Be(JTokenType.Null);
        result["path"]!.Value<string>().Should().Be("example.com/path");
    }

    [Fact]
    public void TrimSurroundingWhitespace()
    {
        JObject result = Parse("  https://example.com/a?x=1  ", queryStringMode: false);

        result["scheme"]!.Value<string>().Should().Be("https");
        result["path"]!.Value<string>().Should().Be("/a");
        result["query"]!.Value<string>().Should().Be("x=1");
    }

    [Fact]
    public void PreserveCaseOfComponents()
    {
        JObject result = Parse("HTTP://Example.COM/Path?Key=Value#Frag", queryStringMode: false);

        result["scheme"]!.Value<string>().Should().Be("HTTP");
        result["host"]!.Value<string>().Should().Be("Example.COM");
        result["path"]!.Value<string>().Should().Be("/Path");
        result["query"]!.Value<string>().Should().Be("Key=Value");
        result["fragment"]!.Value<string>().Should().Be("Frag");
        result["queryParameters"]![0]!["name"]!.Value<string>().Should().Be("Key");
        result["queryParameters"]![0]!["value"]!.Value<string>().Should().Be("Value");
    }

    [Fact]
    public void ParseEmptyQuery()
    {
        JObject result = Parse("http://example.com/?", queryStringMode: false);

        result["path"]!.Value<string>().Should().Be("/");
        result["query"]!.Value<string>().Should().Be(string.Empty);
        result["fragment"]!.Type.Should().Be(JTokenType.Null);
        ((JArray)result["queryParameters"]!).Count.Should().Be(0);
    }

    [Fact]
    public void ParseUserInfoWithoutPassword()
    {
        JObject result = Parse("ftp://anonymous@ftp.example.com/pub", queryStringMode: false);

        result["scheme"]!.Value<string>().Should().Be("ftp");
        result["userInfo"]!.Value<string>().Should().Be("anonymous");
        result["host"]!.Value<string>().Should().Be("ftp.example.com");
        result["port"]!.Type.Should().Be(JTokenType.Null);
        result["path"]!.Value<string>().Should().Be("/pub");
    }

    [Fact]
    public void ParseUserInfoContainingAtSign()
    {
        JObject result = Parse("https://user@name@example.com/", queryStringMode: false);

        result["userInfo"]!.Value<string>().Should().Be("user@name");
        result["host"]!.Value<string>().Should().Be("example.com");
    }

    [Fact]
    public void ParseAtSignInsidePath()
    {
        JObject result = Parse("https://example.com/@user/posts", queryStringMode: false);

        result["host"]!.Value<string>().Should().Be("example.com");
        result["path"]!.Value<string>().Should().Be("/@user/posts");
    }

    [Fact]
    public void ParseQuestionMarkInsideFragment()
    {
        JObject result = Parse("https://example.com/#?x=1", queryStringMode: false);

        result["path"]!.Value<string>().Should().Be("/");
        result["query"]!.Type.Should().Be(JTokenType.Null);
        result["fragment"]!.Value<string>().Should().Be("?x=1");
        ((JArray)result["queryParameters"]!).Count.Should().Be(0);
    }

    [Fact]
    public void ParseQueryBeforeFragment()
    {
        JObject result = Parse("https://example.com/?a=1#frag", queryStringMode: false);

        result["query"]!.Value<string>().Should().Be("a=1");
        result["fragment"]!.Value<string>().Should().Be("frag");
        ((JArray)result["queryParameters"]!).Count.Should().Be(1);
    }

    [Fact]
    public void ParseEmptyAuthority()
    {
        JObject result = Parse("http:///path", queryStringMode: false);

        result["scheme"]!.Value<string>().Should().Be("http");
        result["host"]!.Type.Should().Be(JTokenType.Null);
        result["port"]!.Type.Should().Be(JTokenType.Null);
        result["path"]!.Value<string>().Should().Be("/path");
    }

    [Fact]
    public void ParseEmptyPortAsNull()
    {
        JObject result = Parse("http://example.com:/path", queryStringMode: false);

        result["host"]!.Value<string>().Should().Be("example.com");
        result["port"]!.Type.Should().Be(JTokenType.Null);
        result["path"]!.Value<string>().Should().Be("/path");
    }

    [Fact]
    public void ParseAuthorityWithPortAndNoHost()
    {
        JObject result = Parse("http://:8080/path", queryStringMode: false);

        result["host"]!.Type.Should().Be(JTokenType.Null);
        result["port"]!.Value<int>().Should().Be(8080);
        result["path"]!.Value<string>().Should().Be("/path");
    }

    [Fact]
    public void ParseSchemeWithPlusAndDots()
    {
        JObject result = Parse("svn+ssh://host.example/repo", queryStringMode: false);

        result["scheme"]!.Value<string>().Should().Be("svn+ssh");
        result["host"]!.Value<string>().Should().Be("host.example");
        result["path"]!.Value<string>().Should().Be("/repo");
    }

    [Theory]
    [InlineData("http://example.com:0/", 0)]
    [InlineData("http://example.com:80/", 80)]
    [InlineData("http://example.com:080/", 80)]
    [InlineData("http://example.com:65535/", 65535)]
    [InlineData("http://example.com:0000000000000080/", 80)]
    [InlineData("http://[::1]:443/", 443)]
    public void ParsePort(string input, int expectedPort)
    {
        JObject result = Parse(input, queryStringMode: false);

        result["port"]!.Type.Should().Be(JTokenType.Integer);
        result["port"]!.Value<int>().Should().Be(expectedPort);
    }

    [Fact]
    public void ParseQueryParametersEdgeCases()
    {
        JObject result = Parse("?a=1&a=2&flag&empty=&=x&&", queryStringMode: false);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(5);
        parameters[0]["name"]!.Value<string>().Should().Be("a");
        parameters[0]["value"]!.Value<string>().Should().Be("1");
        parameters[1]["name"]!.Value<string>().Should().Be("a");
        parameters[1]["value"]!.Value<string>().Should().Be("2");
        parameters[2]["name"]!.Value<string>().Should().Be("flag");
        parameters[2]["value"]!.Value<string>().Should().Be(string.Empty);
        parameters[3]["name"]!.Value<string>().Should().Be("empty");
        parameters[3]["value"]!.Value<string>().Should().Be(string.Empty);
        parameters[4]["name"]!.Value<string>().Should().Be(string.Empty);
        parameters[4]["value"]!.Value<string>().Should().Be("x");
    }

    [Fact]
    public void DecodePlusAndPercentEscapesInQueryParameters()
    {
        JObject result = Parse(
            "?q=hello+world&city=S%C3%A3o+Paulo&pct=100%25&sym=%26%3D%2B",
            queryStringMode: false);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(4);
        parameters[0]["value"]!.Value<string>().Should().Be("hello world");
        parameters[1]["value"]!.Value<string>().Should().Be("São Paulo");
        parameters[2]["value"]!.Value<string>().Should().Be("100%");
        parameters[3]["value"]!.Value<string>().Should().Be("&=+");
    }

    [Fact]
    public void KeepInvalidPercentEscapesInQueryParameters()
    {
        JObject result = Parse("?bad=%ZZ&trail=%&short=%2", queryStringMode: false);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(3);
        parameters[0]["value"]!.Value<string>().Should().Be("%ZZ");
        parameters[1]["value"]!.Value<string>().Should().Be("%");
        parameters[2]["value"]!.Value<string>().Should().Be("%2");
    }

    [Fact]
    public void DecodeInvalidUtf8ByteAsReplacementCharacter()
    {
        JObject result = Parse("?x=%FF", queryStringMode: false);

        result["queryParameters"]![0]!["value"]!.Value<string>().Should().Be("\uFFFD");
    }

    [Fact]
    public void DecodeMixedLiteralUnicodeAndPercentEscapes()
    {
        JObject result = Parse("?name=%E4%B8%AD%E6%96%87&mix=a中", queryStringMode: false);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(2);
        parameters[0]["value"]!.Value<string>().Should().Be("中文");
        parameters[1]["value"]!.Value<string>().Should().Be("a中");
    }

    [Fact]
    public void DecodePercentEscapedParameterName()
    {
        JObject result = Parse("?%61=1%26b%3D2", queryStringMode: false);

        result["queryParameters"]![0]!["name"]!.Value<string>().Should().Be("a");
        result["queryParameters"]![0]!["value"]!.Value<string>().Should().Be("1&b=2");
    }

    [Fact]
    public void OnlySplitValueAtFirstEqualsSign()
    {
        JObject result = Parse("?token=a=b=c", queryStringMode: false);

        result["queryParameters"]![0]!["name"]!.Value<string>().Should().Be("token");
        result["queryParameters"]![0]!["value"]!.Value<string>().Should().Be("a=b=c");
    }

    [Fact]
    public void DoNotSplitQueryParametersOnSemicolon()
    {
        JObject result = Parse("?a=1;b=2", queryStringMode: false);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(1);
        parameters[0]["name"]!.Value<string>().Should().Be("a");
        parameters[0]["value"]!.Value<string>().Should().Be("1;b=2");
    }

    [Fact]
    public void PreserveUnicodeCharactersInJsonOutput()
    {
        UriParserError error
            = UriParserHelper.TryParse("https://example.com/中文?q=测试", queryStringMode: false, out string json, out string errorDetail);

        error.Should().Be(UriParserError.None);
        errorDetail.Should().BeNull();
        json.Should().Contain("\"path\": \"/中文\"");
        json.Should().Contain("\"value\": \"测试\"");
        json.Should().NotContain("\\u");
    }

    [Fact]
    public void ParseRawQueryString()
    {
        AssertJson(
            "name=Dev+Toys&tag=c%23",
            queryStringMode: true,
            "{\n"
            + "  \"scheme\": null,\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"\",\n"
            + "  \"query\": \"name=Dev+Toys&tag=c%23\",\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"name\",\n"
            + "      \"value\": \"Dev Toys\"\n"
            + "    },\n"
            + "    {\n"
            + "      \"name\": \"tag\",\n"
            + "      \"value\": \"c#\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseRawQueryStringWithLeadingQuestionMark()
    {
        JObject result = Parse("?a=1&b=2", queryStringMode: true);

        result["path"]!.Value<string>().Should().Be(string.Empty);
        result["query"]!.Value<string>().Should().Be("a=1&b=2");
        ((JArray)result["queryParameters"]!).Count.Should().Be(2);
    }

    [Fact]
    public void KeepHashAsDataWhenParsingRawQueryString()
    {
        AssertJson(
            "a=1#b",
            queryStringMode: true,
            "{\n"
            + "  \"scheme\": null,\n"
            + "  \"userInfo\": null,\n"
            + "  \"host\": null,\n"
            + "  \"port\": null,\n"
            + "  \"path\": \"\",\n"
            + "  \"query\": \"a=1#b\",\n"
            + "  \"fragment\": null,\n"
            + "  \"queryParameters\": [\n"
            + "    {\n"
            + "      \"name\": \"a\",\n"
            + "      \"value\": \"1#b\"\n"
            + "    }\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void ParseRawQueryStringContainingUrlAsValue()
    {
        JObject result = Parse("url=https://example.com/x?y=1&z=2", queryStringMode: true);

        result["query"]!.Value<string>().Should().Be("url=https://example.com/x?y=1&z=2");
        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(2);
        parameters[0]["name"]!.Value<string>().Should().Be("url");
        parameters[0]["value"]!.Value<string>().Should().Be("https://example.com/x?y=1");
        parameters[1]["name"]!.Value<string>().Should().Be("z");
        parameters[1]["value"]!.Value<string>().Should().Be("2");
    }

    [Fact]
    public void ParseRawQueryStringWithOnlyQuestionMark()
    {
        JObject result = Parse("?", queryStringMode: true);

        result["query"]!.Value<string>().Should().Be(string.Empty);
        ((JArray)result["queryParameters"]!).Count.Should().Be(0);
    }

    [Fact]
    public void DoNotValidateUriSyntaxInQueryStringMode()
    {
        JObject result = Parse("port=abc&host=[::1", queryStringMode: true);

        var parameters = (JArray)result["queryParameters"]!;
        parameters.Count.Should().Be(2);
        parameters[0]["value"]!.Value<string>().Should().Be("abc");
        parameters[1]["value"]!.Value<string>().Should().Be("[::1");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void ReportEmptyInput(string input)
    {
        UriParserError error
            = UriParserHelper.TryParse(input, queryStringMode: false, out string json, out string errorDetail);

        error.Should().Be(UriParserError.Empty);
        json.Should().BeNull();
        errorDetail.Should().BeNull();
    }

    [Theory]
    [InlineData("http://example.com:abc/", "abc")]
    [InlineData("http://example.com:65536/", "65536")]
    [InlineData("http://example.com:-1/", "-1")]
    [InlineData("http://example.com:80a/", "80a")]
    [InlineData("http://example.com:99999999999999999999/", "99999999999999999999")]
    [InlineData("http://[::1]:99999/", "99999")]
    public void ReportInvalidPort(string input, string expectedDetail)
    {
        AssertError(input, queryStringMode: false, UriParserError.InvalidPort, expectedDetail);
    }

    [Theory]
    [InlineData("http://[::1/", "[::1")]
    [InlineData("http://[::1]extra/", "[::1]extra")]
    [InlineData("http://a:b:c/", "a:b:c")]
    [InlineData("http://[2001:db8::1]x:80/", "[2001:db8::1]x:80")]
    public void ReportInvalidHost(string input, string expectedDetail)
    {
        AssertError(input, queryStringMode: false, UriParserError.InvalidHost, expectedDetail);
    }

    [Theory]
    [InlineData("1http://example.com", "1http")]
    [InlineData("ht tp://example.com", "ht tp")]
    [InlineData("http_s://example.com", "http_s")]
    [InlineData("-http://example.com", "-http")]
    public void ReportInvalidScheme(string input, string expectedDetail)
    {
        AssertError(input, queryStringMode: false, UriParserError.InvalidScheme, expectedDetail);
    }

    private static void AssertJson(string input, bool queryStringMode, string expectedJson)
    {
        UriParserError error
            = UriParserHelper.TryParse(input, queryStringMode, out string json, out string errorDetail);

        error.Should().Be(UriParserError.None);
        errorDetail.Should().BeNull();
        json.Should().NotBeNull();
        json.Should().Be(expectedJson.Replace("\n", Environment.NewLine));
    }

    private static JObject Parse(string input, bool queryStringMode)
    {
        UriParserError error
            = UriParserHelper.TryParse(input, queryStringMode, out string json, out string errorDetail);

        error.Should().Be(UriParserError.None);
        errorDetail.Should().BeNull();
        json.Should().NotBeNull();
        return JObject.Parse(json);
    }

    private static void AssertError(
        string input,
        bool queryStringMode,
        UriParserError expectedError,
        string expectedDetail)
    {
        UriParserError error
            = UriParserHelper.TryParse(input, queryStringMode, out string json, out string errorDetail);

        error.Should().Be(expectedError);
        json.Should().BeNull();
        errorDetail.Should().Be(expectedDetail);
    }
}
