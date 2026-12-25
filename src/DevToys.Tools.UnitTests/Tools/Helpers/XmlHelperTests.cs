using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class XmlHelperTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData(" ", "")]
    [InlineData("<xml />", "<xml />")]
    [InlineData("<root><xml /></root>", "<root>\r\n  <xml />\r\n</root>")]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n  <xml test=\"true\" />\r\n</root>", false)]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n  <xml\r\n    test=\"true\" />\r\n</root>", true)]
    public void FormatTwoSpaces(string input, string expectedResult, bool newLineOnAttributes = false)
    {
        expectedResult = expectedResult.Replace("\r\n", Environment.NewLine);
        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, newLineOnAttributes, new MockILogger());
        actual.Data.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData(" ", "")]
    [InlineData("<xml />", "<xml />")]
    [InlineData("<root><xml /></root>", "<root>\r\n    <xml />\r\n</root>")]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n    <xml test=\"true\" />\r\n</root>", false)]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n    <xml\r\n        test=\"true\" />\r\n</root>", true)]
    public void FormatFourSpaces(string input, string expectedResult, bool newLineOnAttributes = false)
    {
        expectedResult = expectedResult.Replace("\r\n", Environment.NewLine);
        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.FourSpaces, newLineOnAttributes, new MockILogger());
        actual.Data.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData(" ", "")]
    [InlineData("<xml />", "<xml />")]
    [InlineData("<root><xml /></root>", "<root>\r\n\t<xml />\r\n</root>")]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n\t<xml test=\"true\" />\r\n</root>", false)]
    [InlineData("<root><xml test=\"true\" /></root>", "<root>\r\n\t<xml\r\n\t\ttest=\"true\" />\r\n</root>", true)]
    public void FormatOneTab(string input, string expectedResult, bool newLineOnAttributes = false)
    {
        expectedResult = expectedResult.Replace("\r\n", Environment.NewLine);
        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.OneTab, newLineOnAttributes, new MockILogger());
        actual.Data.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData(" ", "")]
    [InlineData("<xml />", "<xml />")]
    [InlineData("<root>\r\n    <xml />\r\n</root>", "<root><xml /></root>")]
    [InlineData("<root>\r\n      <xml />\r\n</root>", "<root><xml /></root>")]
    [InlineData("<root>\r\n    <xml test=\"true\" />\r\n</root>", "<root><xml test=\"true\" /></root>", false)]
    [InlineData("<root>\r\n    <xml\r\n        test=\"true\" />\r\n</root>", "<root><xml test=\"true\" /></root>", true)]
    [InlineData("<root>\r\n\t<xml />\r\n</root>", "<root><xml /></root>")]
    [InlineData("<root>\r\n\t<xml test=\"true\" />\r\n</root>", "<root><xml test=\"true\" /></root>", false)]
    [InlineData("<root>\r\n\t<xml\r\n\t\ttest=\"true\" />\r\n</root>", "<root><xml test=\"true\" /></root>", true)]
    public void FormatMinified(string input, string expectedResult, bool newLineOnAttributes = false)
    {
        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.Minified, newLineOnAttributes, new MockILogger());
        actual.Data.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("<?xml version=\"1.0\" ?><Document version=\"0.1\"><Element /></Document>", "<?xml version=\"1.0\" ?><Document version=\"0.1\"><Element /></Document>")]
    [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><Document version=\"0.1\"><Element /></Document>", "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document version=\"0.1\"><Element /></Document>")]
    [InlineData("<?xml version=\"1.0\" encoding=\"utf-16\"?><Document version=\"0.1\"><Element /></Document>", "<?xml version=\"1.0\" encoding=\"utf-16\"?><Document version=\"0.1\"><Element /></Document>")]
    [InlineData("<?xml version=\"1.0\" encoding=\"test\"?><Document version=\"0.1\"><Element /></Document>", "<?xml version=\"1.0\" encoding=\"test\"?><Document version=\"0.1\"><Element /></Document>")]
    [InlineData("<Document version=\"0.1\"><Element /></Document>", "<Document version=\"0.1\"><Element /></Document>")]
    public void CheckEncoding(string input, string expectedResult, bool newLineOnAttributes = false)
    {
        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.Minified, newLineOnAttributes, new MockILogger());
        actual.Data.Should().Be(expectedResult);
    }
    [Fact]
    public void FormatXmlWithUndeclaredNamespacePrefixes()
    {
        const string input = "<act:accountingItem><act:id>158743</act:id><act:source>test</act:source></act:accountingItem>";
        string expectedResult = ("<act:accountingItem>\r\n"
            + "  <act:id>158743</act:id>\r\n"
            + "  <act:source>test</act:source>\r\n"
            + "</act:accountingItem>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithUndeclaredPrefixesOnAttributesAndElements()
    {
        const string input = "<a:root b:attr=\"1\"><b:child /></a:root>";
        string expectedResult = ("<a:root b:attr=\"1\">\r\n"
            + "  <b:child />\r\n"
            + "</a:root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithUndeclaredPrefixAndNewLineOnAttributes()
    {
        const string input = "<act:root id=\"1\"><act:child /></act:root>";
        string expectedResult = ("<act:root\r\n"
            + "  id=\"1\">\r\n"
            + "  <act:child />\r\n"
            + "</act:root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, true, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void MinifiedXmlWithUndeclaredPrefix()
    {
        const string input = "<act:root>\r\n  <act:child />\r\n</act:root>";

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.Minified, false, new MockILogger());

        actual.Data.Should().Be("<act:root><act:child /></act:root>");
    }

    [Fact]
    public void FormatXmlWithDeclaredPrefixKeepsDeclaration()
    {
        const string input = "<act:root xmlns:act=\"http://example.com/act\"><act:child /></act:root>";
        string expectedResult = ("<act:root xmlns:act=\"http://example.com/act\">\r\n"
            + "  <act:child />\r\n"
            + "</act:root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithPrefixDeclaredOnNestedElement()
    {
        const string input = "<root><act:item xmlns:act=\"http://example.com/act\">1</act:item></root>";
        string expectedResult = ("<root>\r\n"
            + "  <act:item xmlns:act=\"http://example.com/act\">1</act:item>\r\n"
            + "</root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithXmlPrefixKeepsDeclaration()
    {
        const string input = "<root xml:lang=\"en\"><child /></root>";
        string expectedResult = ("<root xml:lang=\"en\">\r\n"
            + "  <child />\r\n"
            + "</root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithDeclarationAndUndeclaredPrefix()
    {
        const string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><act:root><act:child /></act:root>";
        string expectedResult = ("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<act:root>\r\n"
            + "  <act:child />\r\n"
            + "</act:root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatXmlWithCommentBeforeRootAndUndeclaredPrefix()
    {
        const string input = "<!-- note --><act:root><act:child /></act:root>";
        string expectedResult = ("<!-- note -->\r\n<act:root>\r\n"
            + "  <act:child />\r\n"
            + "</act:root>").Replace("\r\n", Environment.NewLine);

        ResultInfo<string> actual = XmlHelper.Format(input, Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be(expectedResult);
    }

    [Fact]
    public void FormatMalformedXmlWithUndeclaredPrefixReturnsError()
    {
        ResultInfo<string> actual = XmlHelper.Format("<act:root><act:child></act:root>", Indentation.TwoSpaces, false, new MockILogger());

        actual.Data.Should().Be("'act' is an undeclared prefix. Line 1, position 2.");
    }
}
