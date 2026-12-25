using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class CurlHelperTests
{
    [Fact]
    public void ConvertChromeStyleGetCommand()
    {
        string command = "curl 'https://automationintesting.online/api/room' \\\n"
            + "-H 'Accept: */*' \\\n"
            + "-H 'User-Agent: Mozilla/5.0' \\\n"
            + "-H 'Accept-Language: en-AU,en;q=0.9' \\\n"
            + "--compressed";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out string detail);

        error.Should().Be(CurlConversionError.None);
        detail.Should().BeEmpty();
        request.Should().Be(
            "GET /api/room HTTP/1.1\n"
            + "Host: automationintesting.online\n"
            + "Accept: */*\n"
            + "User-Agent: Mozilla/5.0\n"
            + "Accept-Language: en-AU,en;q=0.9");
    }

    [Fact]
    public void ConvertPostCommandWithExplicitMethodAndJsonBody()
    {
        string command = "curl -X POST 'https://api.example.com/items?page=2' -H 'Content-Type: application/json' -d '{\"name\":\"Book\"}'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out string detail);

        error.Should().Be(CurlConversionError.None);
        detail.Should().BeEmpty();
        request.Should().Be(
            "POST /items?page=2 HTTP/1.1\n"
            + "Host: api.example.com\n"
            + "Content-Type: application/json\n"
            + "Content-Length: 15\n\n"
            + "{\"name\":\"Book\"}");
    }

    [Fact]
    public void ConvertImplicitPostCommandWithMultipleDataParts()
    {
        string command = "curl https://httpbin.org/post -d 'a=1' -d 'b=2'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "POST /post HTTP/1.1\n"
            + "Host: httpbin.org\n"
            + "Content-Type: application/x-www-form-urlencoded\n"
            + "Content-Length: 7\n\n"
            + "a=1&b=2");
    }

    [Fact]
    public void ConvertGetCommandWithDataUrlEncoded()
    {
        string command = "curl https://example.com/form -d 'name=John Doe' --data-urlencode 'msg=hello world!'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "POST /form HTTP/1.1\n"
            + "Host: example.com\n"
            + "Content-Type: application/x-www-form-urlencoded\n"
            + "Content-Length: 34\n\n"
            + "name=John Doe&msg=hello%20world%21");
    }

    [Fact]
    public void ConvertCommandWithAuthenticationAndDerivedHeaders()
    {
        string command = "curl -u user:pass https://example.com/private -A 'DevToys Agent/1.0' -e 'https://example.com/' -b 'session=abc; theme=dark' -r 0-99";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET /private HTTP/1.1\n"
            + "Host: example.com\n"
            + "User-Agent: DevToys Agent/1.0\n"
            + "Referer: https://example.com/\n"
            + "Cookie: session=abc; theme=dark\n"
            + "Authorization: Basic dXNlcjpwYXNz\n"
            + "Range: bytes=0-99");
    }

    [Fact]
    public void ConvertCommandWithUserProvidedHeaderAvoidsDuplicates()
    {
        string command = "curl -A 'curl/8.0' -u user:pass https://example.com/ -H 'User-Agent: Custom' -H 'Authorization: Bearer token'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET / HTTP/1.1\n"
            + "Host: example.com\n"
            + "User-Agent: Custom\n"
            + "Authorization: Bearer token");
    }

    [Fact]
    public void ConvertCommandWithHostHeaderOverride()
    {
        string command = "curl https://example.com/ -H 'Host: virtual.example.com' -H 'Accept: application/json'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET / HTTP/1.1\n"
            + "Host: virtual.example.com\n"
            + "Accept: application/json");
    }

    [Fact]
    public void ConvertGetModeCommandAppendsDataToQueryString()
    {
        string command = "curl -G 'https://example.com/search?page=1' -d 'q=devtoys' --data-urlencode 'lang=en'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET /search?page=1&q=devtoys&lang=en HTTP/1.1\n"
            + "Host: example.com");
    }

    [Fact]
    public void ConvertJsonCommandAddsJsonHeaders()
    {
        string command = "curl --json '{\"a\":1}' https://example.com/api";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "POST /api HTTP/1.1\n"
            + "Host: example.com\n"
            + "Accept: application/json\n"
            + "Content-Type: application/json\n"
            + "Content-Length: 7\n\n"
            + "{\"a\":1}");
    }

    [Fact]
    public void ConvertCommandWithCombinedShortOptionsAndAttachedValues()
    {
        string command = "curl -sSL -XPUT https://example.com/item/1 -H'Accept: text/plain' -d'id=1'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "PUT /item/1 HTTP/1.1\n"
            + "Host: example.com\n"
            + "Accept: text/plain\n"
            + "Content-Type: application/x-www-form-urlencoded\n"
            + "Content-Length: 4\n\n"
            + "id=1");
    }

    [Fact]
    public void ConvertHeadCommand()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl -I https://example.com", out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "HEAD / HTTP/1.1\n"
            + "Host: example.com");
    }

    [Fact]
    public void ConvertLongOptionsWithEqualsSign()
    {
        string command = "curl --request=DELETE --url https://example.com/items/1 --header 'X-Token: abc'";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "DELETE /items/1 HTTP/1.1\n"
            + "Host: example.com\n"
            + "X-Token: abc");
    }

    [Fact]
    public void ConvertDoubleQuotedArgumentsWithEscapes()
    {
        string command = "curl \"https://example.com/api\" -H \"X-Test: a\\\"b\" -d \"{\\\"k\\\":\\\"v\\\"}\"";

        CurlConversionError error = CurlHelper.TryConvert(command, out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "POST /api HTTP/1.1\n"
            + "Host: example.com\n"
            + "X-Test: a\"b\n"
            + "Content-Type: application/x-www-form-urlencoded\n"
            + "Content-Length: 9\n\n"
            + "{\"k\":\"v\"}");
    }

    [Fact]
    public void ConvertUrlWithoutSchemeDefaultsToHttp()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl example.com", out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET / HTTP/1.1\n"
            + "Host: example.com");
    }

    [Fact]
    public void ConvertUrlWithNonDefaultPortKeepsPortInHostHeader()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl http://localhost:8080/api/v1", out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET /api/v1 HTTP/1.1\n"
            + "Host: localhost:8080");
    }

    [Fact]
    public void ConvertCommandWithCurlExecutablePath()
    {
        CurlConversionError error = CurlHelper.TryConvert("/usr/bin/curl https://example.com/status", out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "GET /status HTTP/1.1\n"
            + "Host: example.com");
    }

    [Fact]
    public void ConvertRawDataKeepsAtSign()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com/api --data-raw '@not-a-file'", out string request, out _);

        error.Should().Be(CurlConversionError.None);
        request.Should().Be(
            "POST /api HTTP/1.1\n"
            + "Host: example.com\n"
            + "Content-Type: application/x-www-form-urlencoded\n"
            + "Content-Length: 11\n\n"
            + "@not-a-file");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyInputReturnsEmptyError(string input)
    {
        CurlConversionError error = CurlHelper.TryConvert(input, out string request, out _);

        error.Should().Be(CurlConversionError.Empty);
        request.Should().BeEmpty();
    }

    [Fact]
    public void NonCurlCommandReturnsInvalidCommandError()
    {
        CurlConversionError error = CurlHelper.TryConvert("wget https://example.com", out string request, out string detail);

        error.Should().Be(CurlConversionError.InvalidCommand);
        detail.Should().Be("wget");
        request.Should().BeEmpty();
    }

    [Fact]
    public void UnterminatedQuoteReturnsErrorWithPosition()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl 'https://example.com/api", out string request, out string detail);

        error.Should().Be(CurlConversionError.UnterminatedQuote);
        detail.Should().Be("5");
        request.Should().BeEmpty();
    }

    [Fact]
    public void MissingOptionValueReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com -H", out string request, out string detail);

        error.Should().Be(CurlConversionError.MissingValue);
        detail.Should().Be("-H");
        request.Should().BeEmpty();
    }

    [Fact]
    public void MissingUrlReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl -X POST", out string request, out _);

        error.Should().Be(CurlConversionError.MissingUrl);
        request.Should().BeEmpty();
    }

    [Fact]
    public void MultipleUrlsReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com https://example.org", out string request, out string detail);

        error.Should().Be(CurlConversionError.MultipleUrls);
        detail.Should().Be("https://example.org");
        request.Should().BeEmpty();
    }

    [Fact]
    public void InvalidHeaderReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com -H 'Accept'", out string request, out string detail);

        error.Should().Be(CurlConversionError.InvalidHeader);
        detail.Should().Be("Accept");
        request.Should().BeEmpty();
    }

    [Fact]
    public void UnsupportedOptionReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com -F 'file=@a.txt'", out string request, out string detail);

        error.Should().Be(CurlConversionError.UnsupportedOption);
        detail.Should().Be("-F");
        request.Should().BeEmpty();
    }

    [Fact]
    public void DataFromFileReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com -d @payload.json", out string request, out string detail);

        error.Should().Be(CurlConversionError.UnsupportedFileReference);
        detail.Should().Be("@payload.json");
        request.Should().BeEmpty();
    }

    [Fact]
    public void DataUrlEncodedFromFileReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl https://example.com --data-urlencode 'name@payload.txt'", out string request, out string detail);

        error.Should().Be(CurlConversionError.UnsupportedFileReference);
        detail.Should().Be("name@payload.txt");
        request.Should().BeEmpty();
    }

    [Fact]
    public void UnsupportedSchemeReturnsError()
    {
        CurlConversionError error = CurlHelper.TryConvert("curl ftp://example.com/file", out string request, out string detail);

        error.Should().Be(CurlConversionError.UnsupportedUrl);
        detail.Should().Be("ftp://example.com/file");
        request.Should().BeEmpty();
    }
}
