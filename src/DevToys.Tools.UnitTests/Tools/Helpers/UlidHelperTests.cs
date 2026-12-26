using System.Text.RegularExpressions;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class UlidHelperTests
{
    private const string CanonicalExample = "01ARZ3NDEKTSV4RRFFQ69G5FAV";
    private const string SecondCanonicalExample = "01BX5ZZKBKACTAV9WEVGEMMVRZ";
    private const string ZeroUlid = "00000000000000000000000000";
    private const string MaxUlid = "7ZZZZZZZZZZZZZZZZZZZZZZZZZ";
    private const string UlidPattern = "^[0-7][0-9A-HJKMNP-TV-Z]{25}$";

    [Fact]
    public void DecodeCanonicalExample()
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(CanonicalExample, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.Should().NotBeNull();
        result.TimestampMilliseconds.Should().Be(1469922850259L);
        result.TimestampUtc.Should().Be(new DateTimeOffset(2016, 7, 30, 23, 54, 10, 259, TimeSpan.Zero));
        result.RandomnessBase32.Should().Be("TSV4RRFFQ69G5FAV");
        result.RandomnessBase32.Should().Be(CanonicalExample.Substring(10));
        result.RandomnessHex.Should().Be("D6764C61EFB99302BD5B");
    }

    [Fact]
    public void DecodeSecondCanonicalExample()
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(SecondCanonicalExample, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(1508808576371L);
        result.TimestampUtc.Should().Be(new DateTimeOffset(2017, 10, 24, 1, 29, 36, 371, TimeSpan.Zero));
        result.RandomnessBase32.Should().Be("ACTAV9WEVGEMMVRZ");
        result.RandomnessHex.Should().Be("5334ADA78EDC1D4A6F1F");
    }

    [Fact]
    public void DecodeZeroUlid()
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(ZeroUlid, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(0L);
        result.TimestampUtc.Should().Be(new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero));
        result.RandomnessBase32.Should().Be("0000000000000000");
        result.RandomnessHex.Should().Be("00000000000000000000");
    }

    [Fact]
    public void DecodeMaxUlid()
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(MaxUlid, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(UlidHelper.MaxTimestampMilliseconds);
        result.TimestampMilliseconds.Should().Be(281474976710655L);
        result.TimestampUtc.Should().BeNull();
        result.RandomnessBase32.Should().Be("ZZZZZZZZZZZZZZZZ");
        result.RandomnessHex.Should().Be("FFFFFFFFFFFFFFFFFFFF");
    }

    [Theory]
    [InlineData("01arz3ndektsv4rrffq69g5fav")]
    [InlineData("oIarz3ndektsv4rrffq69g5fav")]
    [InlineData("OIARZ3NDEKTSV4RRFFQ69G5FAV")]
    [InlineData("0LARZ3NDEKTSV4RRFFQ69G5FAV")]
    public void DecodeIsCaseInsensitiveAndAcceptsCrockfordAliases(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(1469922850259L);
        result.RandomnessBase32.Should().Be("TSV4RRFFQ69G5FAV");
        result.RandomnessHex.Should().Be("D6764C61EFB99302BD5B");
    }

    [Fact]
    public void DecodeAcceptsLetterOAsZero()
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode("0000000000000000000000000O", out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(0L);
        result.RandomnessBase32.Should().Be("0000000000000000");
    }

    [Theory]
    [InlineData("  01ARZ3NDEKTSV4RRFFQ69G5FAV  ")]
    [InlineData("\t01ARZ3NDEKTSV4RRFFQ69G5FAV\n")]
    public void DecodeTrimsSurroundingWhitespace(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(1469922850259L);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void DecodeEmptyInput(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("01ARZ3NDEKTSV4RRFFQ69G5FA")]
    [InlineData("01ARZ3NDEKTSV4RRFFQ69G5FAV0")]
    [InlineData("01ARZ3NDEK")]
    [InlineData("0")]
    public void DecodeInvalidLength(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.InvalidLength);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("01ARZ3NDEKTSU4RRFFQ69G5FAV")]
    [InlineData("01ARZ3NDEKTS-4RRFFQ69G5FAV")]
    [InlineData("01ARZ3NDEKTS?4RRFFQ69G5FAV")]
    [InlineData("01ARZ3NDEKTS~4RRFFQ69G5FAV")]
    [InlineData("01ARZ3NDEKTS 4RRFFQ69G5FAV")]
    [InlineData("01ARZ3NDEKTSV4RRFFQ69G5FA_")]
    public void DecodeInvalidCharacter(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.InvalidCharacter);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("81ARZ3NDEKTSV4RRFFQ69G5FAV")]
    [InlineData("Z1ARZ3NDEKTSV4RRFFQ69G5FAV")]
    [InlineData("80000000000000000000000000")]
    public void DecodeOverflow(string input)
    {
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(input, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.Overflow);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData(1469922850259L, "D6764C61EFB99302BD5B", "01ARZ3NDEKTSV4RRFFQ69G5FAV")]
    [InlineData(1508808576371L, "5334ADA78EDC1D4A6F1F", "01BX5ZZKBKACTAV9WEVGEMMVRZ")]
    [InlineData(1700000000000L, "00010203040506070809", "01HF7YAT00000G40R40M30E209")]
    [InlineData(0L, "00000000000000000000", "00000000000000000000000000")]
    [InlineData(281474976710655L, "FFFFFFFFFFFFFFFFFFFF", "7ZZZZZZZZZZZZZZZZZZZZZZZZZ")]
    public void EncodeKnownVectors(long timestampMilliseconds, string randomnessHex, string expectedUlid)
    {
        byte[] randomness = Convert.FromHexString(randomnessHex);

        string ulid = UlidHelper.Encode(timestampMilliseconds, randomness);

        ulid.Should().Be(expectedUlid);
        Regex.IsMatch(ulid, UlidPattern).Should().BeTrue();
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(1700000000000L)]
    [InlineData(253402300799999L)]
    [InlineData(253402300800000L)]
    [InlineData(281474976710655L)]
    public void EncodeThenDecodeRoundTrips(long timestampMilliseconds)
    {
        byte[] randomness = Convert.FromHexString("00010203040506070809");

        string ulid = UlidHelper.Encode(timestampMilliseconds, randomness);
        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(ulid, out UlidDecodeResult result);

        error.Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().Be(timestampMilliseconds);
        result.RandomnessBase32.Should().Be("000G40R40M30E209");
        result.RandomnessHex.Should().Be("00010203040506070809");
    }

    [Fact]
    public void DecodeLastTimestampRepresentableAsUtc()
    {
        string ulid = UlidHelper.Encode(253402300799999L, new byte[10]);

        UlidHelper.TryDecode(ulid, out UlidDecodeResult result)
            .Should().Be(UlidHelper.UlidDecodeError.None);

        result.TimestampUtc.Should().Be(new DateTimeOffset(9999, 12, 31, 23, 59, 59, 999, TimeSpan.Zero));
    }

    [Fact]
    public void DecodeTimestampAfterYear9999HasNoUtcValue()
    {
        string ulid = UlidHelper.Encode(253402300800000L, new byte[10]);

        ulid.Should().Be("76EZ91ZQ000000000000000000");
        UlidHelper.TryDecode(ulid, out UlidDecodeResult result)
            .Should().Be(UlidHelper.UlidDecodeError.None);

        result.TimestampMilliseconds.Should().Be(253402300800000L);
        result.TimestampUtc.Should().BeNull();
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(281474976710656L)]
    public void EncodeRejectsOutOfRangeTimestamp(long timestampMilliseconds)
    {
        Action act = () => UlidHelper.Encode(timestampMilliseconds, new byte[10]);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(11)]
    public void EncodeRejectsWrongRandomnessLength(int length)
    {
        Action act = () => UlidHelper.Encode(1700000000000L, new byte[length]);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GenerateReturnsValidUlidForCurrentTime()
    {
        DateTimeOffset before = DateTimeOffset.UtcNow;
        string ulid = UlidHelper.Generate();
        DateTimeOffset after = DateTimeOffset.UtcNow;

        Regex.IsMatch(ulid, UlidPattern).Should().BeTrue();
        UlidHelper.TryDecode(ulid, out UlidDecodeResult result)
            .Should().Be(UlidHelper.UlidDecodeError.None);
        result.TimestampMilliseconds.Should().BeInRange(before.ToUnixTimeMilliseconds(), after.ToUnixTimeMilliseconds());
    }

    [Fact]
    public void GenerateManyUlidsAreUniqueAndStrictlyIncreasing()
    {
        string[] ulids = UlidHelper.Generate(200);

        ulids.Should().HaveCount(200);
        ulids.Should().OnlyHaveUniqueItems();
        for (int i = 0; i < ulids.Length; i++)
        {
            Regex.IsMatch(ulids[i], UlidPattern).Should().BeTrue();
            UlidHelper.TryDecode(ulids[i], out _).Should().Be(UlidHelper.UlidDecodeError.None);
            if (i > 0)
            {
                string.CompareOrdinal(ulids[i - 1], ulids[i]).Should().BeLessThan(0);
            }
        }
    }

    [Fact]
    public void GenerateWithSeedIncrementsRandomnessWithinTheSameMillisecond()
    {
        byte[] seed = Convert.FromHexString("00010203040506070809");

        string[] ulids = UlidHelper.Generate(3, 1700000000000L, seed);

        ulids.Should().Equal(
            "01HF7YAT00000G40R40M30E209",
            "01HF7YAT00000G40R40M30E20A",
            "01HF7YAT00000G40R40M30E20B");
        seed.Should().Equal(Convert.FromHexString("00010203040506070809"), "the seed should not be modified");
    }

    [Fact]
    public void GenerateWithSeedMovesToNextMillisecondWhenRandomnessOverflows()
    {
        byte[] seed = new byte[10];
        Array.Fill(seed, byte.MaxValue);

        string[] ulids = UlidHelper.Generate(2, 1700000000000L, seed);

        ulids[0].Should().Be("01HF7YAT00ZZZZZZZZZZZZZZZZ");
        string.CompareOrdinal(ulids[0], ulids[1]).Should().BeLessThan(0);
        UlidHelper.TryDecode(ulids[1], out UlidDecodeResult second)
            .Should().Be(UlidHelper.UlidDecodeError.None);
        second.TimestampMilliseconds.Should().Be(1700000000001L);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GenerateRejectsInvalidCount(int count)
    {
        Action act = () => UlidHelper.Generate(count);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void GenerateRejectsInvalidSeed()
    {
        Action wrongSeed = () => UlidHelper.Generate(2, 1700000000000L, new byte[9]);
        Action wrongTimestamp = () => UlidHelper.Generate(2, -1L, new byte[10]);

        wrongSeed.Should().Throw<ArgumentException>();
        wrongTimestamp.Should().Throw<ArgumentOutOfRangeException>();
    }
}
