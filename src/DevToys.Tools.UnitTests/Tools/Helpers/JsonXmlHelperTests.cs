using System.Globalization;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using DevToys.Tools.Tools.Converters.JsonXml;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class JsonXmlHelperTests
{
    public JsonXmlHelperTests()
    {
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
    }

    [Fact]
    public void ConvertElementsAndChildrenFromXmlToJson()
    {
        string result = ConvertToSuccess(
            "<root><name>John</name><age>30</age></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"name\": \"John\",",
            "    \"age\": \"30\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ConvertAttributesAndTextFromXmlToJson()
    {
        string result = ConvertToSuccess(
            "<book id=\"1\" lang=\"en\">Hello</book>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"book\": {",
            "    \"@id\": \"1\",",
            "    \"@lang\": \"en\",",
            "    \"#text\": \"Hello\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ConvertAttributesWithChildrenFromXmlToJson()
    {
        string result = ConvertToSuccess(
            "<book id=\"1\"><title>Hello</title><author>World</author></book>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"book\": {",
            "    \"@id\": \"1\",",
            "    \"title\": \"Hello\",",
            "    \"author\": \"World\"",
            "  }",
            "}"));
    }

    [Fact]
    public void GroupRepeatedSiblingElementsIntoArray()
    {
        string result = ConvertToSuccess(
            "<root><item>1</item><item>2</item><item>3</item></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"item\": [",
            "      \"1\",",
            "      \"2\",",
            "      \"3\"",
            "    ]",
            "  }",
            "}"));
    }

    [Fact]
    public void GroupRepeatedSiblingObjectsIntoArrayKeepingFirstOccurrenceOrder()
    {
        string result = ConvertToSuccess(
            "<root><item id=\"1\">a</item><other>x</other><item id=\"2\">b</item></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"item\": [",
            "      {",
            "        \"@id\": \"1\",",
            "        \"#text\": \"a\"",
            "      },",
            "      {",
            "        \"@id\": \"2\",",
            "        \"#text\": \"b\"",
            "      }",
            "    ],",
            "    \"other\": \"x\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ConvertEmptyElementsFromXmlToJson()
    {
        string result = ConvertToSuccess(
            "<root><a/><b></b><c>   </c></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"\",",
            "    \"b\": \"\",",
            "    \"c\": \"\"",
            "  }",
            "}"));
    }

    [Fact]
    public void TrimTextContentFromXmlToJson()
    {
        string result = ConvertToSuccess(
            "<root>\n  <a>  hi  </a>\n  <b>\n    first\n    second\n  </b>\n</root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"hi\",",
            "    \"b\": \"first\\n    second\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ConvertRootTextOnlyElement()
    {
        string result = ConvertToSuccess("<root>Hello</root>", JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": \"Hello\"",
            "}"));
    }

    [Fact]
    public void KeepNamespacePrefixesAndDeclarations()
    {
        string result = ConvertToSuccess(
            "<ns:root xmlns:ns=\"urn:test\" ns:id=\"1\"><ns:child>value</ns:child></ns:root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"ns:root\": {",
            "    \"@xmlns:ns\": \"urn:test\",",
            "    \"@ns:id\": \"1\",",
            "    \"ns:child\": \"value\"",
            "  }",
            "}"));
    }

    [Fact]
    public void IgnoreCommentsProcessingInstructionsAndXmlDeclaration()
    {
        string result = ConvertToSuccess(
            "<?xml version=\"1.0\" encoding=\"utf-8\"?><!-- comment --><root><!-- inner --><a>1</a><?pi data?></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"1\"",
            "  }",
            "}"));
    }

    [Fact]
    public void ReadCDataAndEscapeJsonStrings()
    {
        string result = ConvertToSuccess(
            "<root><a><![CDATA[<raw> & \"text\"]]></a><b>He said \"hi\" &amp; left</b></root>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"root\": {",
            "    \"a\": \"<raw> & \\\"text\\\"\",",
            "    \"b\": \"He said \\\"hi\\\" & left\"",
            "  }",
            "}"));
    }

    [Fact]
    public void FlattenMixedContentIntoTextProperty()
    {
        string result = ConvertToSuccess(
            "<p>Hello <b>world</b>!</p>",
            JsonToXmlConversion.XmlToJson);

        result.Should().Be(Lines(
            "{",
            "  \"p\": {",
            "    \"#text\": \"Hello !\",",
            "    \"b\": \"world\"",
            "  }",
            "}"));
    }

    [Fact]
    public void UseRequestedIndentationForJson()
    {
        const string xml = "<root><a>1</a></root>";

        ConvertToSuccess(xml, JsonToXmlConversion.XmlToJson, Indentation.FourSpaces).Should().Be(Lines(
            "{",
            "    \"root\": {",
            "        \"a\": \"1\"",
            "    }",
            "}"));

        ConvertToSuccess(xml, JsonToXmlConversion.XmlToJson, Indentation.OneTab).Should().Be(Lines(
            "{",
            "\t\"root\": {",
            "\t\t\"a\": \"1\"",
            "\t}",
            "}"));

        ConvertToSuccess(xml, JsonToXmlConversion.XmlToJson, Indentation.Minified).Should().Be("{\"root\":{\"a\":\"1\"}}");
    }

    [Fact]
    public void ReportInvalidXml()
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            "<root><a></root>",
            JsonToXmlConversion.XmlToJson,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.InvalidXml);
        result.Should().BeEmpty();
        errorMessage.Should().StartWith("The input is not well-formed XML: ");
    }

    [Fact]
    public void ConvertJsonObjectToXml()
    {
        string result = ConvertToSuccess(
            "{\"root\":{\"name\":\"John\",\"age\":30,\"active\":true,\"score\":1.5,\"note\":null}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<root>",
            "  <name>John</name>",
            "  <age>30</age>",
            "  <active>true</active>",
            "  <score>1.5</score>",
            "  <note />",
            "</root>"));
    }

    [Fact]
    public void ConvertAttributesAndTextFromJsonToXml()
    {
        string result = ConvertToSuccess(
            "{\"a\":{\"@href\":\"https://example.com/?a=1&b=2\",\"#text\":\"click\"}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be("<a href=\"https://example.com/?a=1&amp;b=2\">click</a>");
    }

    [Fact]
    public void ConvertAttributeOnlyElementToSelfClosingElement()
    {
        string result = ConvertToSuccess(
            "{\"a\":{\"@id\":\"1\"}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be("<a id=\"1\" />");
    }

    [Fact]
    public void ConvertEmptyObjectToSelfClosingElement()
    {
        string result = ConvertToSuccess("{\"root\":{}}", JsonToXmlConversion.JsonToXml);

        result.Should().Be("<root />");
    }

    [Fact]
    public void ConvertArraysToRepeatedElements()
    {
        string result = ConvertToSuccess(
            "{\"root\":{\"item\":[1,2,{\"@id\":\"3\"}]}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<root>",
            "  <item>1</item>",
            "  <item>2</item>",
            "  <item id=\"3\" />",
            "</root>"));
    }

    [Fact]
    public void FlattenNestedArraysIntoRepeatedElements()
    {
        string result = ConvertToSuccess(
            "{\"root\":{\"item\":[[1,2],3]}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<root>",
            "  <item>1</item>",
            "  <item>2</item>",
            "  <item>3</item>",
            "</root>"));
    }

    [Fact]
    public void ConvertBooleanAndNullValuesToXml()
    {
        string result = ConvertToSuccess(
            "{\"root\":{\"a\":false,\"b\":true,\"c\":null}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<root>",
            "  <a>false</a>",
            "  <b>true</b>",
            "  <c />",
            "</root>"));
    }

    [Fact]
    public void EscapeMarkupCharactersInTextAndAttributes()
    {
        string result = ConvertToSuccess(
            "{\"root\":{\"@title\":\"a < b & \\\"c\\\"\",\"#text\":\"<tag> & \\\"quoted\\\"\"}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be("<root title=\"a &lt; b &amp; &quot;c&quot;\">&lt;tag&gt; &amp; \"quoted\"</root>");
    }

    [Fact]
    public void WriteMixedContentTextBeforeChildren()
    {
        string result = ConvertToSuccess(
            "{\"p\":{\"#text\":\"Hello\",\"b\":\"world\"}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<p>",
            "  Hello",
            "  <b>world</b>",
            "</p>"));
    }

    [Fact]
    public void UseRequestedIndentationForXml()
    {
        const string json = "{\"root\":{\"a\":{\"b\":\"c\"}}}";

        ConvertToSuccess(json, JsonToXmlConversion.JsonToXml, Indentation.TwoSpaces).Should().Be(Lines(
            "<root>",
            "  <a>",
            "    <b>c</b>",
            "  </a>",
            "</root>"));

        ConvertToSuccess(json, JsonToXmlConversion.JsonToXml, Indentation.FourSpaces).Should().Be(Lines(
            "<root>",
            "    <a>",
            "        <b>c</b>",
            "    </a>",
            "</root>"));

        ConvertToSuccess(json, JsonToXmlConversion.JsonToXml, Indentation.OneTab).Should().Be(Lines(
            "<root>",
            "\t<a>",
            "\t\t<b>c</b>",
            "\t</a>",
            "</root>"));

        ConvertToSuccess(json, JsonToXmlConversion.JsonToXml, Indentation.Minified).Should().Be("<root><a><b>c</b></a></root>");
    }

    [Fact]
    public void ConvertNamespaceDeclarationsFromJsonToXml()
    {
        string result = ConvertToSuccess(
            "{\"ns:root\":{\"@xmlns:ns\":\"urn:test\",\"@ns:id\":\"1\",\"ns:child\":\"value\"}}",
            JsonToXmlConversion.JsonToXml);

        result.Should().Be(Lines(
            "<ns:root xmlns:ns=\"urn:test\" ns:id=\"1\">",
            "  <ns:child>value</ns:child>",
            "</ns:root>"));
    }

    [Fact]
    public void RoundTripXmlThroughJsonAndBack()
    {
        const string xml = "<ns:book xmlns:ns=\"urn:test\" ns:id=\"1\" lang=\"en\">\n  <ns:title>Hello</ns:title>\n  <ns:author>World</ns:author>\n  <ns:tag>a</ns:tag>\n  <ns:tag>b</ns:tag>\n  <ns:note />\n</ns:book>";

        string json = ConvertToSuccess(xml, JsonToXmlConversion.XmlToJson);
        string backToXml = ConvertToSuccess(json, JsonToXmlConversion.JsonToXml);

        backToXml.Should().Be(xml);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\t ")]
    public void ReportEmptyInput(string input)
    {
        JsonXmlHelper.JsonXmlConversionError xmlToJsonError = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.XmlToJson,
            Indentation.TwoSpaces,
            out string xmlToJsonResult,
            out string xmlToJsonErrorMessage);

        xmlToJsonError.Should().Be(JsonXmlHelper.JsonXmlConversionError.Empty);
        xmlToJsonResult.Should().BeEmpty();
        xmlToJsonErrorMessage.Should().BeEmpty();

        JsonXmlHelper.JsonXmlConversionError jsonToXmlError = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string jsonToXmlResult,
            out string jsonToXmlErrorMessage);

        jsonToXmlError.Should().Be(JsonXmlHelper.JsonXmlConversionError.Empty);
        jsonToXmlResult.Should().BeEmpty();
        jsonToXmlErrorMessage.Should().BeEmpty();
    }

    [Theory]
    [InlineData("{\"root\":")]
    [InlineData("{\"root\":1} extra")]
    [InlineData("{\"root\":}")]
    public void ReportInvalidJson(string input)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.InvalidJson);
        result.Should().BeEmpty();
        errorMessage.Should().StartWith("The input is not valid JSON: ");
    }

    [Theory]
    [InlineData("[1,2]")]
    [InlineData("\"root\"")]
    [InlineData("42")]
    [InlineData("{}")]
    [InlineData("{\"a\":1,\"b\":2}")]
    [InlineData("{\"root\":[1,2]}")]
    [InlineData("{\"root\":[[1],[2]]}")]
    public void ReportInvalidJsonRoot(string input)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.InvalidJsonRoot);
        result.Should().BeEmpty();
        errorMessage.Should().Be(JsonXmlConverter.InvalidJsonRootMessage);
    }

    [Theory]
    [InlineData("{\"1root\":\"x\"}", "1root")]
    [InlineData("{\"root\":{\"xmlns\":\"x\"}}", "xmlns")]
    [InlineData("{\"root\":{\"xmlns:ns\":\"x\"}}", "xmlns:ns")]
    [InlineData("{\"root\":{\"a:b:c\":\"x\"}}", "a:b:c")]
    [InlineData("{\"root\":{\"a b\":\"x\"}}", "a b")]
    [InlineData("{\"root\":{\"@1bad\":\"x\"}}", "@1bad")]
    [InlineData("{\"root\":{\"@\":\"x\"}}", "@")]
    public void ReportInvalidXmlName(string input, string invalidProperty)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.InvalidName);
        result.Should().BeEmpty();
        errorMessage.Should().Be($"The property '{invalidProperty}' does not map to a valid XML name.");
    }

    [Theory]
    [InlineData("{\"root\":{\"@id\":{\"x\":1}}}", "@id")]
    [InlineData("{\"root\":{\"@id\":[1]}}", "@id")]
    [InlineData("{\"root\":{\"#text\":{\"a\":1}}}", "#text")]
    [InlineData("{\"root\":{\"@id\":{\"x\":1},\"child\":\"value\"}}", "@id")]
    public void ReportInvalidValueForAttributeOrText(string input, string invalidProperty)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.InvalidValue);
        result.Should().BeEmpty();
        errorMessage.Should().Be($"The property '{invalidProperty}' must be a string, number, boolean or null value.");
    }

    [Theory]
    [InlineData("{\"root\":{\"#comment\":\"x\"}}", "#comment")]
    [InlineData("{\"root\":{\"#value\":1,\"#text\":\"x\"}}", "#value")]
    public void ReportUnsupportedReservedProperty(string input, string unsupportedProperty)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(
            input,
            JsonToXmlConversion.JsonToXml,
            Indentation.TwoSpaces,
            out string result,
            out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.UnsupportedProperty);
        result.Should().BeEmpty();
        errorMessage.Should().Be(
            $"The property '{unsupportedProperty}' is not supported. Only '@attribute' and '#text' properties have a special meaning; any other property becomes a child element.");
    }

    [Fact]
    public void ConvertDocumentedExamples()
    {
        string json = ConvertToSuccess(
            "<book id=\"1\"><title>Hello</title><tag>a</tag><tag>b</tag></book>",
            JsonToXmlConversion.XmlToJson);

        json.Should().Be(Lines(
            "{",
            "  \"book\": {",
            "    \"@id\": \"1\",",
            "    \"title\": \"Hello\",",
            "    \"tag\": [",
            "      \"a\",",
            "      \"b\"",
            "    ]",
            "  }",
            "}"));

        string xml = ConvertToSuccess(
            "{\"book\":{\"@id\":\"1\",\"title\":\"Hello\",\"tag\":[\"a\",\"b\"],\"note\":null}}",
            JsonToXmlConversion.JsonToXml);

        xml.Should().Be(Lines(
            "<book id=\"1\">",
            "  <title>Hello</title>",
            "  <tag>a</tag>",
            "  <tag>b</tag>",
            "  <note />",
            "</book>"));
    }

    private static string ConvertToSuccess(string input, JsonToXmlConversion conversion, Indentation indentation = Indentation.TwoSpaces)
    {
        JsonXmlHelper.JsonXmlConversionError error = JsonXmlHelper.Convert(input, conversion, indentation, out string result, out string errorMessage);

        error.Should().Be(JsonXmlHelper.JsonXmlConversionError.None, errorMessage);
        errorMessage.Should().BeEmpty();
        return result;
    }

    private static string Lines(params string[] lines)
    {
        return string.Join(Environment.NewLine, lines);
    }
}