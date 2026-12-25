using System.Globalization;
using System.Text;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class DurationHelper
{
    internal enum DurationConversionError
    {
        None,
        Empty,
        InvalidFormat,
        InvalidUnit,
        OutOfRange
    }

    private const int MaxSignificantDigits = 10;
    private const int MaxDecimalPlaces = 28;

    private const decimal MillisecondsPerSecond = 1_000m;
    private const decimal MillisecondsPerMinute = 60_000m;
    private const decimal MillisecondsPerHour = 3_600_000m;
    private const decimal MillisecondsPerDay = 86_400_000m;
    private const decimal MillisecondsPerWeek = 604_800_000m;
    private const decimal MillisecondsPerMonth = 2_592_000_000m;
    private const decimal MillisecondsPerYear = 31_536_000_000m;
    private const decimal MaxTotalMilliseconds = 10_000m * MillisecondsPerYear;

    private static readonly IReadOnlyDictionary<string, decimal> Units = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
    {
        ["ms"] = 1m,
        ["msec"] = 1m,
        ["msecs"] = 1m,
        ["millisecond"] = 1m,
        ["milliseconds"] = 1m,
        ["s"] = MillisecondsPerSecond,
        ["sec"] = MillisecondsPerSecond,
        ["secs"] = MillisecondsPerSecond,
        ["second"] = MillisecondsPerSecond,
        ["seconds"] = MillisecondsPerSecond,
        ["m"] = MillisecondsPerMinute,
        ["min"] = MillisecondsPerMinute,
        ["mins"] = MillisecondsPerMinute,
        ["minute"] = MillisecondsPerMinute,
        ["minutes"] = MillisecondsPerMinute,
        ["h"] = MillisecondsPerHour,
        ["hr"] = MillisecondsPerHour,
        ["hrs"] = MillisecondsPerHour,
        ["hour"] = MillisecondsPerHour,
        ["hours"] = MillisecondsPerHour,
        ["d"] = MillisecondsPerDay,
        ["day"] = MillisecondsPerDay,
        ["days"] = MillisecondsPerDay,
        ["w"] = MillisecondsPerWeek,
        ["wk"] = MillisecondsPerWeek,
        ["wks"] = MillisecondsPerWeek,
        ["week"] = MillisecondsPerWeek,
        ["weeks"] = MillisecondsPerWeek,
        ["mo"] = MillisecondsPerMonth,
        ["mos"] = MillisecondsPerMonth,
        ["month"] = MillisecondsPerMonth,
        ["months"] = MillisecondsPerMonth,
        ["y"] = MillisecondsPerYear,
        ["yr"] = MillisecondsPerYear,
        ["yrs"] = MillisecondsPerYear,
        ["year"] = MillisecondsPerYear,
        ["years"] = MillisecondsPerYear,
    };

    internal static DurationConversionError TryConvert(string? input, out DurationConversionResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return DurationConversionError.Empty;
        }

        string text = Normalize(input.Trim());
        if (text.Length == 0)
        {
            return DurationConversionError.Empty;
        }

        int isoStart = text[0] is '+' or '-' ? 1 : 0;
        decimal totalMilliseconds;
        DurationConversionError error;

        if (isoStart < text.Length && text[isoStart] is 'P' or 'p')
        {
            error = TryParseIso8601(text, out totalMilliseconds);
        }
        else
        {
            error = TryParseUnits(text, out totalMilliseconds);
        }

        if (error != DurationConversionError.None)
        {
            return error;
        }

        totalMilliseconds = Math.Round(totalMilliseconds, 6, MidpointRounding.AwayFromZero);
        if (Math.Abs(totalMilliseconds) > MaxTotalMilliseconds)
        {
            return DurationConversionError.OutOfRange;
        }

        result = new DurationConversionResult(
            totalMilliseconds,
            totalMilliseconds,
            totalMilliseconds / MillisecondsPerSecond,
            totalMilliseconds / MillisecondsPerMinute,
            totalMilliseconds / MillisecondsPerHour,
            totalMilliseconds / MillisecondsPerDay,
            totalMilliseconds / MillisecondsPerWeek,
            totalMilliseconds / MillisecondsPerMonth,
            totalMilliseconds / MillisecondsPerYear,
            FormatIso8601(totalMilliseconds));

        return DurationConversionError.None;
    }

    internal static string FormatValue(decimal value)
    {
        if (value == 0m)
        {
            return "0";
        }

        decimal absolute = Math.Abs(value);
        decimal rounded;

        if (absolute >= 1m)
        {
            int integerDigits = 0;
            decimal remaining = absolute;
            while (remaining >= 1m)
            {
                remaining /= 10m;
                integerDigits++;
            }

            rounded = integerDigits >= MaxSignificantDigits
                ? value
                : Math.Round(value, MaxSignificantDigits - integerDigits, MidpointRounding.AwayFromZero);
        }
        else
        {
            int leadingZeros = 0;
            decimal scaled = absolute;
            while (scaled < 1m && leadingZeros < MaxDecimalPlaces)
            {
                scaled *= 10m;
                leadingZeros++;
            }

            int decimalPlaces = Math.Min(leadingZeros + MaxSignificantDigits - 1, MaxDecimalPlaces);
            rounded = Math.Round(value, decimalPlaces, MidpointRounding.AwayFromZero);
        }

        return rounded.ToString("0.############################", CultureInfo.InvariantCulture);
    }

    internal static string FormatIso8601(decimal totalMilliseconds)
    {
        if (totalMilliseconds == 0m)
        {
            return "PT0S";
        }

        StringBuilder builder = new();

        if (totalMilliseconds < 0m)
        {
            builder.Append('-');
        }

        builder.Append('P');

        decimal remaining = Math.Abs(totalMilliseconds);

        decimal years = decimal.Truncate(remaining / MillisecondsPerYear);
        remaining -= years * MillisecondsPerYear;

        decimal months = decimal.Truncate(remaining / MillisecondsPerMonth);
        remaining -= months * MillisecondsPerMonth;

        decimal days = decimal.Truncate(remaining / MillisecondsPerDay);
        remaining -= days * MillisecondsPerDay;

        decimal hours = decimal.Truncate(remaining / MillisecondsPerHour);
        remaining -= hours * MillisecondsPerHour;

        decimal minutes = decimal.Truncate(remaining / MillisecondsPerMinute);
        remaining -= minutes * MillisecondsPerMinute;

        decimal seconds = remaining / MillisecondsPerSecond;

        if (years > 0m)
        {
            builder.Append(years.ToString("0", CultureInfo.InvariantCulture)).Append('Y');
        }

        if (months > 0m)
        {
            builder.Append(months.ToString("0", CultureInfo.InvariantCulture)).Append('M');
        }

        if (days > 0m)
        {
            builder.Append(days.ToString("0", CultureInfo.InvariantCulture)).Append('D');
        }

        if (hours > 0m || minutes > 0m || seconds > 0m)
        {
            builder.Append('T');

            if (hours > 0m)
            {
                builder.Append(hours.ToString("0", CultureInfo.InvariantCulture)).Append('H');
            }

            if (minutes > 0m)
            {
                builder.Append(minutes.ToString("0", CultureInfo.InvariantCulture)).Append('M');
            }

            if (seconds > 0m)
            {
                builder.Append(seconds.ToString("0.#########", CultureInfo.InvariantCulture)).Append('S');
            }
        }

        return builder.ToString();
    }

    private static DurationConversionError TryParseUnits(string text, out decimal totalMilliseconds)
    {
        totalMilliseconds = 0m;
        int index = 0;
        bool negative = false;

        if (text[0] is '+' or '-')
        {
            negative = text[0] == '-';
            index = 1;
        }

        decimal total = 0m;
        int components = 0;

        while (index < text.Length)
        {
            SkipSeparators(text, ref index);
            if (index >= text.Length)
            {
                break;
            }

            if (!TryReadNumber(text, ref index, out string numberText))
            {
                return DurationConversionError.InvalidFormat;
            }

            SkipWhiteSpace(text, ref index);

            if (index < text.Length && char.IsAsciiDigit(text[index]))
            {
                return DurationConversionError.InvalidFormat;
            }

            int unitStart = index;
            while (index < text.Length && char.IsAsciiLetter(text[index]))
            {
                index++;
            }

            if (index == unitStart)
            {
                return DurationConversionError.InvalidUnit;
            }

            string unitText = text[unitStart..index];
            if (!Units.TryGetValue(unitText, out decimal factor))
            {
                return DurationConversionError.InvalidUnit;
            }

            if (!decimal.TryParse(numberText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
            {
                return DurationConversionError.OutOfRange;
            }

            try
            {
                total = checked(total + (value * factor));
            }
            catch (OverflowException)
            {
                return DurationConversionError.OutOfRange;
            }

            components++;
        }

        if (components == 0)
        {
            return DurationConversionError.InvalidFormat;
        }

        totalMilliseconds = negative ? -total : total;
        return DurationConversionError.None;
    }

    private static DurationConversionError TryParseIso8601(string text, out decimal totalMilliseconds)
    {
        totalMilliseconds = 0m;
        int index = 0;
        bool negative = false;

        if (text[0] is '+' or '-')
        {
            negative = text[0] == '-';
            index++;
        }

        index++; // Skips the leading 'P'.

        decimal total = 0m;
        int components = 0;
        int lastDateOrder = -1;

        while (index < text.Length && text[index] is not ('T' or 't'))
        {
            DurationConversionError numberError = ReadIsoNumber(text, ref index, out decimal value);
            if (numberError != DurationConversionError.None)
            {
                return numberError;
            }

            if (index >= text.Length)
            {
                return DurationConversionError.InvalidFormat;
            }

            int order;
            decimal factor;

            switch (char.ToUpperInvariant(text[index]))
            {
                case 'Y':
                    order = 0;
                    factor = MillisecondsPerYear;
                    break;
                case 'M':
                    order = 1;
                    factor = MillisecondsPerMonth;
                    break;
                case 'W':
                    order = 2;
                    factor = MillisecondsPerWeek;
                    break;
                case 'D':
                    order = 3;
                    factor = MillisecondsPerDay;
                    break;
                default:
                    return DurationConversionError.InvalidFormat;
            }

            if (order <= lastDateOrder)
            {
                return DurationConversionError.InvalidFormat;
            }

            lastDateOrder = order;
            index++;

            try
            {
                total = checked(total + (value * factor));
            }
            catch (OverflowException)
            {
                return DurationConversionError.OutOfRange;
            }

            components++;
        }

        if (index < text.Length && text[index] is 'T' or 't')
        {
            index++;
            if (index >= text.Length)
            {
                return DurationConversionError.InvalidFormat;
            }

            int lastTimeOrder = -1;

            while (index < text.Length)
            {
                DurationConversionError numberError = ReadIsoNumber(text, ref index, out decimal value);
                if (numberError != DurationConversionError.None)
                {
                    return numberError;
                }

                if (index >= text.Length)
                {
                    return DurationConversionError.InvalidFormat;
                }

                int order;
                decimal factor;

                switch (char.ToUpperInvariant(text[index]))
                {
                    case 'H':
                        order = 0;
                        factor = MillisecondsPerHour;
                        break;
                    case 'M':
                        order = 1;
                        factor = MillisecondsPerMinute;
                        break;
                    case 'S':
                        order = 2;
                        factor = MillisecondsPerSecond;
                        break;
                    default:
                        return DurationConversionError.InvalidFormat;
                }

                if (order <= lastTimeOrder)
                {
                    return DurationConversionError.InvalidFormat;
                }

                lastTimeOrder = order;
                index++;

                try
                {
                    total = checked(total + (value * factor));
                }
                catch (OverflowException)
                {
                    return DurationConversionError.OutOfRange;
                }

                components++;
            }
        }

        if (components == 0)
        {
            return DurationConversionError.InvalidFormat;
        }

        totalMilliseconds = negative ? -total : total;
        return DurationConversionError.None;
    }

    private static DurationConversionError ReadIsoNumber(string text, ref int index, out decimal value)
    {
        value = 0m;
        int start = index;
        bool hasDigits = false;
        bool hasSeparator = false;

        while (index < text.Length)
        {
            char c = text[index];

            if (char.IsAsciiDigit(c))
            {
                hasDigits = true;
                index++;
                continue;
            }

            if (c is '.' or ',' && !hasSeparator)
            {
                hasSeparator = true;
                index++;
                continue;
            }

            break;
        }

        if (!hasDigits || text[index - 1] is '.' or ',')
        {
            return DurationConversionError.InvalidFormat;
        }

        if (index < text.Length && text[index] is '.' or ',')
        {
            return DurationConversionError.InvalidFormat;
        }

        string numberText = text[start..index].Replace(',', '.');
        if (!decimal.TryParse(numberText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value))
        {
            return DurationConversionError.OutOfRange;
        }

        return DurationConversionError.None;
    }

    private static bool TryReadNumber(string text, ref int index, out string numberText)
    {
        numberText = string.Empty;
        int start = index;
        bool hasDigits = false;
        bool hasDot = false;

        while (index < text.Length)
        {
            char c = text[index];

            if (char.IsAsciiDigit(c))
            {
                hasDigits = true;
                index++;
                continue;
            }

            if (c == '.')
            {
                if (hasDot)
                {
                    return false;
                }

                hasDot = true;
                index++;
                continue;
            }

            break;
        }

        if (!hasDigits || text[index - 1] == '.')
        {
            return false;
        }

        numberText = text[start..index];
        return true;
    }

    private static void SkipSeparators(string text, ref int index)
    {
        while (index < text.Length && (char.IsWhiteSpace(text[index]) || text[index] is ',' or ';'))
        {
            index++;
        }
    }

    private static void SkipWhiteSpace(string text, ref int index)
    {
        while (index < text.Length && char.IsWhiteSpace(text[index]))
        {
            index++;
        }
    }

    private static string Normalize(string input)
    {
        StringBuilder builder = new(input.Length);

        foreach (char c in input)
        {
            switch (c)
            {
                case '\u2212':
                    builder.Append('-');
                    break;
                case '\u00A0':
                case '\u2009':
                case '\u202F':
                    builder.Append(' ');
                    break;
                default:
                    builder.Append(c);
                    break;
            }
        }

        return builder.ToString();
    }
}
