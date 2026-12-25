namespace DevToys.Tools.Models;

internal sealed record DmsConversionResult(
    decimal DecimalDegrees,
    int Degrees,
    int Minutes,
    decimal Seconds,
    char? Hemisphere);