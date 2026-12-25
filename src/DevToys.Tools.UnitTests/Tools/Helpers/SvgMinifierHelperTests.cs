using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class SvgMinifierHelperTests
{
    [Fact]
    public void MinifyShouldFailForEmptyInput()
    {
        ResultInfo<string> nullResult = SvgMinifierHelper.Minify(null);
        nullResult.HasSucceeded.Should().BeFalse();
        nullResult.Data.Should().BeEmpty();

        ResultInfo<string> emptyResult = SvgMinifierHelper.Minify(string.Empty);
        emptyResult.HasSucceeded.Should().BeFalse();
        emptyResult.Data.Should().BeEmpty();

        ResultInfo<string> whitespaceResult = SvgMinifierHelper.Minify("   \n\t  ");
        whitespaceResult.HasSucceeded.Should().BeFalse();
        whitespaceResult.Data.Should().BeEmpty();
    }

    [Fact]
    public void MinifyShouldRemoveCommentsAndInsignificantWhitespace()
    {
        string input = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"
            + "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\">\n"
            + "  <!-- a comment -->\n"
            + "  <g fill=\"none\" stroke=\"currentColor\">\n"
            + "    <path d=\"M0 0 L24 24\" />\n"
            + "    <circle cx=\"12\" cy=\"12\" r=\"10\"/>\n"
            + "  </g>\n"
            + "</svg>\n";
        string expected = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\">"
            + "<g fill=\"none\" stroke=\"currentColor\">"
            + "<path d=\"M0 0 L24 24\" />"
            + "<circle cx=\"12\" cy=\"12\" r=\"10\" />"
            + "</g></svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be(expected);
    }

    [Fact]
    public void MinifyShouldCollapseEmptySvg()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <!-- nothing here -->\n</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" />");
    }

    [Fact]
    public void MinifyShouldNormalizeSingleQuotedAttributes()
    {
        string input = "<svg xmlns='http://www.w3.org/2000/svg'>\n  <rect width='1' height='1'/>\n</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\" /></svg>");
    }

    [Fact]
    public void MinifyShouldRemoveMetadataAndEditorData()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\""
            + " xmlns:inkscape=\"http://www.inkscape.org/namespaces/inkscape\""
            + " xmlns:sodipodi=\"http://sodipodi.sourceforge.net/DTD/sodipodi-0.dtd\""
            + " xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\""
            + " xmlns:dc=\"http://purl.org/dc/elements/1.1/\""
            + " xmlns:cc=\"http://creativecommons.org/ns#\""
            + " width=\"16\" height=\"16\">\n"
            + "  <metadata>\n"
            + "    <rdf:RDF>\n"
            + "      <cc:Work rdf:about=\"\">\n"
            + "        <dc:format>image/svg+xml</dc:format>\n"
            + "      </cc:Work>\n"
            + "    </rdf:RDF>\n"
            + "  </metadata>\n"
            + "  <sodipodi:namedview id=\"base\" inkscape:zoom=\"1.0\"/>\n"
            + "  <g inkscape:label=\"Layer 1\" id=\"layer1\">\n"
            + "    <rect width=\"16\" height=\"16\"/>\n"
            + "  </g>\n"
            + "</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16\" height=\"16\"><g id=\"layer1\"><rect width=\"16\" height=\"16\" /></g></svg>");
    }

    [Fact]
    public void MinifyShouldRemoveEditorAttributesAndUnusedEditorNamespaceDeclarations()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\""
            + " xmlns:inkscape=\"http://www.inkscape.org/namespaces/inkscape\">"
            + "<rect inkscape:label=\"Background\" width=\"1\" height=\"1\"/></svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\" /></svg>");
    }

    [Fact]
    public void MinifyShouldKeepWhitespaceSensitiveElements()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n"
            + "  <style>\n"
            + "    .a { fill: red; }\n"
            + "  </style>\n"
            + "  <text x=\"0\" y=\"10\">Hello <tspan>world</tspan> !</text>\n"
            + "  <text>   </text>\n"
            + "  <title> My icon </title>\n"
            + "  <script><![CDATA[ if (a < b) { go(); } ]]></script>\n"
            + "</svg>";
        string expected = "<svg xmlns=\"http://www.w3.org/2000/svg\">"
            + "<style>\n    .a { fill: red; }\n  </style>"
            + "<text x=\"0\" y=\"10\">Hello <tspan>world</tspan> !</text>"
            + "<text>   </text>"
            + "<title> My icon </title>"
            + "<script><![CDATA[ if (a < b) { go(); } ]]></script>"
            + "</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be(expected);
    }

    [Fact]
    public void MinifyShouldRemoveDocumentType()
    {
        string input = "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd\">\n"
            + "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\"/></svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"1\" height=\"1\" /></svg>");
    }

    [Fact]
    public void MinifyShouldKeepXlinkAndCustomNamespaces()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\""
            + " xmlns:xlink=\"http://www.w3.org/1999/xlink\""
            + " xmlns:foo=\"http://example.com/foo\">"
            + "<image xlink:href=\"a.png\" width=\"1\" height=\"1\"/>"
            + "<foo:bar/></svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" xmlns:foo=\"http://example.com/foo\">"
            + "<image xlink:href=\"a.png\" width=\"1\" height=\"1\" /><foo:bar /></svg>");
    }

    [Fact]
    public void MinifyShouldCompactNestedGroups()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n"
            + "    <g>\n"
            + "        <g>\n"
            + "            <path d=\"M0 0L10 10\"/>\n"
            + "        </g>\n"
            + "    </g>\n"
            + "</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><g><g><path d=\"M0 0L10 10\" /></g></g></svg>");
    }

    [Fact]
    public void MinifyShouldKeepUnicodeText()
    {
        string input = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <text>你好 😀</text>\n</svg>";

        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeTrue();
        result.Data.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><text>你好 😀</text></svg>");
    }

    [Theory]
    [InlineData("<html><body /></html>")]
    [InlineData("<div/>")]
    public void MinifyShouldRejectNonSvgDocuments(string input)
    {
        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeFalse();
        result.Data.Should().Be("The input is not an SVG document: the root element must be <svg>.");
    }

    [Theory]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\"><g></svg>")]
    [InlineData("not xml at all")]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\">")]
    public void MinifyShouldReportXmlErrors(string input)
    {
        ResultInfo<string> result = SvgMinifierHelper.Minify(input);

        result.HasSucceeded.Should().BeFalse();
        result.Data.Should().NotBeNullOrEmpty();
    }
}
