namespace DevToys.Tools.Models;

internal sealed record ColorContrastResult(
    double ContrastRatio,
    string Foreground,
    string Background,
    bool NormalTextAA,
    bool NormalTextAAA,
    bool LargeTextAA,
    bool LargeTextAAA);
