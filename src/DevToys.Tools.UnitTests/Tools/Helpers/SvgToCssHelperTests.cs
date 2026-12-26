using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class SvgToCssHelperTests
{
    private const string SimpleSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><rect width=\"10\" height=\"10\" fill=\"#ff0000\"/></svg>";

    [Fact]
    internal void ConvertUrlEncodedTrimsOuterWhitespace()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "  \n" + SimpleSvg + "\n  ",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be(
            "background-image: url(\"data:image/svg+xml,"
            + "%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%20width%3D%2210%22%20height%3D%2210%22%3E"
            + "%3Crect%20width%3D%2210%22%20height%3D%2210%22%20fill%3D%22%23ff0000%22%2F%3E%3C%2Fsvg%3E\");");
    }

    [Fact]
    internal void ConvertBase64TrimsOuterWhitespace()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "\n" + SimpleSvg + "\n\t",
            SvgToCssEncoding.Base64,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be(
            "background-image: url(\"data:image/svg+xml;base64,"
            + "PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIxMCIgaGVpZ2h0PSIxMCI+"
            + "PHJlY3Qgd2lkdGg9IjEwIiBoZWlnaHQ9IjEwIiBmaWxsPSIjZmYwMDAwIi8+PC9zdmc+\");");
    }

    [Fact]
    internal void ConvertUrlEncodedPreservesInternalWhitespace()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg>\n  <rect />\n</svg>\n",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be("background-image: url(\"data:image/svg+xml,%3Csvg%3E%0A%20%20%3Crect%20%2F%3E%0A%3C%2Fsvg%3E\");");
    }

    [Fact]
    internal void ConvertBase64PreservesInternalWhitespace()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            " \n<svg>\n  <rect />\n</svg>\n ",
            SvgToCssEncoding.Base64,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be("background-image: url(\"data:image/svg+xml;base64,PHN2Zz4KICA8cmVjdCAvPgo8L3N2Zz4=\");");
    }

    [Fact]
    internal void ConvertUrlEncodedEncodesUtf8()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg xmlns=\"http://www.w3.org/2000/svg\"><text>你好</text></svg>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be(
            "background-image: url(\"data:image/svg+xml,"
            + "%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%3E"
            + "%3Ctext%3E%E4%BD%A0%E5%A5%BD%3C%2Ftext%3E%3C%2Fsvg%3E\");");
    }

    [Fact]
    internal void ConvertBase64EncodesUtf8()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg xmlns=\"http://www.w3.org/2000/svg\"><text>你好</text></svg>",
            SvgToCssEncoding.Base64,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be(
            "background-image: url(\"data:image/svg+xml;base64,"
            + "PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPjx0ZXh0PuS9oOWlvTwvdGV4dD48L3N2Zz4=\");");
    }

    [Fact]
    internal void ConvertUrlEncodedKeepsUnreservedCharacters()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg id=\"a_b-c.d~e\"/>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be("background-image: url(\"data:image/svg+xml,%3Csvg%20id%3D%22a_b-c.d~e%22%2F%3E\");");
    }

    [Fact]
    internal void ConvertUrlEncodedEscapesQuotesAndHash()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg data-x='a&amp;b'/>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        css.Should().Be("background-image: url(\"data:image/svg+xml,%3Csvg%20data-x%3D%27a%26amp%3Bb%27%2F%3E\");");
    }

    [Fact]
    internal void ConvertSvgWithXmlDeclaration()
    {
        string svg = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<svg xmlns=\"http://www.w3.org/2000/svg\"><circle cx=\"5\" cy=\"5\" r=\"4\"/></svg>";

        bool urlEncodedSucceeded = SvgToCssHelper.TryConvert(svg, SvgToCssEncoding.UrlEncoded, out string urlEncodedCss, out string urlEncodedError);
        bool base64Succeeded = SvgToCssHelper.TryConvert(svg, SvgToCssEncoding.Base64, out string base64Css, out string base64Error);

        urlEncodedSucceeded.Should().BeTrue();
        urlEncodedError.Should().BeEmpty();
        urlEncodedCss.Should().StartWith("background-image: url(\"data:image/svg+xml,%3C%3Fxml");
        base64Succeeded.Should().BeTrue();
        base64Error.Should().BeEmpty();
        base64Css.Should().Be(
            "background-image: url(\"data:image/svg+xml;base64,"
            + "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiPz4KPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPjxjaXJjbGUgY3g9IjUiIGN5PSI1IiByPSI0Ii8+PC9zdmc+\");");
    }

    [Fact]
    internal void ConvertMalformedXmlReturnsError()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<svg><rect></svg>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("Invalid SVG: the input is not well-formed XML.");
    }

    [Fact]
    internal void ConvertWrongRootElementReturnsError()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<html><body>hello</body></html>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("The root element must be <svg>.");
    }

    [Fact]
    internal void ConvertUppercaseRootElementReturnsError()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<SVG></SVG>",
            SvgToCssEncoding.Base64,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("The root element must be <svg>.");
    }

    [Fact]
    internal void ConvertDoctypeIsRejected()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            "<!DOCTYPE svg [<!ENTITY x \"y\">]><svg>&x;</svg>",
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("Invalid SVG: the input is not well-formed XML.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    internal void ConvertEmptyInputReturnsError(string input)
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            input,
            SvgToCssEncoding.UrlEncoded,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("SVG content is required.");
    }

    [Fact]
    internal void ConvertNullInputReturnsError()
    {
        bool succeeded = SvgToCssHelper.TryConvert(
            null,
            SvgToCssEncoding.Base64,
            out string css,
            out string error);

        succeeded.Should().BeFalse();
        css.Should().BeEmpty();
        error.Should().Be("SVG content is required.");
    }
}