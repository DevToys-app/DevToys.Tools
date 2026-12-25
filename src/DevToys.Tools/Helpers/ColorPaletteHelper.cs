using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace DevToys.Tools.Helpers;

internal enum ColorPaletteError
{
    None,
    Empty,
    InvalidFormat,
    InvalidComponent,
    OutOfRange
}

internal enum ColorPaletteScheme
{
    TintsAndShades,
    Complementary,
    Analogous,
    Triadic,
    Tetradic,
    SplitComplementary
}

internal readonly struct ColorPaletteColor
{
    internal ColorPaletteColor(byte r, byte g, byte b, double a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    internal byte R { get; }

    internal byte G { get; }

    internal byte B { get; }

    /// <summary>
    /// Gets the opacity, between 0 and 1.
    /// </summary>
    internal double A { get; }
}

/// <summary>
/// Generates color palettes (tints and shades, color harmonies) from a base color and describes every color
/// as HEX, RGB, RGBA and HSL.
/// </summary>
internal static class ColorPaletteHelper
{
    private static readonly int[] TintSteps = { 80, 60, 40, 20 };

    private static readonly int[] ShadeSteps = { 20, 40, 60, 80 };

    private static readonly Regex FunctionalPattern = new(
        @"^(rgba?|hsla?)\(([^()]*)\)$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex NumberPattern = new(
        @"^[+-]?(?:\d+(?:\.\d+)?|\.\d+)$",
        RegexOptions.CultureInvariant);

    private static readonly Regex PercentagePattern = new(
        @"^[+-]?(?:\d+(?:\.\d+)?|\.\d+)%?$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Tries to build the palette of the given color and describe it as JSON.
    /// </summary>
    /// <param name="input">A color written as HEX, rgb()/rgba() or hsl()/hsla().</param>
    /// <param name="scheme">The kind of palette to generate.</param>
    /// <param name="json">The JSON description of the palette when parsing succeeds.</param>
    /// <param name="errorDetail">The part of the input that caused the error when parsing fails.</param>
    /// <returns>The result of the parsing.</returns>
    internal static ColorPaletteError TryGeneratePalette(string? input, ColorPaletteScheme scheme, out string? json, out string? errorDetail)
    {
        json = null;
        errorDetail = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return ColorPaletteError.Empty;
        }

        string text = input.Trim();

        ColorPaletteError error = ParseColor(text, out ColorPaletteColor baseColor, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        json = BuildJson(baseColor, scheme);
        return ColorPaletteError.None;
    }

    internal static string GetSchemeName(ColorPaletteScheme scheme)
    {
        return scheme switch
        {
            ColorPaletteScheme.TintsAndShades => "Tints and shades",
            ColorPaletteScheme.Complementary => "Complementary",
            ColorPaletteScheme.Analogous => "Analogous",
            ColorPaletteScheme.Triadic => "Triadic",
            ColorPaletteScheme.Tetradic => "Tetradic",
            ColorPaletteScheme.SplitComplementary => "Split complementary",
            _ => throw new NotSupportedException()
        };
    }

    internal static (double Hue, double Saturation, double Lightness) RgbToHsl(ColorPaletteColor color)
    {
        double r = color.R / 255.0;
        double g = color.G / 255.0;
        double b = color.B / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double delta = max - min;
        double lightness = (max + min) / 2.0;
        double hue = 0.0;
        double saturation = 0.0;

        if (delta > 0.0)
        {
            saturation = lightness > 0.5
                ? delta / (2.0 - max - min)
                : delta / (max + min);

            if (max == r)
            {
                hue = ((g - b) / delta) + (g < b ? 6.0 : 0.0);
            }
            else if (max == g)
            {
                hue = ((b - r) / delta) + 2.0;
            }
            else
            {
                hue = ((r - g) / delta) + 4.0;
            }

            hue *= 60.0;
        }

        return (hue, saturation * 100.0, lightness * 100.0);
    }

    internal static (byte R, byte G, byte B) HslToRgb(double hue, double saturation, double lightness)
    {
        hue = ((hue % 360.0) + 360.0) % 360.0;
        saturation = Math.Clamp(saturation, 0.0, 100.0) / 100.0;
        lightness = Math.Clamp(lightness, 0.0, 100.0) / 100.0;

        double c = (1.0 - Math.Abs((2.0 * lightness) - 1.0)) * saturation;
        double x = c * (1.0 - Math.Abs(((hue / 60.0) % 2.0) - 1.0));
        double m = lightness - (c / 2.0);

        double r;
        double g;
        double b;

        if (hue < 60.0)
        {
            (r, g, b) = (c, x, 0.0);
        }
        else if (hue < 120.0)
        {
            (r, g, b) = (x, c, 0.0);
        }
        else if (hue < 180.0)
        {
            (r, g, b) = (0.0, c, x);
        }
        else if (hue < 240.0)
        {
            (r, g, b) = (0.0, x, c);
        }
        else if (hue < 300.0)
        {
            (r, g, b) = (x, 0.0, c);
        }
        else
        {
            (r, g, b) = (c, 0.0, x);
        }

        return (ToByte((r + m) * 255.0), ToByte((g + m) * 255.0), ToByte((b + m) * 255.0));
    }

    internal static string ToHex(ColorPaletteColor color)
    {
        string hex = "#"
            + color.R.ToString("X2", CultureInfo.InvariantCulture)
            + color.G.ToString("X2", CultureInfo.InvariantCulture)
            + color.B.ToString("X2", CultureInfo.InvariantCulture);

        if (color.A < 1.0)
        {
            hex += ToAlphaByte(color.A).ToString("X2", CultureInfo.InvariantCulture);
        }

        return hex;
    }

    internal static string ToRgbString(ColorPaletteColor color)
    {
        return string.Format(CultureInfo.InvariantCulture, "rgb({0}, {1}, {2})", color.R, color.G, color.B);
    }

    internal static string ToRgbaString(ColorPaletteColor color)
    {
        double alpha = Math.Round(color.A, 2, MidpointRounding.AwayFromZero);
        return string.Format(
            CultureInfo.InvariantCulture,
            "rgba({0}, {1}, {2}, {3})",
            color.R,
            color.G,
            color.B,
            alpha.ToString("0.##", CultureInfo.InvariantCulture));
    }

    internal static string ToHslString(ColorPaletteColor color)
    {
        (double hue, double saturation, double lightness) = RgbToHsl(color);
        int h = (int)Math.Round(hue, MidpointRounding.AwayFromZero) % 360;
        int s = (int)Math.Round(saturation, MidpointRounding.AwayFromZero);
        int l = (int)Math.Round(lightness, MidpointRounding.AwayFromZero);

        return string.Format(CultureInfo.InvariantCulture, "hsl({0}, {1}%, {2}%)", h, s, l);
    }

    private static ColorPaletteError ParseColor(string text, out ColorPaletteColor color, out string? errorDetail)
    {
        color = default;

        if (text[0] == '#')
        {
            return ParseHex(text, text[1..], out color, out errorDetail);
        }

        Match functional = FunctionalPattern.Match(text);
        if (functional.Success)
        {
            string function = functional.Groups[1].Value;
            string[] parts = functional.Groups[2].Value.Split(',');
            if (parts.Length < 3 || parts.Length > 4)
            {
                errorDetail = text;
                return ColorPaletteError.InvalidFormat;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            return function.StartsWith("rgb", StringComparison.OrdinalIgnoreCase)
                ? ParseRgbFunction(parts, out color, out errorDetail)
                : ParseHslFunction(parts, out color, out errorDetail);
        }

        if (IsHex(text))
        {
            return ParseHex(text, text, out color, out errorDetail);
        }

        errorDetail = text;
        return ColorPaletteError.InvalidFormat;
    }

    private static ColorPaletteError ParseHex(string text, string hex, out ColorPaletteColor color, out string? errorDetail)
    {
        color = default;
        errorDetail = null;

        if (hex.Length is not (3 or 4 or 6 or 8) || !IsHex(hex))
        {
            errorDetail = text;
            return ColorPaletteError.InvalidFormat;
        }

        byte r;
        byte g;
        byte b;
        double a = 1.0;

        if (hex.Length is 3 or 4)
        {
            r = (byte)(HexValue(hex[0]) * 17);
            g = (byte)(HexValue(hex[1]) * 17);
            b = (byte)(HexValue(hex[2]) * 17);
            if (hex.Length == 4)
            {
                a = (HexValue(hex[3]) * 17) / 255.0;
            }
        }
        else
        {
            r = (byte)((HexValue(hex[0]) << 4) | HexValue(hex[1]));
            g = (byte)((HexValue(hex[2]) << 4) | HexValue(hex[3]));
            b = (byte)((HexValue(hex[4]) << 4) | HexValue(hex[5]));
            if (hex.Length == 8)
            {
                a = ((HexValue(hex[6]) << 4) | HexValue(hex[7])) / 255.0;
            }
        }

        color = new ColorPaletteColor(r, g, b, a);
        return ColorPaletteError.None;
    }

    private static ColorPaletteError ParseRgbFunction(string[] parts, out ColorPaletteColor color, out string? errorDetail)
    {
        color = default;

        ColorPaletteError error = ParseComponent(parts[0], NumberPattern, 0.0, 255.0, out double r, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        error = ParseComponent(parts[1], NumberPattern, 0.0, 255.0, out double g, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        error = ParseComponent(parts[2], NumberPattern, 0.0, 255.0, out double b, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        double a = 1.0;
        if (parts.Length == 4)
        {
            error = ParseAlpha(parts[3], out a, out errorDetail);
            if (error != ColorPaletteError.None)
            {
                return error;
            }
        }

        color = new ColorPaletteColor(ToByte(r), ToByte(g), ToByte(b), a);
        return ColorPaletteError.None;
    }

    private static ColorPaletteError ParseHslFunction(string[] parts, out ColorPaletteColor color, out string? errorDetail)
    {
        color = default;

        ColorPaletteError error = ParseComponent(parts[0], NumberPattern, 0.0, 360.0, out double h, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        error = ParseComponent(parts[1], PercentagePattern, 0.0, 100.0, out double s, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        error = ParseComponent(parts[2], PercentagePattern, 0.0, 100.0, out double l, out errorDetail);
        if (error != ColorPaletteError.None)
        {
            return error;
        }

        double a = 1.0;
        if (parts.Length == 4)
        {
            error = ParseAlpha(parts[3], out a, out errorDetail);
            if (error != ColorPaletteError.None)
            {
                return error;
            }
        }

        (byte r, byte g, byte b) = HslToRgb(h, s, l);
        color = new ColorPaletteColor(r, g, b, a);
        return ColorPaletteError.None;
    }

    private static ColorPaletteError ParseComponent(string text, Regex pattern, double min, double max, out double value, out string? errorDetail)
    {
        value = 0.0;
        errorDetail = null;

        if (!pattern.IsMatch(text)
            || !double.TryParse(text.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
        {
            errorDetail = text;
            return ColorPaletteError.InvalidComponent;
        }

        if (parsed < min || parsed > max)
        {
            errorDetail = text;
            return ColorPaletteError.OutOfRange;
        }

        value = parsed;
        return ColorPaletteError.None;
    }

    private static ColorPaletteError ParseAlpha(string text, out double alpha, out string? errorDetail)
    {
        alpha = 1.0;
        errorDetail = null;

        bool percentage = text.EndsWith('%');
        string number = percentage ? text[..^1] : text;

        if (!NumberPattern.IsMatch(number)
            || !double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
        {
            errorDetail = text;
            return ColorPaletteError.InvalidComponent;
        }

        double value = percentage ? parsed / 100.0 : parsed;
        if (value < 0.0 || value > 1.0)
        {
            errorDetail = text;
            return ColorPaletteError.OutOfRange;
        }

        alpha = value;
        return ColorPaletteError.None;
    }

    private static bool IsHex(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        foreach (char c in text)
        {
            if (!IsHexDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsHexDigit(char c)
    {
        return (c >= '0' && c <= '9')
            || (c >= 'a' && c <= 'f')
            || (c >= 'A' && c <= 'F');
    }

    private static int HexValue(char c)
    {
        if (c >= '0' && c <= '9')
        {
            return c - '0';
        }

        if (c >= 'a' && c <= 'f')
        {
            return c - 'a' + 10;
        }

        return c - 'A' + 10;
    }

    private static byte ToAlphaByte(double alpha)
    {
        return ToByte(alpha * 255.0);
    }

    private static byte ToByte(double value)
    {
        return (byte)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), 0, 255);
    }

    private static ColorPaletteColor Mix(ColorPaletteColor color, byte target, double amount)
    {
        return new ColorPaletteColor(
            MixChannel(color.R, target, amount),
            MixChannel(color.G, target, amount),
            MixChannel(color.B, target, amount),
            color.A);
    }

    private static byte MixChannel(byte channel, byte target, double amount)
    {
        return ToByte(channel + ((target - channel) * amount));
    }

    private static ColorPaletteColor RotateHue(ColorPaletteColor baseColor, double hue, double saturation, double lightness, double delta)
    {
        (byte r, byte g, byte b) = HslToRgb(hue + delta, saturation, lightness);
        return new ColorPaletteColor(r, g, b, baseColor.A);
    }

    private static List<(string Label, ColorPaletteColor Color)> BuildPalette(ColorPaletteColor baseColor, ColorPaletteScheme scheme)
    {
        var colors = new List<(string Label, ColorPaletteColor Color)>();
        (double hue, double saturation, double lightness) = RgbToHsl(baseColor);

        switch (scheme)
        {
            case ColorPaletteScheme.TintsAndShades:
                foreach (int step in TintSteps)
                {
                    colors.Add(("Tint " + step.ToString(CultureInfo.InvariantCulture) + "%", Mix(baseColor, 255, step / 100.0)));
                }

                colors.Add(("Base", baseColor));

                foreach (int step in ShadeSteps)
                {
                    colors.Add(("Shade " + step.ToString(CultureInfo.InvariantCulture) + "%", Mix(baseColor, 0, step / 100.0)));
                }

                break;

            case ColorPaletteScheme.Complementary:
                colors.Add(("Base", baseColor));
                colors.Add(("Complementary", RotateHue(baseColor, hue, saturation, lightness, 180.0)));
                break;

            case ColorPaletteScheme.Analogous:
                colors.Add(("Analogous -30°", RotateHue(baseColor, hue, saturation, lightness, -30.0)));
                colors.Add(("Base", baseColor));
                colors.Add(("Analogous +30°", RotateHue(baseColor, hue, saturation, lightness, 30.0)));
                break;

            case ColorPaletteScheme.Triadic:
                colors.Add(("Base", baseColor));
                colors.Add(("Triadic +120°", RotateHue(baseColor, hue, saturation, lightness, 120.0)));
                colors.Add(("Triadic +240°", RotateHue(baseColor, hue, saturation, lightness, 240.0)));
                break;

            case ColorPaletteScheme.Tetradic:
                colors.Add(("Base", baseColor));
                colors.Add(("Tetradic +90°", RotateHue(baseColor, hue, saturation, lightness, 90.0)));
                colors.Add(("Tetradic +180°", RotateHue(baseColor, hue, saturation, lightness, 180.0)));
                colors.Add(("Tetradic +270°", RotateHue(baseColor, hue, saturation, lightness, 270.0)));
                break;

            case ColorPaletteScheme.SplitComplementary:
                colors.Add(("Base", baseColor));
                colors.Add(("Split complementary +150°", RotateHue(baseColor, hue, saturation, lightness, 150.0)));
                colors.Add(("Split complementary +210°", RotateHue(baseColor, hue, saturation, lightness, 210.0)));
                break;

            default:
                throw new NotSupportedException();
        }

        return colors;
    }

    private static string BuildJson(ColorPaletteColor baseColor, ColorPaletteScheme scheme)
    {
        var stringBuilder = new StringBuilder();
        using (var stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
        using (var jsonWriter = new JsonTextWriter(stringWriter))
        {
            jsonWriter.Formatting = Formatting.Indented;
            jsonWriter.IndentChar = ' ';
            jsonWriter.Indentation = 2;

            jsonWriter.WriteStartObject();
            jsonWriter.WritePropertyName("baseColor");
            jsonWriter.WriteValue(ToHex(baseColor));
            jsonWriter.WritePropertyName("scheme");
            jsonWriter.WriteValue(GetSchemeName(scheme));

            jsonWriter.WritePropertyName("colors");
            jsonWriter.WriteStartArray();
            foreach ((string label, ColorPaletteColor color) in BuildPalette(baseColor, scheme))
            {
                jsonWriter.WriteStartObject();
                jsonWriter.WritePropertyName("label");
                jsonWriter.WriteValue(label);
                jsonWriter.WritePropertyName("hex");
                jsonWriter.WriteValue(ToHex(color));
                jsonWriter.WritePropertyName("rgb");
                jsonWriter.WriteValue(ToRgbString(color));
                jsonWriter.WritePropertyName("rgba");
                jsonWriter.WriteValue(ToRgbaString(color));
                jsonWriter.WritePropertyName("hsl");
                jsonWriter.WriteValue(ToHslString(color));
                jsonWriter.WriteEndObject();
            }

            jsonWriter.WriteEndArray();
            jsonWriter.WriteEndObject();
        }

        return stringBuilder.ToString();
    }
}
