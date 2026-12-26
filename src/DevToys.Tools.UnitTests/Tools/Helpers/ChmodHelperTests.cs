using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class ChmodHelperTests
{
    [Theory]
    [InlineData(false, false, false, 0)]
    [InlineData(false, false, true, 1)]
    [InlineData(false, true, false, 2)]
    [InlineData(false, true, true, 3)]
    [InlineData(true, false, false, 4)]
    [InlineData(true, false, true, 5)]
    [InlineData(true, true, false, 6)]
    [InlineData(true, true, true, 7)]
    public void GetDigitComputesTheOctalDigit(bool read, bool write, bool execute, int expected)
    {
        ChmodHelper.GetDigit(read, write, execute).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, false, false, false)]
    [InlineData(1, false, false, true)]
    [InlineData(2, false, true, false)]
    [InlineData(3, false, true, true)]
    [InlineData(4, true, false, false)]
    [InlineData(5, true, false, true)]
    [InlineData(6, true, true, false)]
    [InlineData(7, true, true, true)]
    public void PermissionFlagsAreDecodedFromTheDigit(int digit, bool read, bool write, bool execute)
    {
        ChmodHelper.IsReadSet(digit).Should().Be(read);
        ChmodHelper.IsWriteSet(digit).Should().Be(write);
        ChmodHelper.IsExecuteSet(digit).Should().Be(execute);
    }

    [Theory]
    [InlineData(7, 5, 1, "751")]
    [InlineData(6, 4, 4, "644")]
    [InlineData(7, 7, 7, "777")]
    [InlineData(0, 0, 0, "000")]
    [InlineData(2, 3, 4, "234")]
    public void ToOctalBuildsThreeDigitMode(int owner, int group, int other, string expected)
    {
        ChmodHelper.ToOctal(owner, group, other).Should().Be(expected);
    }

    [Theory]
    [InlineData(-1, 4, 4)]
    [InlineData(8, 4, 4)]
    [InlineData(4, -1, 4)]
    [InlineData(4, 8, 4)]
    [InlineData(4, 4, -1)]
    [InlineData(4, 4, 8)]
    public void ToOctalRejectsDigitsOutsideZeroToSeven(int owner, int group, int other)
    {
        Action act = () => ChmodHelper.ToOctal(owner, group, other);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0, "---")]
    [InlineData(1, "--x")]
    [InlineData(2, "-w-")]
    [InlineData(3, "-wx")]
    [InlineData(4, "r--")]
    [InlineData(5, "r-x")]
    [InlineData(6, "rw-")]
    [InlineData(7, "rwx")]
    public void ToSymbolicFormatsSingleDigit(int digit, string expected)
    {
        ChmodHelper.ToSymbolic(digit).Should().Be(expected);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public void ToSymbolicRejectsDigitsOutsideZeroToSeven(int digit)
    {
        Action act = () => ChmodHelper.ToSymbolic(digit);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(7, 5, 1, "rwxr-x--x")]
    [InlineData(6, 4, 4, "rw-r--r--")]
    [InlineData(7, 7, 7, "rwxrwxrwx")]
    [InlineData(0, 0, 0, "---------")]
    [InlineData(4, 2, 1, "r---w---x")]
    public void ToSymbolicBuildsNineCharacterMode(int owner, int group, int other, string expected)
    {
        ChmodHelper.ToSymbolic(owner, group, other).Should().Be(expected);
    }

    [Theory]
    [InlineData(7, 5, 1, "chmod 751")]
    [InlineData(6, 4, 4, "chmod 644")]
    [InlineData(0, 0, 0, "chmod 000")]
    public void ToCommandBuildsChmodCommand(int owner, int group, int other, string expected)
    {
        ChmodHelper.ToCommand(owner, group, other).Should().Be(expected);
    }

    [Theory]
    [InlineData("755", 7, 5, 5)]
    [InlineData("751", 7, 5, 1)]
    [InlineData("644", 6, 4, 4)]
    [InlineData("000", 0, 0, 0)]
    [InlineData("777", 7, 7, 7)]
    [InlineData("024", 0, 2, 4)]
    [InlineData("0755", 7, 5, 5)]
    [InlineData("0000", 0, 0, 0)]
    [InlineData("  755  ", 7, 5, 5)]
    [InlineData("\t640\n", 6, 4, 0)]
    [InlineData("chmod 751", 7, 5, 1)]
    [InlineData("CHMOD 640", 6, 4, 0)]
    [InlineData("chmod   751", 7, 5, 1)]
    [InlineData("Chmod\t755", 7, 5, 5)]
    [InlineData("rwxr-x--x", 7, 5, 1)]
    [InlineData("rw-r--r--", 6, 4, 4)]
    [InlineData("---------", 0, 0, 0)]
    [InlineData("rwxrwxrwx", 7, 7, 7)]
    [InlineData("--x-w-r--", 1, 2, 4)]
    [InlineData("  rw-rw-rw-  ", 6, 6, 6)]
    [InlineData("chmod rwxr-x--x", 7, 5, 1)]
    public void TryParseAcceptsOctalAndSymbolicModes(string input, int owner, int group, int other)
    {
        bool result = ChmodHelper.TryParse(input, out int actualOwner, out int actualGroup, out int actualOther, out ChmodHelper.ChmodParseError error);

        result.Should().BeTrue();
        error.Should().Be(ChmodHelper.ChmodParseError.None);
        actualOwner.Should().Be(owner);
        actualGroup.Should().Be(group);
        actualOther.Should().Be(other);
    }

    [Theory]
    [InlineData(null, (int)ChmodHelper.ChmodParseError.Empty)]
    [InlineData("", (int)ChmodHelper.ChmodParseError.Empty)]
    [InlineData("   ", (int)ChmodHelper.ChmodParseError.Empty)]
    [InlineData("chmod", (int)ChmodHelper.ChmodParseError.Empty)]
    [InlineData("chmod ", (int)ChmodHelper.ChmodParseError.Empty)]
    [InlineData("7", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("75", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("75555", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("rwx", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("rwxr-x", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("rwxr-xr-x-", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("chmod rwxr-x", (int)ChmodHelper.ChmodParseError.InvalidLength)]
    [InlineData("758", (int)ChmodHelper.ChmodParseError.InvalidOctalDigit)]
    [InlineData("789", (int)ChmodHelper.ChmodParseError.InvalidOctalDigit)]
    [InlineData("0789", (int)ChmodHelper.ChmodParseError.InvalidOctalDigit)]
    [InlineData("9999", (int)ChmodHelper.ChmodParseError.InvalidOctalDigit)]
    [InlineData("4755", (int)ChmodHelper.ChmodParseError.SpecialBitsNotSupported)]
    [InlineData("7555", (int)ChmodHelper.ChmodParseError.SpecialBitsNotSupported)]
    [InlineData("1755", (int)ChmodHelper.ChmodParseError.SpecialBitsNotSupported)]
    [InlineData("abc", (int)ChmodHelper.ChmodParseError.InvalidFormat)]
    [InlineData("75a", (int)ChmodHelper.ChmodParseError.InvalidFormat)]
    [InlineData("RWXr-xr-x", (int)ChmodHelper.ChmodParseError.InvalidFormat)]
    [InlineData("755755755", (int)ChmodHelper.ChmodParseError.InvalidFormat)]
    [InlineData("xrwxrwxrw", (int)ChmodHelper.ChmodParseError.InvalidSymbolicFormat)]
    [InlineData("-xwr-xr-x", (int)ChmodHelper.ChmodParseError.InvalidSymbolicFormat)]
    [InlineData("rwxrwxr-w", (int)ChmodHelper.ChmodParseError.InvalidSymbolicFormat)]
    public void TryParseReportsInvalidModes(string input, int expectedError)
    {
        bool result = ChmodHelper.TryParse(input, out int owner, out int group, out int other, out ChmodHelper.ChmodParseError error);

        result.Should().BeFalse();
        ((int)error).Should().Be(expectedError);
        owner.Should().Be(0);
        group.Should().Be(0);
        other.Should().Be(0);
    }

    [Fact]
    public void ParsedModesRoundTripToCanonicalOutput()
    {
        ChmodHelper.TryParse("rwxr-x--x", out int owner, out int group, out int other, out _).Should().BeTrue();

        ChmodHelper.ToOctal(owner, group, other).Should().Be("751");
        ChmodHelper.ToSymbolic(owner, group, other).Should().Be("rwxr-x--x");
        ChmodHelper.ToCommand(owner, group, other).Should().Be("chmod 751");
    }
}
