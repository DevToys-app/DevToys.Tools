using System.Globalization;
using System.Text;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class DmsHelper
{
    internal enum DmsConversionError
    {
        None,
        Empty,
        InvalidFormat,
        InvalidHemisphere,
        OutOfRange
    }

    private const decimal MaxDegrees = 180m;
    private const decimal MaxLatitudeDegrees = 90m;

    internal static DmsConversionError TryConvert(string? input, out DmsConversionResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return DmsConversionError.Empty;
        }

        string text = Normalize(input);
        if (text.Length == 0)
        {
            return DmsConversionError.Empty;
        }

        char? hemisphere = null;

        if (IsHemisphereLetter(text[0]))
        {
            hemisphere = char.ToUpperInvariant(text[0]);
            text = text[1..].Trim();
        }

        if (text.Length > 0 && IsHemisphereLetter(text[^1]))
        {
            if (hemisphere is not null)
            {
                return DmsConversionError.InvalidHemisphere;
            }

            hemisphere = char.ToUpperInvariant(text[^1]);
            text = text[..^1].Trim();
        }

        for (int i = 0; i < text.Length; i++)
        {
            if (IsHemisphereLetter(text[i]))
            {
                return DmsConversionError.InvalidHemisphere;
            }
        }

        bool negative = false;
        if (text.Length > 0 && (text[0] == '+' || text[0] == '-'))
        {
            if (text[0] == '-')
            {
                if (hemisphere is not null)
                {
                    return DmsConversionError.InvalidHemisphere;
                }

                negative = true;
            }

            text = text[1..].Trim();
        }

        if (text.Length == 0)
        {
            return DmsConversionError.InvalidFormat;
        }

        List<string> tokens = new();
        StringBuilder token = new();
        foreach (char c in text)
        {
            if (IsSeparator(c))
            {
                if (token.Length > 0)
                {
                    tokens.Add(token.ToString());
                    token.Clear();
                }
            }
            else if (char.IsAsciiDigit(c) || c == '.')
            {
                token.Append(c);
            }
            else
            {
                return DmsConversionError.InvalidFormat;
            }
        }

        if (token.Length > 0)
        {
            tokens.Add(token.ToString());
        }

        if (tokens.Count is 0 or > 3)
        {
            return DmsConversionError.InvalidFormat;
        }

        if (!TryParseNonNegative(tokens[0], out decimal degrees))
        {
            return DmsConversionError.InvalidFormat;
        }

        if (tokens.Count >= 2 && tokens[0].Contains('.'))
        {
            return DmsConversionError.InvalidFormat;
        }

        decimal minutes = 0m;
        decimal seconds = 0m;

        if (tokens.Count >= 2)
        {
            if (!TryParseNonNegative(tokens[1], out minutes))
            {
                return DmsConversionError.InvalidFormat;
            }

            if (tokens.Count == 3 && tokens[1].Contains('.'))
            {
                return DmsConversionError.InvalidFormat;
            }
        }

        if (tokens.Count == 3 && !TryParseNonNegative(tokens[2], out seconds))
        {
            return DmsConversionError.InvalidFormat;
        }

        if (minutes >= 60m || seconds >= 60m)
        {
            return DmsConversionError.OutOfRange;
        }

        if (degrees > MaxDegrees)
        {
            return DmsConversionError.OutOfRange;
        }

        bool hasFraction = minutes > 0m || seconds > 0m;

        if (degrees == MaxDegrees && hasFraction)
        {
            return DmsConversionError.OutOfRange;
        }

        if (hemisphere is 'N' or 'S')
        {
            if (degrees > MaxLatitudeDegrees || (degrees == MaxLatitudeDegrees && hasFraction))
            {
                return DmsConversionError.OutOfRange;
            }
        }

        decimal magnitude = degrees + (minutes / 60m) + (seconds / 3600m);
        bool isNegative = negative || hemisphere is 'S' or 'W';
        decimal decimalDegrees = isNegative ? -magnitude : magnitude;

        (int resultDegrees, int resultMinutes, decimal resultSeconds) = SplitDegrees(magnitude);

        result = new DmsConversionResult(decimalDegrees, resultDegrees, resultMinutes, resultSeconds, hemisphere);
        return DmsConversionError.None;
    }

    internal static string FormatDecimalDegrees(DmsConversionResult result)
    {
        decimal rounded = Math.Round(result.DecimalDegrees, 6, MidpointRounding.AwayFromZero);
        if (rounded == 0m)
        {
            rounded = 0m;
        }

        return rounded.ToString("0.######", CultureInfo.InvariantCulture);
    }

    internal static string FormatDms(DmsConversionResult result)
    {
        StringBuilder builder = new();

        if (result.Hemisphere is null && result.DecimalDegrees < 0m)
        {
            builder.Append('-');
        }

        builder
            .Append(result.Degrees.ToString(CultureInfo.InvariantCulture))
            .Append('°')
            .Append(result.Minutes.ToString("00", CultureInfo.InvariantCulture))
            .Append('′')
            .Append(result.Seconds.ToString("00.##", CultureInfo.InvariantCulture))
            .Append('″');

        if (result.Hemisphere is not null)
        {
            builder.Append(result.Hemisphere.Value);
        }

        return builder.ToString();
    }

    private static (int Degrees, int Minutes, decimal Seconds) SplitDegrees(decimal magnitude)
    {
        decimal degreesValue = decimal.Truncate(magnitude);
        decimal minuteValue = (magnitude - degreesValue) * 60m;
        decimal minutes = decimal.Truncate(minuteValue);
        decimal seconds = Math.Round((minuteValue - minutes) * 60m, 2, MidpointRounding.AwayFromZero);

        if (seconds >= 60m)
        {
            seconds -= 60m;
            minutes += 1m;
        }

        if (minutes >= 60m)
        {
            minutes -= 60m;
            degreesValue += 1m;
        }

        if (seconds == 0m)
        {
            seconds = 0m;
        }

        return ((int)degreesValue, (int)minutes, seconds);
    }

    private static bool TryParseNonNegative(string token, out decimal value)
    {
        return decimal.TryParse(
            token,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    private static bool IsHemisphereLetter(char c)
    {
        return c is 'N' or 'S' or 'E' or 'W' or 'n' or 's' or 'e' or 'w';
    }

    private static bool IsSeparator(char c)
    {
        return c is '°' or '\'' or '"' or ':' || char.IsWhiteSpace(c);
    }

    private static string Normalize(string input)
    {
        string trimmed = input.Trim();
        StringBuilder builder = new(trimmed.Length);

        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];
            switch (c)
            {
                case '−':
                    builder.Append('-');
                    break;
                case 'º':
                case '˚':
                    builder.Append('°');
                    break;
                case '‘':
                case '’':
                case '′':
                    builder.Append('\'');
                    break;
                case '“':
                case '”':
                case '″':
                    builder.Append('"');
                    break;
                default:
                    builder.Append(c);
                    break;
            }
        }

        return builder.ToString().Replace("''", "\"");
    }
}