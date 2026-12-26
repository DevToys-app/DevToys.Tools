using System;

namespace DevToys.Tools.Models;

internal sealed record UlidDecodeResult(
    long TimestampMilliseconds,
    DateTimeOffset? TimestampUtc,
    string RandomnessBase32,
    string RandomnessHex);
