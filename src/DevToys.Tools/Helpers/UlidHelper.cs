using System;
using System.Security.Cryptography;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

/// <summary>
/// Generates and decodes ULIDs (Universally Unique Lexicographically Sortable Identifiers).
/// A ULID is a 128-bit identifier made of a 48-bit Unix timestamp in milliseconds followed by
/// 80 bits of randomness, encoded as 26 characters of Crockford's Base32.
/// </summary>
internal static class UlidHelper
{
    internal enum UlidDecodeError
    {
        None,
        Empty,
        InvalidLength,
        InvalidCharacter,
        Overflow
    }

    /// <summary>
    /// Number of characters in a canonical ULID.
    /// </summary>
    internal const int UlidLength = 26;

    /// <summary>
    /// Number of random bytes in a ULID (80 bits).
    /// </summary>
    internal const int RandomnessByteLength = 10;

    /// <summary>
    /// Largest timestamp that fits in the 48 timestamp bits: 2^48 - 1 milliseconds since the Unix epoch.
    /// </summary>
    internal const long MaxTimestampMilliseconds = 281474976710655L;

    private const string CrockfordAlphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
    private const int RandomnessBase32Length = 16;

    /// <summary>
    /// Largest Unix time in milliseconds that can be represented by <see cref="DateTimeOffset"/> (9999-12-31T23:59:59.999Z).
    /// </summary>
    private const long MaxRepresentableTimestampMilliseconds = 253402300799999L;

    internal static string Generate()
        => Encode(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), GetRandomBytes());

    /// <summary>
    /// Generates <paramref name="count"/> ULIDs that are strictly increasing: when the current millisecond
    /// does not change between two identifiers, the randomness is incremented by one as recommended by the ULID spec.
    /// </summary>
    internal static string[] Generate(int count)
        => Generate(count, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), GetRandomBytes());

    internal static string[] Generate(int count, long timestampMilliseconds, byte[] randomness)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "The number of ULIDs to generate must be at least 1.");
        }

        if (timestampMilliseconds < 0 || timestampMilliseconds > MaxTimestampMilliseconds)
        {
            throw new ArgumentOutOfRangeException(nameof(timestampMilliseconds), "The timestamp must be between 0 and 281474976710655 milliseconds.");
        }

        if (randomness is null || randomness.Length != RandomnessByteLength)
        {
            throw new ArgumentException("The randomness must be exactly 10 bytes long.", nameof(randomness));
        }

        long currentTimestamp = timestampMilliseconds;
        byte[] currentRandomness = (byte[])randomness.Clone();
        string[] result = new string[count];

        for (int i = 0; i < count; i++)
        {
            if (i > 0)
            {
                if (!TryIncrementRandomness(currentRandomness))
                {
                    if (currentTimestamp >= MaxTimestampMilliseconds)
                    {
                        throw new InvalidOperationException("The timestamp overflowed the 48 bits available in a ULID.");
                    }

                    currentTimestamp++;
                    currentRandomness = GetRandomBytes();
                }
            }

            result[i] = Encode(currentTimestamp, currentRandomness);
        }

        return result;
    }

    internal static string Encode(long timestampMilliseconds, ReadOnlySpan<byte> randomness)
    {
        if (timestampMilliseconds < 0 || timestampMilliseconds > MaxTimestampMilliseconds)
        {
            throw new ArgumentOutOfRangeException(nameof(timestampMilliseconds), "The timestamp must be between 0 and 281474976710655 milliseconds.");
        }

        if (randomness.Length != RandomnessByteLength)
        {
            throw new ArgumentException("The randomness must be exactly 10 bytes long.", nameof(randomness));
        }

        UInt128 value = (UInt128)(ulong)timestampMilliseconds << (8 * RandomnessByteLength);
        for (int i = 0; i < RandomnessByteLength; i++)
        {
            value |= (UInt128)randomness[i] << (8 * (RandomnessByteLength - 1 - i));
        }

        Span<char> chars = stackalloc char[UlidLength];
        for (int i = UlidLength - 1; i >= 0; i--)
        {
            chars[i] = CrockfordAlphabet[(int)(value & 0x1F)];
            value >>= 5;
        }

        return new string(chars);
    }

    /// <summary>
    /// Decodes a ULID. The input is trimmed and handled case-insensitively; the Crockford Base32 aliases
    /// (I and L for 1, O for 0) are accepted.
    /// </summary>
    internal static UlidDecodeError TryDecode(string? input, out UlidDecodeResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return UlidDecodeError.Empty;
        }

        string text = input.Trim();
        if (text.Length != UlidLength)
        {
            return UlidDecodeError.InvalidLength;
        }

        UInt128 value = 0;
        for (int i = 0; i < UlidLength; i++)
        {
            int digit = DecodeDigit(text[i]);
            if (digit < 0)
            {
                return UlidDecodeError.InvalidCharacter;
            }

            // The 2 most significant bits of the 130-bit Base32 value are padding and must be zero.
            if (i == 0 && digit > 7)
            {
                return UlidDecodeError.Overflow;
            }

            value = (value << 5) | (uint)digit;
        }

        long timestampMilliseconds = (long)(value >> (8 * RandomnessByteLength));
        UInt128 randomnessValue = value & (((UInt128)1 << (8 * RandomnessByteLength)) - 1);

        byte[] randomness = new byte[RandomnessByteLength];
        for (int i = RandomnessByteLength - 1; i >= 0; i--)
        {
            randomness[i] = (byte)(randomnessValue & 0xFF);
            randomnessValue >>= 8;
        }

        DateTimeOffset? timestampUtc = timestampMilliseconds <= MaxRepresentableTimestampMilliseconds
            ? DateTimeOffset.FromUnixTimeMilliseconds(timestampMilliseconds)
            : null;

        result = new UlidDecodeResult(
            timestampMilliseconds,
            timestampUtc,
            EncodeRandomness(randomness),
            Convert.ToHexString(randomness));

        return UlidDecodeError.None;
    }

    private static byte[] GetRandomBytes()
    {
        byte[] randomness = new byte[RandomnessByteLength];
        RandomNumberGenerator.Fill(randomness);
        return randomness;
    }

    private static bool TryIncrementRandomness(byte[] randomness)
    {
        for (int i = randomness.Length - 1; i >= 0; i--)
        {
            if (randomness[i] < byte.MaxValue)
            {
                randomness[i]++;
                return true;
            }

            randomness[i] = 0;
        }

        return false;
    }

    private static int DecodeDigit(char character)
    {
        char upperCharacter = char.ToUpperInvariant(character);

        if (upperCharacter == 'O')
        {
            return 0;
        }

        if (upperCharacter is 'I' or 'L')
        {
            return 1;
        }

        return CrockfordAlphabet.IndexOf(upperCharacter);
    }

    private static string EncodeRandomness(ReadOnlySpan<byte> randomness)
    {
        UInt128 value = 0;
        for (int i = 0; i < randomness.Length; i++)
        {
            value = (value << 8) | randomness[i];
        }

        Span<char> chars = stackalloc char[RandomnessBase32Length];
        for (int i = RandomnessBase32Length - 1; i >= 0; i--)
        {
            chars[i] = CrockfordAlphabet[(int)(value & 0x1F)];
            value >>= 5;
        }

        return new string(chars);
    }
}
