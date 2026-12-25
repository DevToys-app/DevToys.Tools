namespace DevToys.Tools.Models;

internal sealed record DurationConversionResult(
    decimal TotalMilliseconds,
    decimal Milliseconds,
    decimal Seconds,
    decimal Minutes,
    decimal Hours,
    decimal Days,
    decimal Weeks,
    decimal Months,
    decimal Years,
    string Iso8601);
