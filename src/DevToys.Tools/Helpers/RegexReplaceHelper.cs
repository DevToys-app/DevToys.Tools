using System.Text;
using System.Text.RegularExpressions;

namespace DevToys.Tools.Helpers;

internal static class RegexReplaceHelper
{
    internal static string Replace(Regex regex, string input, string replacement, bool allMatches)
    {
        string unescapedReplacement = UnescapeReplacement(replacement);
        return allMatches
            ? regex.Replace(input, unescapedReplacement)
            : regex.Replace(input, unescapedReplacement, 1);
    }

    internal static string UnescapeReplacement(string replacement)
    {
        if (string.IsNullOrEmpty(replacement) || !replacement.Contains('\\'))
        {
            return replacement;
        }

        var builder = new StringBuilder(replacement.Length);
        for (int i = 0; i < replacement.Length; i++)
        {
            char c = replacement[i];
            if (c != '\\' || i == replacement.Length - 1)
            {
                builder.Append(c);
                continue;
            }

            char next = replacement[i + 1];
            switch (next)
            {
                case '\\':
                    builder.Append('\\');
                    i++;
                    break;
                case 'n':
                    builder.Append('\n');
                    i++;
                    break;
                case 'r':
                    builder.Append('\r');
                    i++;
                    break;
                case 't':
                    builder.Append('\t');
                    i++;
                    break;
                case '0':
                    builder.Append('\0');
                    i++;
                    break;
                case 'u':
                    if (TryReadUnicodeEscape(replacement, i, out char unicodeChar))
                    {
                        builder.Append(unicodeChar);
                        i += 5;
                    }
                    else
                    {
                        // Not a valid \uXXXX sequence: keep the backslash and continue.
                        builder.Append(c);
                    }

                    break;
                default:
                    // Unknown escape sequence: keep the backslash and the following character as-is.
                    builder.Append(c);
                    break;
            }
        }

        return builder.ToString();
    }

    private static bool TryReadUnicodeEscape(string text, int backslashIndex, out char result)
    {
        result = default;

        // The escape needs the "\u" prefix followed by exactly four hexadecimal digits.
        if (backslashIndex + 5 >= text.Length)
        {
            return false;
        }

        if (!IsHexadecimal(text, backslashIndex + 2, 4))
        {
            return false;
        }

        result = (char)Convert.ToUInt16(text.Substring(backslashIndex + 2, 4), 16);
        return true;
    }

    private static bool IsHexadecimal(string text, int startIndex, int length)
    {
        for (int i = startIndex; i < startIndex + length; i++)
        {
            char c = text[i];
            bool isHexDigit
                = (c >= '0' && c <= '9')
                || (c >= 'a' && c <= 'f')
                || (c >= 'A' && c <= 'F');
            if (!isHexDigit)
            {
                return false;
            }
        }

        return true;
    }
}
