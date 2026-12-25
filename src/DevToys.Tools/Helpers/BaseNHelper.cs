using System.Globalization;
using System.Numerics;
using System.Text;

namespace DevToys.Tools.Helpers;

internal enum BaseNError
{
    None,
    Empty,
    InvalidCharacter,
    InvalidLength,
    InvalidValue,
    InvalidUtf8
}

internal enum BaseNumber
{
    Base16,
    Base32,
    Base36,
    Base58,
    Base64,
    Base85
}

/// <summary>
/// Encodes text to Base16, Base32, Base36, Base58, Base64 or Base85 (RFC 1924) strings and decodes them back.
/// </summary>
internal static class BaseNHelper
{
    private const string Alphabet32 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
    private const string Alphabet36 = "0123456789abcdefghijklmnopqrstuvwxyz";
    private const string Alphabet58 = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";
    private const string Alphabet85 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!#$%&()*+-;<=>?@^_`{|}~";

    private const char Base36ZeroDigit = '0';
    private const char Base58ZeroDigit = '1';
    private const char Base85Padding = '~';

    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    internal static BaseNError TryEncode(string? input, BaseNumber number, out string? output)
    {
        output = null;

        if (string.IsNullOrEmpty(input))
        {
            return BaseNError.Empty;
        }

        byte[] bytes = Encoding.UTF8.GetBytes(input);
        output = number switch
        {
            BaseNumber.Base16 => EncodeBase16(bytes),
            BaseNumber.Base32 => EncodeBase32(bytes),
            BaseNumber.Base36 => EncodeBigInteger(bytes, Alphabet36, Base36ZeroDigit),
            BaseNumber.Base58 => EncodeBigInteger(bytes, Alphabet58, Base58ZeroDigit),
            BaseNumber.Base64 => Convert.ToBase64String(bytes),
            BaseNumber.Base85 => EncodeBase85(bytes),
            _ => throw new NotSupportedException()
        };

        return BaseNError.None;
    }

    internal static BaseNError TryDecode(string? input, BaseNumber number, out string? output, out string? errorDetail)
    {
        output = null;
        errorDetail = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return BaseNError.Empty;
        }

        var cleanedBuilder = new StringBuilder(input.Length);
        foreach (char c in input)
        {
            if (!char.IsWhiteSpace(c))
            {
                cleanedBuilder.Append(c);
            }
        }

        string cleaned = cleanedBuilder.ToString();
        if (cleaned.Length == 0)
        {
            return BaseNError.Empty;
        }

        byte[]? bytes = null;
        BaseNError error;
        switch (number)
        {
            case BaseNumber.Base16:
                error = DecodeBase16(cleaned, out bytes, out errorDetail);
                break;

            case BaseNumber.Base32:
                error = DecodeBase32(cleaned, out bytes, out errorDetail);
                break;

            case BaseNumber.Base36:
                error = DecodeBigInteger(cleaned, Alphabet36, Base36ZeroDigit, Base36CharValue, out bytes, out errorDetail);
                break;

            case BaseNumber.Base58:
                error = DecodeBigInteger(cleaned, Alphabet58, Base58ZeroDigit, Base58CharValue, out bytes, out errorDetail);
                break;

            case BaseNumber.Base64:
                error = DecodeBase64(cleaned, out bytes, out errorDetail);
                break;

            case BaseNumber.Base85:
                error = DecodeBase85(cleaned, out bytes, out errorDetail);
                break;

            default:
                throw new NotSupportedException();
        }

        if (error != BaseNError.None || bytes is null)
        {
            return error;
        }

        try
        {
            output = StrictUtf8.GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            return BaseNError.InvalidUtf8;
        }

