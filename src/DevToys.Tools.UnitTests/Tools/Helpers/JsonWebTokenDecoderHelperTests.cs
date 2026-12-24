using System.Text;
using DevToys.Tools.Helpers;
using DevToys.Tools.Helpers.JsonWebToken;
using DevToys.Tools.Models;
using Microsoft.Extensions.Logging;
using static DevToys.UnitTests.Tools.Helpers.JsonWebTokenEncoderDecoderDataProvider;

namespace DevToys.UnitTests.Tools.Helpers;

public class JsonWebTokenDecoderHelperTests
{
    private readonly ILogger _logger;

    public JsonWebTokenDecoderHelperTests()
    {
        _logger = new MockILogger();
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid parameters should throw argument exception")]
    public async Task DecodeTokenWithInvalidParametersShouldThrowArgumentException()
    {
        Func<Task> result = () => JsonWebTokenDecoderHelper.DecodeTokenAsync(null, null, _logger, CancellationToken.None).AsTask();

        await result.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Token should return false")]
    public async Task DecodeTokenWithInvalidTokenShouldReturnError()
    {
        var decodeParameters = new DecoderParameters();
        var tokenParameters = new TokenParameters
        {
            Token = "eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ"
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Public Key should return false")]
    public async Task DecodeTokenWithInvalidPublicKeyShouldReturnError()
    {
        string tokenContent = await GetToken(JsonWebTokenAlgorithm.RS256);

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateIssuersSigningKey = true,
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            TokenAlgorithm = JsonWebTokenAlgorithm.RS256
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Signature should return false")]
    public async Task DecodeTokenWithInvalidSignatureShouldReturnError()
    {
        string tokenContent = await GetToken(JsonWebTokenAlgorithm.HS256);

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateIssuersSigningKey = true,
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Issuers should return false")]
    public async Task DecodeTokenWithInvalidIssuersShouldReturnError()
    {
        string tokenContent = await GetToken(JsonWebTokenAlgorithm.HS256);
        string signatureContent = await GetSharedAlgorithmFile(JsonWebTokenAlgorithm.HS256, "Signature.txt");

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateIssuers = true
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            Signature = signatureContent
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Audiences should return false")]
    public async Task DecodeTokenWithInvalidAudiencesShouldReturnError()
    {
        string tokenContent = await GetToken(JsonWebTokenAlgorithm.HS256);
        string signatureContent = await GetSharedAlgorithmFile(JsonWebTokenAlgorithm.HS256, "Signature.txt");

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateAudiences = true
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            Signature = signatureContent
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Fact(DisplayName = "Decode Json Web Token with Invalid Expired Lifetime should return false")]
    public async Task DecodeTokenWithInvalidExpiredLifetimeShouldReturnError()
    {
        string tokenContent = await GetToken(JsonWebTokenAlgorithm.HS256);
        string signatureContent = await GetSharedAlgorithmFile(JsonWebTokenAlgorithm.HS256, "Signature.txt");

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateLifetime = true
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            Signature = signatureContent
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);
        result.Severity.Should().Be(ResultInfoSeverity.Error);
    }

    [Theory(DisplayName = "Decode Asymmetric Algorithms Public Key Json Web Token with Valid Token and valid parameters should return decoded token")]
    [MemberData(nameof(AsymmetricAlgorithms), MemberType = typeof(JsonWebTokenEncoderDecoderDataProvider))]
    internal async Task DecodeAsymmetricAlgorithmsPublicKeyTokenWithValidTokenAndValidParametersShouldReturnDecodedToken(JsonWebTokenAlgorithm algorithm)
    {
        string headerContent = await GetHeader(algorithm);
        string payloadContent = await GetToolFile("ComplexPayload.json");
        string tokenContent = await GetToken(algorithm);
        string publicKeyContent = await GetSigningKey(algorithm, "PublicKey.txt");

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateIssuersSigningKey = true,
            ValidateIssuers = true,
            ValidateAudiences = true
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            TokenAlgorithm = algorithm,
            PublicKey = publicKeyContent,
            Issuers = ["DevToys"],
            Audiences = ["DevToys"]
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            new MockILogger(), CancellationToken.None);

        result.ErrorMessage.Should().BeNull();
        result.Severity.Should().Be(ResultInfoSeverity.Success);
        result.Data.Should().NotBeNull();
        JsonWebTokenResult tokenResult = result.Data;
        tokenResult.Header.Should().NotBeNull();
        tokenResult.Payload.Should().NotBeNull();

        ResultInfo<string> formattedHeader = await GetFormattedDataAsync(headerContent);
        ResultInfo<string> formattedPayload = await GetFormattedDataAsync(payloadContent);

        tokenResult.Header.Should().Be(formattedHeader.Data);
        tokenResult.Payload.Should().Be(formattedPayload.Data);
    }

    [Theory(DisplayName = "Decode HS* Json Web Token with Valid Token and valid parameters should return decoded token")]
    [InlineData(JsonWebTokenAlgorithm.HS256)]
    [InlineData(JsonWebTokenAlgorithm.HS384)]
    [InlineData(JsonWebTokenAlgorithm.HS512)]
    internal async Task DecodeHSTokenWithValidTokenAndValidParametersShouldReturnDecodedToken(JsonWebTokenAlgorithm algorithm)
    {
        string headerContent = await GetHeader(algorithm);
        string payloadContent = await GetToolFile("ComplexPayload.json");

        string tokenContent = await GetToken(algorithm);
        string signatureContent = await GetSharedAlgorithmFile(algorithm, "Signature.txt");

        var decodeParameters = new DecoderParameters()
        {
            ValidateSignature = true,
            ValidateIssuersSigningKey = true,
            ValidateIssuers = true,
            ValidateAudiences = true
        };
        var tokenParameters = new TokenParameters
        {
            Token = tokenContent,
            TokenAlgorithm = algorithm,
            Signature = signatureContent,
            Issuers = ["DevToys"],
            Audiences = ["DevToys"]
        };

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            decodeParameters,
            tokenParameters,
            _logger,
            CancellationToken.None);

        result.ErrorMessage.Should().BeNull();
        result.Severity.Should().Be(ResultInfoSeverity.Success);
        result.Data.Should().NotBeNull();
        JsonWebTokenResult tokenResult = result.Data;
        tokenResult.Header.Should().NotBeNull();
        tokenResult.Payload.Should().NotBeNull();
        tokenResult.Signature.Should().NotBeNull();

        ResultInfo<string> formattedHeader = await GetFormattedDataAsync(headerContent);
        ResultInfo<string> formattedPayload = await GetFormattedDataAsync(payloadContent);

        tokenResult.Header.Should().Be(formattedHeader.Data);
        tokenResult.Payload.Should().Be(formattedPayload.Data);
    }

    [Fact(DisplayName = "Decode Json Web Token with millisecond date claims should succeed and format them as dates")]
    public async Task DecodeTokenWithMillisecondDateClaimsShouldSucceedAndFormatThem()
    {
        // Same shape as the token reported in DevToys-app/DevToys#1479: iat/exp are emitted in milliseconds.
        const string payload = """{"iss":"sso","iat":1734444210991,"exp":1734530610991,"name":"John Doe"}""";
        string token = CreateUnsignedToken(payload);

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            new DecoderParameters(),
            new TokenParameters { Token = token },
            _logger,
            CancellationToken.None);

        result.Severity.Should().Be(ResultInfoSeverity.Success);
        result.Data.Should().NotBeNull();
        result.Data!.Payload.Should().Contain("1734444210991");
        result.Data.PayloadClaims.Should().ContainSingle(claim => claim.Key == "iat")
            .Which.FormattedValue.Should().Be($"{DateTimeOffset.FromUnixTimeMilliseconds(1734444210991).ToLocalTime()} (1734444210991)");
        result.Data.PayloadClaims.Should().ContainSingle(claim => claim.Key == "exp")
            .Which.FormattedValue.Should().Be($"{DateTimeOffset.FromUnixTimeMilliseconds(1734530610991).ToLocalTime()} (1734530610991)");
        result.Data.PayloadClaims.Should().ContainSingle(claim => claim.Key == "name" && claim.FormattedValue == null);
    }

    [Fact(DisplayName = "Decode Json Web Token with second date claims should keep formatting them as seconds")]
    public async Task DecodeTokenWithSecondDateClaimsShouldFormatThemAsSeconds()
    {
        const string payload = """{"iat":1711862568}""";
        string token = CreateUnsignedToken(payload);

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            new DecoderParameters(),
            new TokenParameters { Token = token },
            _logger,
            CancellationToken.None);

        result.Severity.Should().Be(ResultInfoSeverity.Success);
        result.Data.Should().NotBeNull();
        result.Data!.PayloadClaims.Should().ContainSingle(claim => claim.Key == "iat")
            .Which.FormattedValue.Should().Be($"{DateTimeOffset.FromUnixTimeSeconds(1711862568).ToLocalTime()} (1711862568)");
    }

    [Fact(DisplayName = "Decode Json Web Token with out-of-range date claims should still succeed without formatting them")]
    public async Task DecodeTokenWithOutOfRangeDateClaimsShouldSucceedWithoutFormattingThem()
    {
        const string payload = """{"iat":999999999999999999}""";
        string token = CreateUnsignedToken(payload);

        ResultInfo<JsonWebTokenResult, ResultInfoSeverity> result = await JsonWebTokenDecoderHelper.DecodeTokenAsync(
            new DecoderParameters(),
            new TokenParameters { Token = token },
            _logger,
            CancellationToken.None);

        result.Severity.Should().Be(ResultInfoSeverity.Success);
        result.Data.Should().NotBeNull();
        result.Data!.Payload.Should().Contain("999999999999999999");
        result.Data.PayloadClaims.Should().ContainSingle(claim => claim.Key == "iat" && claim.Value == "999999999999999999" && claim.FormattedValue == null);
    }

    private static string CreateUnsignedToken(string payloadJson)
    {
        static string Base64UrlEncode(string value)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(value)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        return $"{Base64UrlEncode("""{"alg":"HS256","typ":"JWT"}""")}.{Base64UrlEncode(payloadJson)}.signature";
    }

    private Task<ResultInfo<string>> GetFormattedDataAsync(string rawData) => JsonHelper.FormatAsync(
        rawData,
        Indentation.TwoSpaces,
        false,
        _logger,
        CancellationToken.None);
}
