using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class HexAsciiHelperTests
{
    [Theory(DisplayName = "Hex to text - valid inputs")]
    [InlineData("37303538", "7058")]
    [InlineData("37-30-35-38", "7058")]
    [InlineData("37 30 35 38", "7058")]
    [InlineData("37:30:35:38", "7058")]
    [InlineData("37,30,35,38", "7058")]
    [InlineData("37;30;35;38", "7058")]
    [InlineData("37_30_35_38", "7058")]
    [InlineData("0x37 0x30 0x35 0x38", "7058")]
    [InlineData("0X37-0X30-0X35-0X38", "7058")]
    [InlineData("37\r\n30\t35\n38", "7058")]
    [InlineData("  37303538  ", "7058")]
    [InlineData("48656C6C6F", "Hello")]
    [InlineData("68656c6c6f", "hello")]
    [InlineData("48656c6C6f", "Hello")]
    [InlineData("E4BDA0E5A5BD", "你好")]
    [InlineData("C3A9", "é")]
    [InlineData("F09F9880", "😀")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData("0x", "")]
    public void TryHexToTextWithValidInput(string input, string expected)
    {
        bool success = HexAsciiHelper.TryHexToText(input, out string result, out HexAsciiHelper.HexToTextError error);
        success.Should().BeTrue();
        result.Should().Be(expected);
        error.Should().Be(HexAsciiHelper.HexToTextError.None);
    }

    [Fact(DisplayName = "Hex to text - null input")]
    public void TryHexToTextWithNullInput()
    {
        bool success = HexAsciiHelper.TryHexToText(null, out string result, out HexAsciiHelper.HexToTextError error);
        success.Should().BeTrue();
        result.Should().BeEmpty();
        error.Should().Be(HexAsciiHelper.HexToTextError.None);
    }

    [Theory(DisplayName = "Hex to text - odd number of digits")]
    [InlineData("3")]
    [InlineData("373")]
    [InlineData("37-30-3")]
    [InlineData("ABC")]
    [InlineData("0x37 0x3")]
    public void TryHexToTextWithOddDigits(string input)
    {
        bool success = HexAsciiHelper.TryHexToText(input, out string result, out HexAsciiHelper.HexToTextError error);
        success.Should().BeFalse();
        result.Should().BeEmpty();
        error.Should().Be(HexAsciiHelper.HexToTextError.OddDigitCount);
    }

    [Theory(DisplayName = "Hex to text - invalid characters")]
    [InlineData("GG")]
    [InlineData("37ZZ")]
    [InlineData("0x37 0xG0")]
    [InlineData("37-30-35-3g")]
    [InlineData("not hex")]
    [InlineData("37/30/35/38")]
    public void TryHexToTextWithInvalidCharacters(string input)
    {
        bool success = HexAsciiHelper.TryHexToText(input, out string result, out HexAsciiHelper.HexToTextError error);
        success.Should().BeFalse();
        result.Should().BeEmpty();
        error.Should().Be(HexAsciiHelper.HexToTextError.InvalidCharacter);
    }

    [Theory(DisplayName = "Hex to text - invalid UTF-8")]
    [InlineData("FF")]
    [InlineData("80")]
    [InlineData("C328")]
    [InlineData("E4BDA0FF")]
    public void TryHexToTextWithInvalidUtf8(string input)
    {
        bool success = HexAsciiHelper.TryHexToText(input, out string result, out HexAsciiHelper.HexToTextError error);
        success.Should().BeFalse();
        result.Should().BeEmpty();
        error.Should().Be(HexAsciiHelper.HexToTextError.InvalidUtf8);
    }

    [Theory(DisplayName = "Text to hex - valid inputs")]
    [InlineData("7058", "37303538")]
    [InlineData("Hello", "48656C6C6F")]
    [InlineData("A", "41")]
    [InlineData("a", "61")]
    [InlineData(" ", "20")]
    [InlineData("你好", "E4BDA0E5A5BD")]
    [InlineData("é", "C3A9")]
    [InlineData("😀", "F09F9880")]
    [InlineData("7058\r\n", "373035380D0A")]
    [InlineData("", "")]
    public void TextToHexWithValidInput(string input, string expected)
    {
        HexAsciiHelper.TextToHex(input).Should().Be(expected);
    }

    [Fact(DisplayName = "Text to hex - null input")]
    public void TextToHexWithNullInput()
    {
        HexAsciiHelper.TextToHex(null).Should().BeEmpty();
    }

    [Theory(DisplayName = "Text round-trips through hex")]
    [InlineData("7058")]
    [InlineData("Hello, world!")]
    [InlineData("Line 1\nLine 2")]
    [InlineData("你好")]
    [InlineData("é😀")]
    public void TextRoundTripsThroughHex(string text)
    {
        string hex = HexAsciiHelper.TextToHex(text);

        bool success = HexAsciiHelper.TryHexToText(hex, out string result, out HexAsciiHelper.HexToTextError error);

        success.Should().BeTrue();
        error.Should().Be(HexAsciiHelper.HexToTextError.None);
        result.Should().Be(text);
    }

    [Fact(DisplayName = "Issue example round-trips in both directions")]
    public void IssueExampleRoundTrips()
    {
        HexAsciiHelper.TryHexToText("37-30-35-38", out string text, out _).Should().BeTrue();
        text.Should().Be("7058");
        HexAsciiHelper.TextToHex(text).Should().Be("37303538");
    }
}
