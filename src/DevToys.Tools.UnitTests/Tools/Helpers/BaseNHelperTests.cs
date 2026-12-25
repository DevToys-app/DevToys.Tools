using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class BaseNHelperTests
{
    [Theory]
    [InlineData("f", "Base16", "66")]
    [InlineData("foobar", "Base16", "666F6F626172")]
    [InlineData("Hello, World!", "Base16", "48656C6C6F2C20576F726C6421")]
    [InlineData("你好", "Base16", "E4BDA0E5A5BD")]
    [InlineData(" ", "Base16", "20")]
    [InlineData("f", "Base32", "MY======")]
    [InlineData("fo", "Base32", "MZXQ====")]
    [InlineData("foo", "Base32", "MZXW6===")]
    [InlineData("foob", "Base32", "MZXW6YQ=")]
    [InlineData("fooba", "Base32", "MZXW6YTB")]
    [InlineData("foobar", "Base32", "MZXW6YTBOI======")]
    [InlineData("hello", "Base32", "NBSWY3DP")]
    [InlineData("你好", "Base32", "4S62BZNFXU======")]
    [InlineData("f", "Base36", "2u")]
    [InlineData("foobar", "Base36", "13x8yd7ywi")]
    [InlineData("hello world", "Base36", "fuvrsivvnfrbjwajo")]
    [InlineData("你好", "Base36", "2h5exfqm65")]
    [InlineData("f", "Base58", "2m")]
    [InlineData("foobar", "Base58", "t1Zv2yaZ")]
    [InlineData("hello world", "Base58", "StV1DL6CwTryKyV")]
    [InlineData("Hello World", "Base58", "JxF12TrwUP45BMd")]
    [InlineData("你好", "Base58", "2xuZUfBKa")]
    [InlineData("f", "Base64", "Zg==")]
    [InlineData("fo", "Base64", "Zm8=")]
    [InlineData("foo", "Base64", "Zm9v")]
    [InlineData("foob", "Base64", "Zm9vYg==")]
    [InlineData("fooba", "Base64", "Zm9vYmE=")]
    [InlineData("foobar", "Base64", "Zm9vYmFy")]
    [InlineData("你好", "Base64", "5L2g5aW9")]
    [InlineData("f", "Base85", "W&")]
    [InlineData("fo", "Base85", "W^V")]
    [InlineData("foo", "Base85", "W^Zo")]
    [InlineData("foob", "Base85", "W^Zp|")]
    [InlineData("fooba", "Base85", "W^Zp|VE")]
    [InlineData("foobar", "Base85", "W^Zp|VR8")]
    [InlineData("hello", "Base85", "Xk~0{Zv")]
    [InlineData("Hello World", "Base85", "NM&qnZy;B1a%^M")]
    [InlineData("你好", "Base85", "<h`KfrM&")]
    public void TryEncode_KnownVectors(string input, string formatName, string expected)
    {
        BaseNumber format = Enum.Parse<BaseNumber>(formatName);

        BaseNError error = BaseNHelper.TryEncode(input, format, out string output);

        error.Should().Be(BaseNError.None);
        output.Should().Be(expected);
    }

    [Fact]
    public void TryEncode_LeadingZeroBytes()
    {
        BaseNHelper.TryEncode("\0\n", BaseNumber.Base32, out string base32).Should().Be(BaseNError.None);
        base32.Should().Be("AAFA====");

        BaseNHelper.TryEncode("\0\n", BaseNumber.Base36, out string base36).Should().Be(BaseNError.None);
        base36.Should().Be("0a");

        BaseNHelper.TryEncode("\0a", BaseNumber.Base36, out string base36b).Should().Be(BaseNError.None);
        base36b.Should().Be("02p");

        BaseNHelper.TryEncode("\0\0", BaseNumber.Base36, out string base36c).Should().Be(BaseNError.None);
        base36c.Should().Be("00");

        BaseNHelper.TryEncode("\0\n", BaseNumber.Base58, out string base58).Should().Be(BaseNError.None);
        base58.Should().Be("1B");

        BaseNHelper.TryEncode("\0a", BaseNumber.Base58, out string base58b).Should().Be(BaseNError.None);
        base58b.Should().Be("12g");

        BaseNHelper.TryEncode("\0\0", BaseNumber.Base58, out string base58c).Should().Be(BaseNError.None);
        base58c.Should().Be("11");

        BaseNHelper.TryEncode("\0\n", BaseNumber.Base85, out string base85).Should().Be(BaseNError.None);
        base85.Should().Be("015");

        BaseNHelper.TryEncode("\0\0", BaseNumber.Base85, out string base85b).Should().Be(BaseNError.None);
        base85b.Should().Be("000");
    }

    [Fact]
    public void TryEncode_EmptyOrNull_ReturnsEmpty()
    {
        BaseNHelper.TryEncode(null, BaseNumber.Base16, out string nullOutput).Should().Be(BaseNError.Empty);
        nullOutput.Should().BeNull();

        BaseNHelper.TryEncode(string.Empty, BaseNumber.Base32, out string emptyOutput).Should().Be(BaseNError.Empty);
        emptyOutput.Should().BeNull();

        BaseNHelper.TryEncode(string.Empty, BaseNumber.Base64, out string emptyOutput2).Should().Be(BaseNError.Empty);
        emptyOutput2.Should().BeNull();

        BaseNHelper.TryEncode(string.Empty, BaseNumber.Base85, out string emptyOutput3).Should().Be(BaseNError.Empty);
        emptyOutput3.Should().BeNull();
    }

    [Theory]
    [InlineData("666f6f626172", "Base16", "foobar")]
    [InlineData(" 66 6F\n6F62\t6172 ", "Base16", "foobar")]
    [InlineData("MZXW6YTBOI======", "Base32", "foobar")]
    [InlineData("mzxw6ytboi======", "Base32", "foobar")]
    [InlineData("MZXW 6YTB OI== ====", "Base32", "foobar")]
    [InlineData("MZXW6YTBOI", "Base32", "foobar")]
    [InlineData("MY", "Base32", "f")]
    [InlineData("MZ", "Base32", "f")]
    [InlineData("5pzcszu7", "Base36", "hello")]
    [InlineData("5PZCSZU7", "Base36", "hello")]
    [InlineData("13x8yd7ywi", "Base36", "foobar")]
    [InlineData("02p", "Base36", "\0a")]
    [InlineData("StV1DL6CwTryKyV", "Base58", "hello world")]
    [InlineData("t1Zv2yaZ", "Base58", "foobar")]
    [InlineData("1B", "Base58", "\0\n")]
    [InlineData("11", "Base58", "\0\0")]
    [InlineData("Zm9vYmFy", "Base64", "foobar")]
    [InlineData("Zm9v\nYmFy", "Base64", "foobar")]
    [InlineData("Zg", "Base64", "f")]
    [InlineData("Zm8", "Base64", "fo")]
    [InlineData("Zm9vYg==", "Base64", "foob")]
    [InlineData("W^Zp|VR8", "Base85", "foobar")]
    [InlineData("W^Zp|VE", "Base85", "fooba")]
    [InlineData("Xk~0{Zv", "Base85", "hello")]
    [InlineData("000", "Base85", "\0\0")]
    [InlineData("015", "Base85", "\0\n")]
    [InlineData("<h`KfrM&", "Base85", "你好")]
    public void TryDecode_KnownVectors(string input, string formatName, string expected)
    {
        BaseNumber format = Enum.Parse<BaseNumber>(formatName);

        BaseNError error = BaseNHelper.TryDecode(input, format, out string output, out string errorDetail);

        error.Should().Be(BaseNError.None);
        output.Should().Be(expected);
        errorDetail.Should().BeNull();
    }

    [Theory]
    [InlineData("GG", "Base16", "InvalidCharacter", "\"G\" at position 1")]
    [InlineData("666G", "Base16", "InvalidCharacter", "\"G\" at position 4")]
    [InlineData("ABC", "Base16", "InvalidLength", null)]
    [InlineData("MZXW6YTB!", "Base32", "InvalidCharacter", "\"!\" at position 9")]
    [InlineData("M", "Base32", "InvalidLength", null)]
    [InlineData("MZX", "Base32", "InvalidLength", null)]
    [InlineData("MZ=X", "Base32", "InvalidLength", null)]
    [InlineData("MZXW6Y===", "Base32", "InvalidLength", null)]
    [InlineData("MZXW6====", "Base32", "InvalidLength", null)]
    [InlineData("========", "Base32", "InvalidLength", null)]
    [InlineData("abc-", "Base36", "InvalidCharacter", "\"-\" at position 4")]
    [InlineData("0", "Base58", "InvalidCharacter", "\"0\" at position 1")]
    [InlineData("StV1DL6CwTryKyV!", "Base58", "InvalidCharacter", "\"!\" at position 16")]
    [InlineData("*", "Base64", "InvalidCharacter", "\"*\" at position 1")]
    [InlineData("Zm=9", "Base64", "InvalidLength", null)]
    [InlineData("Zg=", "Base64", "InvalidLength", null)]
    [InlineData("Zm9vY", "Base64", "InvalidLength", null)]
    [InlineData("====", "Base64", "InvalidLength", null)]
    [InlineData("0000,", "Base85", "InvalidCharacter", "\",\" at position 5")]
    [InlineData("0", "Base85", "InvalidLength", null)]
    [InlineData("000000", "Base85", "InvalidLength", null)]
    [InlineData("~~~~~", "Base85", "InvalidValue", "\"~~~~~\"")]
    [InlineData("FF", "Base16", "InvalidUtf8", null)]
    [InlineData("C328", "Base16", "InvalidUtf8", null)]
    [InlineData("74======", "Base32", "InvalidUtf8", null)]
    [InlineData("73", "Base36", "InvalidUtf8", null)]
    [InlineData("5Q", "Base58", "InvalidUtf8", null)]
    [InlineData("/w==", "Base64", "InvalidUtf8", null)]
    [InlineData("{{", "Base85", "InvalidUtf8", null)]
    public void TryDecode_InvalidInput(string input, string formatName, string expectedErrorName, string expectedDetail)
    {
        BaseNumber format = Enum.Parse<BaseNumber>(formatName);

        BaseNError error = BaseNHelper.TryDecode(input, format, out string output, out string errorDetail);

        error.Should().Be(Enum.Parse<BaseNError>(expectedErrorName));
        output.Should().BeNull();
        errorDetail.Should().Be(expectedDetail);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void TryDecode_EmptyOrWhitespaceOnly_ReturnsEmpty(string input)
    {
        BaseNError error = BaseNHelper.TryDecode(input, BaseNumber.Base64, out string output, out string errorDetail);

        error.Should().Be(BaseNError.Empty);
        output.Should().BeNull();
        errorDetail.Should().BeNull();
    }

    [Theory]
    [InlineData("Base16")]
    [InlineData("Base32")]
    [InlineData("Base36")]
    [InlineData("Base58")]
    [InlineData("Base64")]
    [InlineData("Base85")]
    public void EncodeThenDecode_RoundTrips(string formatName)
    {
        BaseNumber format = Enum.Parse<BaseNumber>(formatName);
        string[] samples =
        [
            "Hello, World!",
            "你好，世界",
            "Hello, 世界! 🌍\nline2",
            "\0\nabc",
            "a",
            "ab",
            "abc",
            "abcd",
            "abcde",
            " "
        ];

        foreach (string sample in samples)
        {
            BaseNError encodeError = BaseNHelper.TryEncode(sample, format, out string encoded);
            encodeError.Should().Be(BaseNError.None);
            encoded.Should().NotBeNullOrEmpty();

            BaseNError decodeError = BaseNHelper.TryDecode(encoded, format, out string decoded, out string errorDetail);
            decodeError.Should().Be(BaseNError.None);
            errorDetail.Should().BeNull();
            decoded.Should().Be(sample);
        }
    }
}
