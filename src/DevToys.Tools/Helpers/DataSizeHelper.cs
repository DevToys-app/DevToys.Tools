using System.Globalization;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class DataSizeHelper
{
    internal enum DataSizeConversionError
    {
        None,
        Empty,
        InvalidFormat,
        InvalidNumber,
        InvalidUnit,
        OutOfRange
    }

    private const int MaxSignificantDigits = 10;
    private const int MaxDecimalPlaces = 28;

    private static readonly IReadOnlyList<(string Name, decimal Factor)> OutputUnits = new (string, decimal)[]
    {
        ("Bytes", 1m),
        ("KB", 1_000m),
        ("MB", 1_000_000m),
        ("GB", 1_000_000_000m),
        ("TB", 1_000_000_000_000m),
        ("PB", 1_000_000_000_000_000m),
        ("EB", 1_000_000_000_000_000_000m),
        ("KiB", 1_024m),
        ("MiB", 1_048_576m),
        ("GiB", 1_073_741_824m),
        ("TiB", 1_099_511_627_776m),
        ("PiB", 1_125_899_906_842_624m),
        ("EiB", 1_152_921_504_606_846_976m),
    };

    private static readonly IReadOnlyDictionary<string, decimal> InputUnits = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
    {
        ["B"] = 1m,
        ["byte"] = 1m,
        ["bytes"] = 1m,
        ["KB"] = 1_000m,
        ["MB"] = 1_000_000m,
        ["GB"] = 1_000_000_000m,
        ["TB"] = 1_000_000_000_000m,
        ["PB"] = 1_000_000_000_000_000m,
        ["EB"] = 1_000_000_000_000_000_000m,
        ["KiB"] = 1_024m,
        ["MiB"] = 1_048_576m,
        ["GiB"] = 1_073_741_824m,
        ["TiB"] = 1_099_511_627_776m,
        ["PiB"] = 1_125_899_906_842_624m,
        ["EiB"] = 1_152_921_504_606_846_976m,
    };

    internal static DataSizeConversionError TryConvert(string? input, out DataSizeConversionResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return DataSizeConversionError.Empty;
        }

        string[] parts = input.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is 0 or > 2)
        {
            return DataSizeConversionError.InvalidFormat;
        }

        string numberText = parts[0];
        if (!IsValidNumber(numberText))
        {
            return DataSizeConversionError.InvalidNumber;
        }

        if (!decimal.TryParse(numberText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
        {
            return DataSizeConversionError.OutOfRange;
        }

        decimal factor = 1m;
        if (parts.Length == 2 && !InputUnits.TryGetValue(parts[1], out factor))
        {
            return DataSizeConversionError.InvalidUnit;
        }

        decimal bytes;
        try
        {
            bytes = value * factor;
        }
        catch (OverflowException)
        {
            return DataSizeConversionError.OutOfRange;
        }

        var entries = new List<DataSizeEntry>(OutputUnits.Count);
        foreach ((string name, decimal unitFactor) in OutputUnits)
        {
            entries.Add(new DataSizeEntry(name, FormatValue(bytes / unitFactor)));
        }

        result = new DataSizeConversionResult(bytes, entries);
        return DataSizeConversionError.None;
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

    private static bool IsValidNumber(string text)
    {
        int dotIndex = text.IndexOf('.');
        if (dotIndex < 0)
        {
            return IsDigitsOnly(text);
        }

        if (text.IndexOf('.', dotIndex + 1) >= 0)
        {
            return false;
        }

        string wholePart = text[..dotIndex];
        string fractionalPart = text[(dotIndex + 1)..];
        return wholePart.Length > 0
            && fractionalPart.Length > 0
            && IsDigitsOnly(wholePart)
            && IsDigitsOnly(fractionalPart);
    }

    private static bool IsDigitsOnly(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        foreach (char c in text)
        {
            if (c is < '0' or > '9')
            {
                return false;
            }
        }

        return true;
    }
}
