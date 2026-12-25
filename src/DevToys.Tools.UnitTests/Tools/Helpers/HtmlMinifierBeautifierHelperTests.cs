using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class HtmlMinifierBeautifierHelperTests
{
    // ---------- Minify ----------

    [Fact]
    public void MinifyFullDocument()
    {
        string input = Lines(
            "<!DOCTYPE html>",
            "<html>",
            "  <head>",
            "    <title>Test</title>",
            "  </head>",
            "  <body>",
            "    <h1 class=\"title\"   id=\"x\" >Hello   World</h1>",
            "  </body>",
            "</html>");

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<!DOCTYPE html><html><head><title>Test</title></head><body><h1 class=\"title\" id=\"x\">Hello World</h1></body></html>");
    }

    [Fact]
    public void MinifyRemovesComments()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div><!-- comment --><p>Hi</p></div>", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<div><p>Hi</p></div>");
    }

    [Fact]
    public void MinifyKeepsConditionalComments()
    {
        const string Input = "<!--[if IE 8]><link rel=\"stylesheet\" href=\"ie8.css\"><![endif]--><div>ok</div>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyKeepsSpacesBetweenInlineElements()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<p><span>a</span> <span>b</span></p>", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<p><span>a</span> <span>b</span></p>");
    }

    [Fact]
    public void MinifyRemovesWhitespaceBetweenBlockElements()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div>a</div>   <div>b</div>", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<div>a</div><div>b</div>");
    }

    [Fact]
    public void MinifyTrimsWhitespaceAroundDocumentAndBlockBoundaries()
    {
        string result = HtmlMinifierBeautifierHelper.Format("  <p>  hello  </p>  ", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<p>hello</p>");
    }

    [Fact]
    public void MinifyKeepsSpacesInsideInlineElements()
    {
        const string Input = "<p>Hello <b> world </b> !</p>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyCollapsesSpacesAcrossRemovedComment()
    {
        string result = HtmlMinifierBeautifierHelper.Format("a <!-- c --> b", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("a b");
    }

    [Fact]
    public void MinifyPreservesPreContent()
    {
        string input = "<div><pre>  keep" + Environment.NewLine + "   this  </pre></div>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(input);
    }

    [Fact]
    public void MinifyPreservesScriptAndStyleContent()
    {
        string input = "<script>" + Environment.NewLine
            + "  var a = 1; //  two  spaces" + Environment.NewLine
            + "</script><style> body { color: red; } </style>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(input);
    }

    [Fact]
    public void MinifyNormalizesAttributes()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<input type = \"text\"   disabled >", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<input type=\"text\" disabled>");
    }

    [Fact]
    public void MinifyKeepsQuotedAndUnquotedAttributeValues()
    {
        const string Input = "<a href='/x/y' data-id=42 target=_blank>link</a>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyNormalizesVoidAndSelfClosingTags()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<br /><hr   /><img src=\"a.png\" />", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<br/><hr/><img src=\"a.png\"/>");
    }

    [Fact]
    public void MinifyKeepsStrayLessThanAsText()
    {
        const string Input = "a < b and c<5";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyKeepsNonBreakingSpaces()
    {
        const string Input = "<p>a&nbsp;&nbsp;b\u00A0\u00A0c</p>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyReturnsEmptyStringForEmptyInput()
    {
        HtmlMinifierBeautifierHelper.Format(string.Empty, HtmlFormattingMode.Minify, Indentation.TwoSpaces).Should().BeEmpty();
    }

    [Fact]
    public void MinifyPreservesTagAndAttributeCasing()
    {
        const string Input = "<DIV CLASS=\"x\">A</DIV>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyKeepsAngleBracketsInsideQuotedAttributeValues()
    {
        const string Input = "<div title=\"a > b\">x</div>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyNormalizesDoctypeWhitespace()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<!DOCTYPE   html>", HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<!DOCTYPE html>");
    }

    [Fact]
    public void MinifyKeepsTrailingSlashInUnquotedAttributeValue()
    {
        const string Input = "<a href=/docs/getting-started/>Docs</a>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyNormalizesTagsSplitAcrossLines()
    {
        string input = "<div" + Environment.NewLine + "  class=\"a\"" + Environment.NewLine + "  id=\"b\"" + Environment.NewLine + ">text</div>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be("<div class=\"a\" id=\"b\">text</div>");
    }

    [Fact]
    public void MinifyKeepsTitleContentVerbatim()
    {
        const string Input = "<title>  My   Page  </title>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    [Fact]
    public void MinifyKeepsSvgInlineAndVerbatim()
    {
        const string Input = "<p>Icon <svg viewBox=\"0 0 10 10\"><circle cx=\"5\" cy=\"5\" r=\"4\"/></svg> end</p>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Minify, Indentation.TwoSpaces);

        result.Should().Be(Input);
    }

    // ---------- Beautify ----------

    [Fact]
    public void BeautifyFullDocument()
    {
        string input = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1 class=\"title\" id=\"x\">Hello World</h1></body></html>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<!DOCTYPE html>",
            "<html>",
            "  <head>",
            "    <title>Test</title>",
            "  </head>",
            "  <body>",
            "    <h1 class=\"title\" id=\"x\">",
            "      Hello World",
            "    </h1>",
            "  </body>",
            "</html>"));
    }

    [Fact]
    public void BeautifyKeepsInlineElementsOnOneLine()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<p>Hello <b>world</b>!</p>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<p>",
            "  Hello <b>world</b>!",
            "</p>"));
    }

    [Fact]
    public void BeautifyIndentsNestedBlocks()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div><div><span>a</span> <span>b</span></div></div>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<div>",
            "  <div>",
            "    <span>a</span> <span>b</span>",
            "  </div>",
            "</div>"));
    }

    [Fact]
    public void BeautifyHandlesVoidElements()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div><br><hr><img src=\"x.png\"></div>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<div>",
            "  <br>",
            "  <hr>",
            "  <img src=\"x.png\">",
            "</div>"));
    }

    [Fact]
    public void BeautifyKeepsScriptAndStyleAsBlocks()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<body><script>var a=1;</script><style>body{color:red}</style></body>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<body>",
            "  <script>var a=1;</script>",
            "  <style>body{color:red}</style>",
            "</body>"));
    }

    [Fact]
    public void BeautifyPreservesMultilineScriptContent()
    {
        string input = "<script>" + Environment.NewLine + "  var a = 1;" + Environment.NewLine + "</script>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(input);
    }

    [Fact]
    public void BeautifyPreservesPreContent()
    {
        string input = "<div><pre>  a" + Environment.NewLine + "   b  </pre></div>";

        string result = HtmlMinifierBeautifierHelper.Format(input, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<div>",
            "  <pre>  a",
            "   b  </pre>",
            "</div>"));
    }

    [Fact]
    public void BeautifyPutsCommentsOnTheirOwnLines()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div><!-- note --><p>a</p><!-- tail --></div>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<div>",
            "  <!-- note -->",
            "  <p>",
            "    a",
            "  </p>",
            "  <!-- tail -->",
            "</div>"));
    }

    [Fact]
    public void BeautifyKeepsCommentInlineInsideInlineContent()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<p><span>a<!--x-->b</span></p>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<p>",
            "  <span>a<!--x-->b</span>",
            "</p>"));
    }

    [Fact]
    public void BeautifyHonorsIndentationSetting()
    {
        const string Input = "<ul><li>a</li><li>b</li></ul>";

        string fourSpaces = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Beautify, Indentation.FourSpaces);
        fourSpaces.Should().Be(Lines(
            "<ul>",
            "    <li>",
            "        a",
            "    </li>",
            "    <li>",
            "        b",
            "    </li>",
            "</ul>"));

        string oneTab = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Beautify, Indentation.OneTab);
        oneTab.Should().Be(Lines(
            "<ul>",
            "\t<li>",
            "\t\ta",
            "\t</li>",
            "\t<li>",
            "\t\tb",
            "\t</li>",
            "</ul>"));
    }

    [Fact]
    public void BeautifyIsIdempotent()
    {
        const string Input = "<div><p>a</p></div>";

        string first = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);
        string second = HtmlMinifierBeautifierHelper.Format(first, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        first.Should().Be(Lines(
            "<div>",
            "  <p>",
            "    a",
            "  </p>",
            "</div>"));
        second.Should().Be(first);
    }

    [Fact]
    public void BeautifyNormalizesAttributes()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<div   class=\"a\"   id=\"b\" >x</div>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<div class=\"a\" id=\"b\">",
            "  x",
            "</div>"));
    }

    [Fact]
    public void BeautifyCollapsesInlineWhitespace()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<p>Hello   <b>world</b>   !</p>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<p>",
            "  Hello <b>world</b> !",
            "</p>"));
    }

    [Fact]
    public void BeautifyKeepsInlineRawElementsOnTheLine()
    {
        string result = HtmlMinifierBeautifierHelper.Format("<form><textarea>  x </textarea></form>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<form>",
            "  <textarea>  x </textarea>",
            "</form>"));
    }

    [Fact]
    public void BeautifyKeepsSvgInlineAndVerbatim()
    {
        const string Input = "<p>Icon <svg viewBox=\"0 0 10 10\"><circle cx=\"5\" cy=\"5\" r=\"4\"/></svg> end</p>";

        string result = HtmlMinifierBeautifierHelper.Format(Input, HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "<p>",
            "  Icon <svg viewBox=\"0 0 10 10\"><circle cx=\"5\" cy=\"5\" r=\"4\"/></svg> end",
            "</p>"));
    }

    [Fact]
    public void BeautifyToleratesStrayClosingTag()
    {
        string result = HtmlMinifierBeautifierHelper.Format("</div><p>a</p>", HtmlFormattingMode.Beautify, Indentation.TwoSpaces);

        result.Should().Be(Lines(
            "</div>",
            "<p>",
            "  a",
            "</p>"));
    }

    [Fact]
    public void BeautifyReturnsEmptyStringForEmptyInput()
    {
        HtmlMinifierBeautifierHelper.Format(string.Empty, HtmlFormattingMode.Beautify, Indentation.TwoSpaces).Should().BeEmpty();
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}
