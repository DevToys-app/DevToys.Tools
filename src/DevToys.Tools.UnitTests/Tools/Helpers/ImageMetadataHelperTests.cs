using System.Text;
using DevToys.Tools.Helpers;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Png.Chunks;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.PixelFormats;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class ImageMetadataHelperTests
{
    [Fact]
    public void Png_WithoutMetadata_ReturnsFormatAndDimensions()
    {
        byte[] bytes = CreateImageBytes(3, 2, PngFormat.Instance, configure: null);

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: PNG\n"
            + "Width: 3\n"
            + "Height: 2");
    }

    [Fact]
    public void Jpeg_WithoutMetadata_ReturnsFormatAndDimensions()
    {
        byte[] bytes = CreateImageBytes(4, 5, JpegFormat.Instance, configure: null);

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: JPEG\n"
            + "Width: 4\n"
            + "Height: 5");
    }

    [Fact]
    public void Png_WithTextChunks_IncludesTextData()
    {
        byte[] bytes = CreateImageBytes(
            2,
            2,
            PngFormat.Instance,
            image =>
            {
                var textData = image.Metadata.GetPngMetadata().TextData;
                textData.Add(new PngTextData("Comment", "Hello world", string.Empty, string.Empty));
                textData.Add(new PngTextData("Software", "DevToys", string.Empty, string.Empty));
            });

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: PNG\n"
            + "Width: 2\n"
            + "Height: 2\n"
            + "PNG text:\n"
            + "  Comment: Hello world\n"
            + "  Software: DevToys");
    }

    [Fact]
    public void Jpeg_WithExifProfile_IncludesExifValues()
    {
        byte[] bytes = CreateImageBytes(
            2,
            2,
            JpegFormat.Instance,
            image =>
            {
                var exif = new ExifProfile();
                exif.SetValue(ExifTag.Make, "Contoso");
                exif.SetValue(ExifTag.Model, "Camera X");
                exif.SetValue(ExifTag.Orientation, (ushort)1);
                exif.SetValue(ExifTag.ExposureTime, new Rational(1, 125));
                exif.SetValue(ExifTag.DateTimeOriginal, "2024:01:02 03:04:05");
                image.Metadata.ExifProfile = exif;
            });

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: JPEG\n"
            + "Width: 2\n"
            + "Height: 2\n"
            + "EXIF:\n"
            + "  Make: Contoso\n"
            + "  Model: Camera X\n"
            + "  Orientation: 1\n"
            + "  ExposureTime: 1/125\n"
            + "  DateTimeOriginal: 2024:01:02 03:04:05");
    }

    [Fact]
    public void Jpeg_WithExifArray_FormatsValuesAsCommaSeparatedList()
    {
        byte[] bytes = CreateImageBytes(
            2,
            2,
            JpegFormat.Instance,
            image =>
            {
                var exif = new ExifProfile();
                exif.SetValue(
                    ExifTag.WhitePoint,
                    new[]
                    {
                        new Rational(313, 1000),
                        new Rational(329, 1000),
                    });
                image.Metadata.ExifProfile = exif;
            });

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: JPEG\n"
            + "Width: 2\n"
            + "Height: 2\n"
            + "EXIF:\n"
            + "  WhitePoint: 313/1000, 329/1000");
    }

    [Fact]
    public void Png_WithExifProfile_IncludesExifValues()
    {
        byte[] bytes = CreateImageBytes(
            2,
            2,
            PngFormat.Instance,
            image =>
            {
                var exif = new ExifProfile();
                exif.SetValue(ExifTag.Software, "DevToys");
                image.Metadata.ExifProfile = exif;
            });

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: PNG\n"
            + "Width: 2\n"
            + "Height: 2\n"
            + "EXIF:\n"
            + "  Software: DevToys");
    }

    [Fact]
    public void EmptyStream_ReturnsEmptyError()
    {
        using var stream = new MemoryStream();

        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.Empty);
        metadata.Should().BeEmpty();
    }

    [Fact]
    public void NotAnImage_ReturnsUnsupportedFormatError()
    {
        byte[] bytes = Encoding.UTF8.GetBytes("This is definitely not an image.");

        using var stream = new MemoryStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.UnsupportedFormat);
        metadata.Should().BeEmpty();
    }

    [Fact]
    public void TruncatedPng_ReturnsInvalidImageError()
    {
        byte[] bytes = CreateImageBytes(16, 16, PngFormat.Instance, configure: null);

        using var stream = new MemoryStream(bytes[..24]);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.InvalidImage);
        metadata.Should().BeEmpty();
    }

    [Fact]
    public void StreamNotAtStart_IsReadFromBeginning()
    {
        byte[] bytes = CreateImageBytes(3, 2, PngFormat.Instance, configure: null);

        using var stream = new MemoryStream(bytes);
        stream.Seek(10, SeekOrigin.Begin);

        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: PNG\n"
            + "Width: 3\n"
            + "Height: 2");
    }

    [Fact]
    public void NonSeekableStream_ReturnsFormatAndDimensions()
    {
        byte[] bytes = CreateImageBytes(3, 2, PngFormat.Instance, configure: null);

        using var stream = new NonSeekableStream(bytes);
        ImageMetadataError error = ImageMetadataHelper.TryExtract(stream, out string metadata);

        error.Should().Be(ImageMetadataError.None);
        metadata.Should().Be(
            "Format: PNG\n"
            + "Width: 3\n"
            + "Height: 2");
    }

    private static byte[] CreateImageBytes(int width, int height, SixLabors.ImageSharp.Formats.IImageFormat format, Action<Image<Rgba32>> configure)
    {
        using var image = new Image<Rgba32>(width, height);
        configure?.Invoke(image);

        using var stream = new MemoryStream();
        image.Save(stream, format);
        return stream.ToArray();
    }

    private sealed class NonSeekableStream : Stream
    {
        private readonly Stream _inner;

        public NonSeekableStream(byte[] bytes)
        {
            _inner = new MemoryStream(bytes);
        }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return _inner.Read(buffer, offset, count);
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotSupportedException();
        }

        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
