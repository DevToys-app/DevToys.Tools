namespace DevToys.Tools.Models;

internal sealed record DataSizeConversionResult(
    decimal Bytes,
    IReadOnlyList<DataSizeEntry> Entries);

internal sealed record DataSizeEntry(
    string Unit,
    string Value);
