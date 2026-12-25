using DevToys.Tools.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Pbm;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Tga;
using SixLabors.ImageSharp.Formats.Tiff;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.Helpers;

internal static class ImageHelper
{
    internal const int MinQuality = 1;
    internal const int MaxQuality = 100;
    internal const int DefaultQuality = 75;

    internal static int NormalizeQuality(int? quality)
        => quality is null ? DefaultQuality : Math.Clamp(quality.Value, MinQuality, MaxQuality);

    internal static Task SaveAsync(Stream destinationStream, Image<Rgba32> image, ImageConverterSupportedFormat format, CancellationToken cancellationToken, int? quality = null)
    {
        if (format is ImageConverterSupportedFormat.JPEG or ImageConverterSupportedFormat.WEBP)
        {
            // Both encoders default to a quality of 75. Values outside 1..100 are clamped.
            int normalizedQuality = NormalizeQuality(quality);

            IImageEncoder encoder
                = format is ImageConverterSupportedFormat.JPEG
                    ? new JpegEncoder { Quality = normalizedQuality }
                    : new WebpEncoder { FileFormat = WebpFileFormatType.Lossy, Quality = normalizedQuality };

            return image.SaveAsync(destinationStream, encoder, cancellationToken);
        }

        IImageFormat? imageFormat
            = format switch
            {
                ImageConverterSupportedFormat.BMP => BmpFormat.Instance,
                ImageConverterSupportedFormat.PBM => PbmFormat.Instance,
                ImageConverterSupportedFormat.PNG => PngFormat.Instance,
                ImageConverterSupportedFormat.TGA => TgaFormat.Instance,
                ImageConverterSupportedFormat.TIFF => TiffFormat.Instance,
                _ => null,
            };

        if (imageFormat is null)
        {
            ThrowHelper.ThrowNotSupportedException();
        }

        return image.SaveAsync(destinationStream, imageFormat, cancellationToken);
    }

    internal static async Task<Image<Rgba32>> LoadImageFromFileAsync(FileInfo file, CancellationToken cancellationToken)
    {
        using Stream inputFileStream = file.OpenRead();
        return await Image.LoadAsync<Rgba32>(inputFileStream, cancellationToken);
    }

    internal static async Task<Image<Rgba32>> LoadImageFromFileAsync(SandboxedFileReader file, CancellationToken cancellationToken)
    {
        using Stream inputFileStream = await file.GetNewAccessToFileContentAsync(cancellationToken);
        return await Image.LoadAsync<Rgba32>(inputFileStream, cancellationToken);
    }
}
