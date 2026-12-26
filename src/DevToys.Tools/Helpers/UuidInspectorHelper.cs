using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

internal static class UuidInspectorHelper
{
    private static readonly DateTimeOffset GregorianCalendarStart = new(1582, 10, 15, 0, 0, 0, TimeSpan.Zero);

    internal static bool TryInspect(string? input, out string report, out string errorMessage)
    {
        report = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "UUID cannot be empty.";
            return false;
        }

        if (!TryNormalize(input, out string normalized, out errorMessage))
        {
            return false;
        }

        byte[] bytes = Convert.FromHexString(normalized.Replace("-", string.Empty, StringComparison.Ordinal));
        int version = (bytes[6] >> 4) & 0x0F;
        string variant = GetVariant(bytes[8]);

        var builder = new StringBuilder();
        builder.Append("UUID: ").Append(normalized);
        builder.Append('\n').Append("Version: ").Append(version.ToString(CultureInfo.InvariantCulture))
            .Append(" (").Append(GetVersionName(version, bytes)).Append(')');
        builder.Append('\n').Append("Variant: ").Append(variant);

        switch (version)
        {
            case 1:
                AppendTimestampFromGregorianTicks(builder, GetVersion1Timestamp(bytes));
                AppendClockSequenceAndNode(builder, bytes);
                break;

            case 2:
                builder.Append('\n').Append("Local Domain: ").Append(ReadUInt32BigEndian(bytes, 0).ToString(CultureInfo.InvariantCulture));
                builder.Append('\n').Append("Local ID: ").Append(ReadUInt16BigEndian(bytes, 4).ToString(CultureInfo.InvariantCulture));
                AppendClockSequenceAndNode(builder, bytes);
                break;

            case 6:
                AppendTimestampFromGregorianTicks(builder, GetVersion6Timestamp(bytes));
                break;

            case 7:
                long unixMilliseconds = ReadUInt48BigEndian(bytes, 0);
                builder.Append('\n').Append("Timestamp: ").Append(FormatUnixTimestamp(unixMilliseconds));
                builder.Append('\n').Append("Unix Timestamp (ms): ").Append(unixMilliseconds.ToString(CultureInfo.InvariantCulture));
                break;
        }

        report = builder.ToString();
        return true;
    }

    private static bool TryNormalize(string input, out string normalized, out string errorMessage)
    {
        normalized = string.Empty;
        errorMessage = string.Empty;

        string value = input.Trim();
        if (value.StartsWith("urn:uuid:", StringComparison.OrdinalIgnoreCase))
        {
            value = value["urn:uuid:".Length..];
        }

        if (value.Length >= 2 && value[0] == '{' && value[^1] == '}')
        {
            value = value[1..^1];
        }

        bool hasHyphens
            = value.Length == 36
            && value[8] == '-'
            && value[13] == '-'
            && value[18] == '-'
            && value[23] == '-';

        bool isCompact = value.Length == 32;

        if (!hasHyphens && !isCompact)
        {
            errorMessage = "Invalid UUID. Expected 32 hexadecimal digits, optionally formatted as 8-4-4-4-12 with hyphens.";
            return false;
        }

        string hex = hasHyphens ? value.Replace("-", string.Empty, StringComparison.Ordinal) : value;
        if (hex.Length != 32)
        {
            errorMessage = "Invalid UUID. Expected 32 hexadecimal digits, optionally formatted as 8-4-4-4-12 with hyphens.";
            return false;
        }

        foreach (char character in hex)
        {
            if (!Uri.IsHexDigit(character))
            {
                errorMessage = "Invalid UUID. It must contain only hexadecimal characters (0-9, a-f).";
                return false;
            }
        }

        string lower = hex.ToLowerInvariant();
        normalized = $"{lower[..8]}-{lower[8..12]}-{lower[12..16]}-{lower[16..20]}-{lower[20..]}";

        return true;
    }

    private static string GetVersionName(int version, byte[] bytes)
    {
        return version switch
        {
            0 => IsAllZero(bytes) ? "Nil" : "Reserved",
            1 => "Time-based (Gregorian)",
            2 => "DCE Security",
            3 => "MD5 name-based",
            4 => "Random",
            5 => "SHA-1 name-based",
            6 => "Reordered time-based (v1)",
            7 => "Unix Epoch time-based",
            8 => "Custom",
            _ => "Reserved",
        };
    }

    private static string GetVariant(byte value)
    {
        if ((value & 0x80) == 0)
        {
            return "NCS";
        }

        if ((value & 0xC0) == 0x80)
        {
            return "RFC 4122";
        }

        if ((value & 0xE0) == 0xC0)
        {
            return "Microsoft";
        }

        return "Future";
    }

    private static void AppendTimestampFromGregorianTicks(StringBuilder builder, long ticks)
    {
        DateTimeOffset timestamp = GregorianCalendarStart.AddTicks(ticks);
        builder.Append('\n').Append("Timestamp: ").Append(FormatUtcTimestamp(timestamp));
    }

    private static void AppendClockSequenceAndNode(StringBuilder builder, byte[] bytes)
    {
        int clockSequence = ((bytes[8] & 0x3F) << 8) | bytes[9];
        builder.Append('\n').Append("Clock Sequence: ").Append(clockSequence.ToString(CultureInfo.InvariantCulture))
            .Append(" (0x").Append(clockSequence.ToString("X4", CultureInfo.InvariantCulture)).Append(')');

        builder.Append('\n').Append("Node: ");
        for (int i = 10; i < 16; i++)
        {
            if (i > 10)
            {
                builder.Append(':');
            }

            builder.Append(bytes[i].ToString("X2", CultureInfo.InvariantCulture));
        }
    }

    private static string FormatUtcTimestamp(DateTimeOffset timestamp)
    {
        return timestamp.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'", CultureInfo.InvariantCulture);
    }

    private static string FormatUnixTimestamp(long unixMilliseconds)
    {
        try
        {
            return FormatUtcTimestamp(DateTimeOffset.FromUnixTimeMilliseconds(unixMilliseconds));
        }
        catch (ArgumentOutOfRangeException)
        {
            return "Out of range";
        }
    }

    private static long GetVersion1Timestamp(byte[] bytes)
    {
        long timeLow = ReadUInt32BigEndian(bytes, 0);
        long timeMid = ReadUInt16BigEndian(bytes, 4);
        long timeHigh = ((long)(bytes[6] & 0x0F) << 8) | bytes[7];
        return (timeHigh << 48) | (timeMid << 32) | timeLow;
    }

    private static long GetVersion6Timestamp(byte[] bytes)
    {
        long timeHigh = ReadUInt48BigEndian(bytes, 0);
        long timeLow = ((long)(bytes[6] & 0x0F) << 8) | bytes[7];
        return (timeHigh << 12) | timeLow;
    }

    private static long ReadUInt16BigEndian(byte[] bytes, int offset)
    {
        return ((long)bytes[offset] << 8) | bytes[offset + 1];
    }

    private static long ReadUInt32BigEndian(byte[] bytes, int offset)
    {
        return ((long)bytes[offset] << 24)
            | ((long)bytes[offset + 1] << 16)
            | ((long)bytes[offset + 2] << 8)
            | bytes[offset + 3];
    }

    private static long ReadUInt48BigEndian(byte[] bytes, int offset)
    {
        long result = 0;
        for (int i = 0; i < 6; i++)
        {
            result = (result << 8) | bytes[offset + i];
        }

        return result;
    }

    private static bool IsAllZero(byte[] bytes)
    {
        foreach (byte value in bytes)
        {
            if (value != 0)
            {
                return false;
            }
        }

        return true;
    }
}