        return BaseNError.None;
    }

    private static string FormatInvalidCharacter(char c, int index)
        => string.Format(CultureInfo.InvariantCulture, "\"{0}\" at position {1}", c, index + 1);

    private static string EncodeBase16(byte[] bytes)
        => Convert.ToHexString(bytes);

    private static int Base16CharValue(char c)
    {
        if (c >= '0' && c <= '9')
        {
            return c - '0';
        }

        if (c >= 'A' && c <= 'F')
        {
            return c - 'A' + 10;
        }

        if (c >= 'a' && c <= 'f')
        {
            return c - 'a' + 10;
        }

        return -1;
    }

    private static BaseNError DecodeBase16(string text, out byte[]? bytes, out string? errorDetail)
    {
        bytes = null;
        errorDetail = null;

        for (int i = 0; i < text.Length; i++)
        {
            if (Base16CharValue(text[i]) < 0)
            {
                errorDetail = FormatInvalidCharacter(text[i], i);
                return BaseNError.InvalidCharacter;
            }
        }

        if (text.Length % 2 != 0)
        {
            return BaseNError.InvalidLength;
        }

        byte[] result = new byte[text.Length / 2];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = (byte)((Base16CharValue(text[i * 2]) << 4) | Base16CharValue(text[(i * 2) + 1]));
        }

        bytes = result;
        return BaseNError.None;
    }

    private static string EncodeBase32(byte[] bytes)
    {
        if (bytes.Length == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder(((bytes.Length + 4) / 5) * 8);
        int buffer = 0;
        int bitsLeft = 0;

        foreach (byte b in bytes)
        {
            buffer = (buffer << 8) | b;
            bitsLeft += 8;

            while (bitsLeft >= 5)
            {
                builder.Append(Alphabet32[(buffer >> (bitsLeft - 5)) & 31]);
                bitsLeft -= 5;
            }

            buffer &= bitsLeft > 0 ? (1 << bitsLeft) - 1 : 0;
        }

        if (bitsLeft > 0)
        {
            builder.Append(Alphabet32[(buffer << (5 - bitsLeft)) & 31]);
        }

        while (builder.Length % 8 != 0)
        {
            builder.Append('=');
        }

        return builder.ToString();
    }

    private static int Base32CharValue(char c)
    {
        if (c >= 'A' && c <= 'Z')
        {
            return c - 'A';
        }

        if (c >= 'a' && c <= 'z')
        {
            return c - 'a';
        }

        if (c >= '2' && c <= '7')
        {
            return c - '2' + 26;
        }

        return -1;
    }

    private static BaseNError DecodeBase32(string text, out byte[]? bytes, out string? errorDetail)
    {
        bytes = null;
        errorDetail = null;

        var values = new List<int>(text.Length);
        bool paddingStarted = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '=')
            {
                paddingStarted = true;
                continue;
            }

            if (paddingStarted)
            {
                // Data found after padding.
                return BaseNError.InvalidLength;
            }

            int value = Base32CharValue(c);
            if (value < 0)
            {
                errorDetail = FormatInvalidCharacter(c, i);
                return BaseNError.InvalidCharacter;
            }

            values.Add(value);
        }

        int dataLength = values.Count;
        int paddingCount = text.Length - dataLength;

        if (paddingCount > 0)
        {
            if (paddingCount > 6 || (dataLength % 8) + paddingCount != 8)
            {
                return BaseNError.InvalidLength;
            }
        }
        else
        {
            int remainder = dataLength % 8;
            if (remainder is 1 or 3 or 6)
            {
                return BaseNError.InvalidLength;
            }
        }

        var output = new List<byte>(dataLength * 5 / 8);
        int buffer = 0;
        int bitsLeft = 0;

        foreach (int value in values)
        {
            buffer = (buffer << 5) | value;
            bitsLeft += 5;

            if (bitsLeft >= 8)
            {
                output.Add((byte)((buffer >> (bitsLeft - 8)) & 0xFF));
                bitsLeft -= 8;
                buffer &= bitsLeft > 0 ? (1 << bitsLeft) - 1 : 0;
            }
        }

        bytes = output.ToArray();
        return BaseNError.None;
    }

    private static string EncodeBigInteger(byte[] bytes, string alphabet, char zeroDigit)
    {
        int leadingZeros = 0;
        while (leadingZeros < bytes.Length && bytes[leadingZeros] == 0)
        {
            leadingZeros++;
        }

        var builder = new StringBuilder();
        builder.Append(zeroDigit, leadingZeros);

        BigInteger value = new(bytes, isUnsigned: true, isBigEndian: true);
        if (value.IsZero)
        {
            return builder.ToString();
        }

        int radix = alphabet.Length;
        var digits = new StringBuilder();
        while (!value.IsZero)
        {
            value = BigInteger.DivRem(value, radix, out BigInteger remainder);
            digits.Append(alphabet[(int)remainder]);
        }

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            builder.Append(digits[i]);
        }

        return builder.ToString();
    }

    private static int Base36CharValue(char c)
    {
        if (c >= '0' && c <= '9')
        {
            return c - '0';
        }

        if (c >= 'a' && c <= 'z')
        {
            return c - 'a' + 10;
        }

        if (c >= 'A' && c <= 'Z')
        {
            return c - 'A' + 10;
        }

        return -1;
    }

    private static int Base58CharValue(char c)
        => Alphabet58.IndexOf(c);

    private static BaseNError DecodeBigInteger(
        string text,
        string alphabet,
        char zeroDigit,
        Func<char, int> charValue,
        out byte[]? bytes,
        out string? errorDetail)
    {
        bytes = null;
        errorDetail = null;

        for (int i = 0; i < text.Length; i++)
        {
            if (charValue(text[i]) < 0)
            {
                errorDetail = FormatInvalidCharacter(text[i], i);
                return BaseNError.InvalidCharacter;
            }
        }

        int leadingZeros = 0;
        while (leadingZeros < text.Length && text[leadingZeros] == zeroDigit)
        {
            leadingZeros++;
        }

        int radix = alphabet.Length;
        BigInteger value = BigInteger.Zero;
        for (int i = leadingZeros; i < text.Length; i++)
        {
            value = (value * radix) + charValue(text[i]);
        }

        byte[] magnitude = value.IsZero ? Array.Empty<byte>() : value.ToByteArray(isUnsigned: true, isBigEndian: true);
        byte[] result = new byte[leadingZeros + magnitude.Length];
        Array.Copy(magnitude, 0, result, leadingZeros, magnitude.Length);
        bytes = result;

        return BaseNError.None;
    }

    private static int Base64CharValue(char c)
    {
        if (c >= 'A' && c <= 'Z')
        {
            return c - 'A';
        }

        if (c >= 'a' && c <= 'z')
        {
            return c - 'a' + 26;
        }

        if (c >= '0' && c <= '9')
        {
            return c - '0' + 52;
        }

        if (c == '+')
        {
            return 62;
        }

        if (c == '/')
        {
            return 63;
        }

        return -1;
    }

    private static BaseNError DecodeBase64(string text, out byte[]? bytes, out string? errorDetail)
    {
        bytes = null;
        errorDetail = null;

        var values = new List<int>(text.Length);
        bool paddingStarted = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '=')
            {
                paddingStarted = true;
                continue;
            }

            if (paddingStarted)
            {
                // Data found after padding.
                return BaseNError.InvalidLength;
            }

            int value = Base64CharValue(c);
            if (value < 0)
            {
                errorDetail = FormatInvalidCharacter(c, i);
                return BaseNError.InvalidCharacter;
            }

            values.Add(value);
        }

        int dataLength = values.Count;
        int paddingCount = text.Length - dataLength;

        if (paddingCount > 0)
        {
            if (paddingCount > 2 || (dataLength % 4) + paddingCount != 4)
            {
                return BaseNError.InvalidLength;
            }
        }
        else if (dataLength % 4 == 1)
        {
            return BaseNError.InvalidLength;
        }

        var output = new List<byte>(dataLength * 6 / 8);
        int buffer = 0;
        int bitsLeft = 0;

        foreach (int value in values)
        {
            buffer = (buffer << 6) | value;
            bitsLeft += 6;

            if (bitsLeft >= 8)
            {
                output.Add((byte)((buffer >> (bitsLeft - 8)) & 0xFF));
                bitsLeft -= 8;
                buffer &= bitsLeft > 0 ? (1 << bitsLeft) - 1 : 0;
            }
        }

        bytes = output.ToArray();
        return BaseNError.None;
    }

    private static string EncodeBase85(byte[] bytes)
    {
        var builder = new StringBuilder(((bytes.Length * 5) + 3) / 4);

        for (int offset = 0; offset < bytes.Length; offset += 4)
        {
            int count = Math.Min(4, bytes.Length - offset);
            uint value = 0;

            for (int i = 0; i < 4; i++)
            {
                value <<= 8;
                if (i < count)
                {
                    value |= bytes[offset + i];
                }
            }

            char[] group = new char[5];
            for (int i = 4; i >= 0; i--)
            {
                group[i] = Alphabet85[(int)(value % 85U)];
                value /= 85U;
            }

            builder.Append(group, 0, count + 1);
        }

        return builder.ToString();
    }

    private static int Base85CharValue(char c)
        => Alphabet85.IndexOf(c);

    private static BaseNError DecodeBase85(string text, out byte[]? bytes, out string? errorDetail)
    {
        bytes = null;
        errorDetail = null;

        for (int i = 0; i < text.Length; i++)
        {
            if (Base85CharValue(text[i]) < 0)
            {
                errorDetail = FormatInvalidCharacter(text[i], i);
                return BaseNError.InvalidCharacter;
            }
        }

        if (text.Length % 5 == 1)
        {
            return BaseNError.InvalidLength;
        }

        var output = new List<byte>(text.Length * 4 / 5);
        int index = 0;

        while (index < text.Length)
        {
            int count = Math.Min(5, text.Length - index);
            ulong value = 0;

            for (int i = 0; i < 5; i++)
            {
                int digit = i < count ? Base85CharValue(text[index + i]) : Base85CharValue(Base85Padding);
                value = (value * 85UL) + (ulong)digit;
            }

            if (value > uint.MaxValue)
            {
                errorDetail = "\"" + text.Substring(index, count) + "\"";
                return BaseNError.InvalidValue;
            }

            int byteCount = count - 1;
            for (int i = 0; i < byteCount; i++)
            {
                output.Add((byte)((value >> (24 - (i * 8))) & 0xFF));
            }

            index += count;
        }

        bytes = output.ToArray();
        return BaseNError.None;
    }
}
