using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

/// <summary>
/// Provides methods to convert between hexadecimal values and ASCII or UTF-8 text.
/// </summary>
internal static class HexAsciiHelper
{
    private static readonly UTF8Encoding StrictUtf8
        = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <summary>
    /// Describes why a hexadecimal value could not be converted to text.
    /// </summary>
    internal enum HexToTextError
    {
        None,
        InvalidCharacter,
        OddDigitCount,
        InvalidUtf8
    }

    /// <summary>
    /// Tries to convert a hexadecimal string to UTF-8 text.
    /// Common separators (whitespace, <c>-</c>, <c>:</c>, <c>,</c>, <c>;</c> and <c>_</c>)
    /// and <c>0x</c> prefixes are ignored.
    /// </summary>
    internal static bool TryHexToText(string? hex, out string result, out HexToTextError error)
    {
        result = string.Empty;
        error = HexToTextError.None;

        if (string.IsNullOrEmpty(hex))
        {
            return true;
        }

        StringBuilder digits = new(hex.Length);
        for (int i = 0; i < hex.Length; i++)
        {
            char c = hex[i];
            if (IsSeparator(c))
            {
                continue;
            }

            if (c == '0' && i + 1 < hex.Length && (hex[i + 1] == 'x' || hex[i + 1] == 'X'))
            {
                i++;
                continue;
            }

            if (!IsHexDigit(c))
            {
                error = HexToTextError.InvalidCharacter;
                return false;
            }

            digits.Append(c);
        }

        if (digits.Length == 0)
        {
            return true;
        }

        if (digits.Length % 2 != 0)
        {
            error = HexToTextError.OddDigitCount;
            return false;
        }

        byte[] bytes = new byte[digits.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = byte.Parse(digits.ToString(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        try
        {
            result = StrictUtf8.GetString(bytes);
            return true;
        }
        catch (DecoderFallbackException)
        {
            error = HexToTextError.InvalidUtf8;
            return false;
        }
    }

    /// <summary>
    /// Converts text to its UTF-8 bytes represented as an uppercase hexadecimal string.
    /// </summary>
    internal static string TextToHex(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        return Convert.ToHexString(Encoding.UTF8.GetBytes(text));
    }

    private static bool IsSeparator(char c)
        => char.IsWhiteSpace(c) || c is '-' or ':' or ',' or ';' or '_';

    private static bool IsHexDigit(char c)
        => (c is >= '0' and <= '9') || (c is >= 'a' and <= 'f') || (c is >= 'A' and <= 'F');
}
