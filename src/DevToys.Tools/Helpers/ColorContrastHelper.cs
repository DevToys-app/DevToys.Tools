using System.Globalization;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class ColorContrastHelper
{
    internal enum ColorContrastError
    {
        None,
        Empty,
        InvalidForeground,
        InvalidBackground
    }

    internal const double NormalTextAAThreshold = 4.5;
    internal const double NormalTextAAAThreshold = 7.0;
    internal const double LargeTextAAThreshold = 3.0;
    internal const double LargeTextAAAThreshold = 4.5;

    public static ColorContrastError TryCompute(string? foreground, string? background, out ColorContrastResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(foreground) || string.IsNullOrWhiteSpace(background))
        {
            return ColorContrastError.Empty;
        }

        if (!TryParseHexColor(foreground, out RgbaColor foregroundColor))
        {
            return ColorContrastError.InvalidForeground;
        }

        if (!TryParseHexColor(background, out RgbaColor backgroundColor))
        {
            return ColorContrastError.InvalidBackground;
        }

        // Translucent colors are flattened before measuring: the background is composited over white,
        // then the foreground is composited over the resulting opaque background.
        RgbaColor opaqueBackground = CompositeOver(backgroundColor, RgbaColor.White);
        RgbaColor opaqueForeground = CompositeOver(foregroundColor, opaqueBackground);

        double foregroundLuminance = ComputeRelativeLuminance(opaqueForeground);
        double backgroundLuminance = ComputeRelativeLuminance(opaqueBackground);
        double lighterLuminance = Math.Max(foregroundLuminance, backgroundLuminance);
        double darkerLuminance = Math.Min(foregroundLuminance, backgroundLuminance);
        double contrastRatio = (lighterLuminance + 0.05) / (darkerLuminance + 0.05);

        result = new ColorContrastResult(
            contrastRatio,
            opaqueForeground.ToHexString(),
            opaqueBackground.ToHexString(),
            NormalTextAA: contrastRatio >= NormalTextAAThreshold,
            NormalTextAAA: contrastRatio >= NormalTextAAAThreshold,
            LargeTextAA: contrastRatio >= LargeTextAAThreshold,
            LargeTextAAA: contrastRatio >= LargeTextAAAThreshold);

        return ColorContrastError.None;
    }

    public static string FormatContrastRatio(double contrastRatio)
        => contrastRatio.ToString("0.00", CultureInfo.InvariantCulture) + ":1";

    private static bool TryParseHexColor(string? input, out RgbaColor color)
    {
        color = default;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        ReadOnlySpan<char> hex = input.AsSpan().Trim();
        if (hex[0] == '#')
        {
            hex = hex[1..];
        }

        if (hex.Length is not (3 or 4 or 6 or 8))
        {
            return false;
        }

        foreach (char character in hex)
        {
            if (!char.IsAsciiHexDigit(character))
            {
                return false;
            }
        }

        // Copy up to 8 digits into a fixed buffer; short forms (#RGB and #RGBA) repeat each digit, so #F80 becomes #FF8800.
        Span<char> digits = stackalloc char[8];
        int digitCount = hex.Length;
        if (digitCount is 3 or 4)
        {
            for (int i = 0; i < digitCount; i++)
            {
                digits[i * 2] = hex[i];
                digits[i * 2 + 1] = hex[i];
            }

            digitCount *= 2;
        }
        else
        {
            hex.CopyTo(digits);
        }

        Span<byte> channels = stackalloc byte[4] { 0, 0, 0, 255 };
        for (int i = 0; i < digitCount / 2; i++)
        {
            if (!byte.TryParse(digits.Slice(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte channel))
            {
                return false;
            }

            channels[i] = channel;
        }

        color = new RgbaColor(channels[0], channels[1], channels[2], channels[3]);
        return true;
    }

    private static double ComputeRelativeLuminance(RgbaColor color)
        => (0.2126 * ToLinear(color.R)) + (0.7152 * ToLinear(color.G)) + (0.0722 * ToLinear(color.B));

    private static double ToLinear(byte channel)
    {
        const double LinearThreshold = 0.04045;

        double value = channel / 255.0;
        return value <= LinearThreshold
            ? value / 12.92
            : Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    private static RgbaColor CompositeOver(RgbaColor foreground, RgbaColor background)
    {
        if (foreground.A == byte.MaxValue)
        {
            return foreground;
        }

        if (foreground.A == 0)
        {
            return background;
        }

        double alpha = foreground.A / 255.0;
        return new RgbaColor(
            CompositeChannel(foreground.R, background.R, alpha),
            CompositeChannel(foreground.G, background.G, alpha),
            CompositeChannel(foreground.B, background.B, alpha),
            byte.MaxValue);

        static byte CompositeChannel(byte foregroundChannel, byte backgroundChannel, double alpha)
            => (byte)Math.Round((foregroundChannel * alpha) + (backgroundChannel * (1 - alpha)), MidpointRounding.AwayFromZero);
    }

    private readonly record struct RgbaColor(byte R, byte G, byte B, byte A)
    {
        public static RgbaColor White => new(255, 255, 255, 255);

        public string ToHexString()
            => "#" + R.ToString("X2", CultureInfo.InvariantCulture) + G.ToString("X2", CultureInfo.InvariantCulture) + B.ToString("X2", CultureInfo.InvariantCulture);
    }
}
