using System.Globalization;
using System.Text;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Png.Chunks;
using SixLabors.ImageSharp.Metadata;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;

namespace DevToys.Tools.Helpers;

internal enum ImageMetadataError
{
    None,
    Empty,
    UnsupportedFormat,
    InvalidImage,
}

internal static class ImageMetadataHelper
{
    /// <summary>
    /// Reads the metadata (format, dimensions, EXIF and PNG text chunks) of an image from the given stream.
    /// </summary>
    internal static ImageMetadataError TryExtract(Stream stream, out string metadata)
    {
        Guard.IsNotNull(stream);

        metadata = string.Empty;

        if (stream.CanSeek)
        {
            stream.Position = 0;
            if (stream.Length == 0)
            {
                return ImageMetadataError.Empty;
            }
        }

        ImageInfo imageInfo;
        try
        {
            imageInfo = Image.Identify(stream);
        }
        catch (UnknownImageFormatException)
        {
            return ImageMetadataError.UnsupportedFormat;
        }
        catch (NotSupportedException)
        {
            return ImageMetadataError.UnsupportedFormat;
        }
        catch (ImageFormatException)
        {
            return ImageMetadataError.InvalidImage;
        }

        IImageFormat? format = imageInfo.Metadata.DecodedImageFormat;
        var builder = new StringBuilder();
        AppendLine(builder, $"Format: {format?.Name ?? "Unknown"}");
        AppendLine(builder, $"Width: {imageInfo.Width.ToString(CultureInfo.InvariantCulture)}");
        AppendLine(builder, $"Height: {imageInfo.Height.ToString(CultureInfo.InvariantCulture)}");

        if (imageInfo.Metadata.ExifProfile is { Values.Count: > 0 } exifProfile)
        {
            AppendLine(builder, "EXIF:");
            foreach (IExifValue value in exifProfile.Values.OrderBy(v => (int)v.Tag))
            {
                AppendLine(builder, $"  {value.Tag}: {FormatExifValue(value)}");
            }
        }

        if (imageInfo.Metadata.TryGetFormatMetadata(PngFormat.Instance, out PngMetadata? pngMetadata)
            && pngMetadata is not null
            && pngMetadata.TextData is { Count: > 0 } textData)
        {
            AppendLine(builder, "PNG text:");
            foreach (PngTextData text in textData)
            {
                AppendLine(builder, $"  {text.Keyword}: {text.Value}");
            }
        }

        metadata = builder.ToString().TrimEnd('\n');

        return ImageMetadataError.None;
    }

    private static void AppendLine(StringBuilder builder, string line)
    {
        builder.Append(line);
        builder.Append('\n');
    }

    private static string FormatExifValue(IExifValue value)
    {
        object? rawValue = value.GetValue();
        if (rawValue is null)
        {
            return string.Empty;
        }

        if (value.IsArray && rawValue is System.Collections.IEnumerable enumerable and not string)
        {
            return string.Join(", ", enumerable.Cast<object?>().Select(FormatExifScalar));
        }

        return FormatExifScalar(rawValue);
    }

    private static string FormatExifScalar(object? value)
    {
        return value switch
        {
            null => string.Empty,
            string text => text.TrimEnd('\0', ' '),
            Rational rational => rational.Numerator.ToString(CultureInfo.InvariantCulture)
                + "/"
                + rational.Denominator.ToString(CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };
    }
}
