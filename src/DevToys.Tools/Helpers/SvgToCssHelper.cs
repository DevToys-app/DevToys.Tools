using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class SvgToCssHelper
{
    internal static bool TryConvert(string? svg, SvgToCssEncoding encoding, out string css, out string errorMessage)
    {
        css = string.Empty;

        if (string.IsNullOrWhiteSpace(svg))
        {
            errorMessage = "SVG content is required.";
            return false;
        }

        string trimmedSvg = svg.Trim();
        if (!TryValidateSvg(trimmedSvg, out errorMessage))
        {
            return false;
        }

        string dataUri = encoding switch
        {
            SvgToCssEncoding.UrlEncoded => "data:image/svg+xml," + UrlEncode(trimmedSvg),
            SvgToCssEncoding.Base64 => "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(trimmedSvg)),
            _ => throw new ArgumentOutOfRangeException(nameof(encoding)),
        };

        css = $"background-image: url(\"{dataUri}\");";
        return true;
    }

    private static bool TryValidateSvg(string svg, out string errorMessage)
    {
        errorMessage = string.Empty;

        try
        {
            using var stringReader = new StringReader(svg);
            using var xmlReader = XmlReader.Create(
                stringReader,
                new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                });
            var document = XDocument.Load(xmlReader);
            if (document.Root is null || document.Root.Name.LocalName != "svg")
            {
                errorMessage = "The root element must be <svg>.";
                return false;
            }
        }
        catch (XmlException)
        {
            errorMessage = "Invalid SVG: the input is not well-formed XML.";
            return false;
        }

        return true;
    }

    private static string UrlEncode(string value)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(value);
        var builder = new StringBuilder(bytes.Length * 3);
        foreach (byte currentByte in bytes)
        {
            if (IsUnreserved(currentByte))
            {
                builder.Append((char)currentByte);
            }
            else
            {
                builder.Append('%').Append(currentByte.ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return builder.ToString();
    }

    private static bool IsUnreserved(byte value)
    {
        return (value >= 'A' && value <= 'Z')
            || (value >= 'a' && value <= 'z')
            || (value >= '0' && value <= '9')
            || value == '-'
            || value == '_'
            || value == '.'
            || value == '~';
    }
}