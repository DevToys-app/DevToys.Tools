using System.Globalization;
using System.Text;
using System.Xml;
using DevToys.Tools.Models;
using DevToys.Tools.Tools.Converters.JsonXml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DevToys.Tools.Helpers;

internal static class JsonXmlHelper
{
    internal const string AttributePrefix = "@";
    internal const string TextPropertyName = "#text";

    internal enum JsonXmlConversionError
    {
        None,
        Empty,
        InvalidXml,
        InvalidJson,
        InvalidJsonRoot,
        InvalidName,
        InvalidValue,
        UnsupportedProperty
    }

    /// <summary>
    /// Converts XML to JSON or JSON to XML.
    /// </summary>
    /// <remarks>
    /// XML to JSON mapping: the root element becomes the single property of the JSON object. An element without
    /// attributes or child elements becomes a string containing its trimmed text. Otherwise it becomes an object
    /// where attributes are prefixed with '@', the trimmed text content (if any) is stored under "#text" and child
    /// elements become properties. Repeated sibling elements with the same name are grouped into an array, in
    /// document order. Comments and processing instructions are ignored.
    /// JSON to XML mapping: the root must be an object with a single property. Properties prefixed with '@' become
    /// attributes, "#text" becomes the element text content, arrays become repeated sibling elements and any other
    /// property becomes a child element.
    /// </remarks>
    internal static JsonXmlConversionError Convert(
        string? input,
        JsonToXmlConversion conversion,
        Indentation indentation,
        out string result,
        out string errorMessage)
    {
        result = string.Empty;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            return JsonXmlConversionError.Empty;
        }

        return conversion switch
        {
            JsonToXmlConversion.XmlToJson => ConvertXmlToJson(input!, indentation, out result, out errorMessage),
            JsonToXmlConversion.JsonToXml => ConvertJsonToXml(input!, indentation, out result, out errorMessage),
            _ => throw new NotSupportedException()
        };
    }

    private static JsonXmlConversionError ConvertXmlToJson(
        string input,
        Indentation indentation,
        out string result,
        out string errorMessage)
    {
        result = string.Empty;
        errorMessage = string.Empty;

        XmlDocument document;
        try
        {
            document = new XmlDocument
            {
                XmlResolver = null
            };
            document.LoadXml(input);
        }
        catch (XmlException ex)
        {
            errorMessage = string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidXmlMessage, ex.Message);
            return JsonXmlConversionError.InvalidXml;
        }

        XmlElement? root = document.DocumentElement;
        if (root is null)
        {
            errorMessage = string.Format(
                CultureInfo.InvariantCulture,
                JsonXmlConverter.InvalidXmlMessage,
                "The document does not contain a root element.");
            return JsonXmlConversionError.InvalidXml;
        }

        var jsonRoot = new JObject(new JProperty(root.Name, ConvertXmlElement(root)));
        result = WriteJson(jsonRoot, indentation);
        return JsonXmlConversionError.None;
    }

    private static JToken ConvertXmlElement(XmlElement element)
    {
        var attributes = new List<JProperty>();
        foreach (XmlAttribute attribute in element.Attributes)
        {
            attributes.Add(new JProperty(AttributePrefix + attribute.Name, attribute.Value));
        }

        var childElements = new List<XmlElement>();
        var text = new StringBuilder();
        foreach (XmlNode node in element.ChildNodes)
        {
            switch (node.NodeType)
            {
                case XmlNodeType.Element:
                    childElements.Add((XmlElement)node);
                    break;
                case XmlNodeType.Text:
                case XmlNodeType.CDATA:
                case XmlNodeType.SignificantWhitespace:
                case XmlNodeType.Whitespace:
                    text.Append(node.Value);
                    break;
            }
        }

        string trimmedText = text.ToString().Trim();

        if (attributes.Count == 0 && childElements.Count == 0)
        {
            return new JValue(trimmedText);
        }

        var jsonObject = new JObject();
        foreach (JProperty attribute in attributes)
        {
            jsonObject.Add(attribute);
        }

        if (trimmedText.Length > 0)
        {
            jsonObject.Add(new JProperty(TextPropertyName, trimmedText));
        }

        AppendChildElements(jsonObject, childElements);
        return jsonObject;
    }

    private static void AppendChildElements(JObject jsonObject, List<XmlElement> childElements)
    {
        var order = new List<string>();
        var groupedChildren = new Dictionary<string, List<JToken>>(StringComparer.Ordinal);
        foreach (XmlElement child in childElements)
        {
            if (!groupedChildren.TryGetValue(child.Name, out List<JToken>? values))
            {
                values = new List<JToken>();
                groupedChildren.Add(child.Name, values);
                order.Add(child.Name);
            }

            values.Add(ConvertXmlElement(child));
        }

        foreach (string name in order)
        {
            List<JToken> values = groupedChildren[name];
            jsonObject.Add(new JProperty(name, values.Count == 1 ? values[0] : new JArray(values)));
        }
    }

    private static string WriteJson(JToken token, Indentation indentation)
    {
        var stringBuilder = new StringBuilder();
        using var stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
        using var jsonWriter = new JsonTextWriter(stringWriter);
        switch (indentation)
        {
            case Indentation.TwoSpaces:
                jsonWriter.Formatting = Newtonsoft.Json.Formatting.Indented;
                jsonWriter.IndentChar = ' ';
                jsonWriter.Indentation = 2;
                break;
            case Indentation.FourSpaces:
                jsonWriter.Formatting = Newtonsoft.Json.Formatting.Indented;
                jsonWriter.IndentChar = ' ';
                jsonWriter.Indentation = 4;
                break;
            case Indentation.OneTab:
                jsonWriter.Formatting = Newtonsoft.Json.Formatting.Indented;
                jsonWriter.IndentChar = '\t';
                jsonWriter.Indentation = 1;
                break;
            case Indentation.Minified:
                jsonWriter.Formatting = Newtonsoft.Json.Formatting.None;
                break;
            default:
                throw new NotSupportedException();
        }

        token.WriteTo(jsonWriter);
        return stringBuilder.ToString();
    }

    private static JsonXmlConversionError ConvertJsonToXml(
        string input,
        Indentation indentation,
        out string result,
        out string errorMessage)
    {
        result = string.Empty;
        errorMessage = string.Empty;

        JToken rootToken;
        try
        {
            using var stringReader = new StringReader(input);
            using var jsonReader = new JsonTextReader(stringReader)
            {
                DateParseHandling = DateParseHandling.None
            };
            rootToken = JToken.Load(
                jsonReader,
                new JsonLoadSettings
                {
                    CommentHandling = CommentHandling.Ignore,
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Replace,
                    LineInfoHandling = LineInfoHandling.Ignore
                });

            while (jsonReader.Read())
            {
                if (jsonReader.TokenType != JsonToken.Comment)
                {
                    errorMessage = string.Format(
                        CultureInfo.InvariantCulture,
                        JsonXmlConverter.InvalidJsonMessage,
                        "Additional text encountered after finished reading JSON content.");
                    return JsonXmlConversionError.InvalidJson;
                }
            }
        }
        catch (JsonException ex)
        {
            errorMessage = string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidJsonMessage, ex.Message);
            return JsonXmlConversionError.InvalidJson;
        }

        if (rootToken is not JObject rootObject
            || rootObject.Count != 1
            || rootObject.Properties().First().Value is JArray)
        {
            errorMessage = JsonXmlConverter.InvalidJsonRootMessage;
            return JsonXmlConversionError.InvalidJsonRoot;
        }

        JProperty rootProperty = rootObject.Properties().First();
        var state = new XmlBuildState();
        var stringBuilder = new StringBuilder();
        if (!TryWriteElement(stringBuilder, rootProperty.Name, rootProperty.Value, indentation, depth: 0, state))
        {
            errorMessage = state.ErrorMessage;
            return state.Error;
        }

        result = stringBuilder.ToString();
        return JsonXmlConversionError.None;
    }

    private static bool TryWriteElement(
        StringBuilder builder,
        string name,
        JToken? value,
        Indentation indentation,
        int depth,
        XmlBuildState state)
    {
        if (!IsValidElementName(name))
        {
            return state.Fail(
                JsonXmlConversionError.InvalidName,
                string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidNameMessage, name));
        }

        var attributes = new List<KeyValuePair<string, string>>();
        var children = new List<KeyValuePair<string, JToken>>();
        string? text = null;

        if (value is JObject jsonObject)
        {
            if (!TryReadObject(jsonObject, attributes, children, ref text, state))
            {
                return false;
            }
        }
        else if (value is JValue jsonValue)
        {
            text = FormatPrimitiveValue(jsonValue);
        }
        else
        {
            return state.Fail(
                JsonXmlConversionError.InvalidValue,
                string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidValueMessage, name));
        }

        bool isMinified = indentation == Indentation.Minified;
        string newLine = isMinified ? string.Empty : Environment.NewLine;
        bool hasText = !string.IsNullOrEmpty(text);

        builder.Append('<').Append(name);
        foreach (KeyValuePair<string, string> attribute in attributes)
        {
            builder
                .Append(' ')
                .Append(attribute.Key)
                .Append("=\"")
                .Append(EscapeAttributeValue(attribute.Value))
                .Append('"');
        }

        if (children.Count == 0 && !hasText)
        {
            builder.Append(" />");
            return true;
        }

        builder.Append('>');

        if (children.Count == 0)
        {
            builder.Append(EscapeText(text!));
            builder.Append("</").Append(name).Append('>');
            return true;
        }

        if (hasText)
        {
            if (isMinified)
            {
                builder.Append(EscapeText(text!));
            }
            else
            {
                builder
                    .Append(newLine)
                    .Append(GetIndentation(indentation, depth + 1))
                    .Append(EscapeText(text!));
            }
        }

        foreach (KeyValuePair<string, JToken> child in children)
        {
            if (!isMinified)
            {
                builder.Append(newLine).Append(GetIndentation(indentation, depth + 1));
            }

            if (!TryWriteElement(builder, child.Key, child.Value, indentation, depth + 1, state))
            {
                return false;
            }
        }

        if (!isMinified)
        {
            builder.Append(newLine).Append(GetIndentation(indentation, depth));
        }

        builder.Append("</").Append(name).Append('>');
        return true;
    }

    private static bool TryReadObject(
        JObject jsonObject,
        List<KeyValuePair<string, string>> attributes,
        List<KeyValuePair<string, JToken>> children,
        ref string? text,
        XmlBuildState state)
    {
        foreach (JProperty property in jsonObject.Properties())
        {
            string propertyName = property.Name;

            if (propertyName.StartsWith(AttributePrefix, StringComparison.Ordinal))
            {
                string attributeName = propertyName.Substring(AttributePrefix.Length);
                if (!IsValidAttributeName(attributeName))
                {
                    return state.Fail(
                        JsonXmlConversionError.InvalidName,
                        string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidNameMessage, propertyName));
                }

                if (property.Value is not JValue attributeValue)
                {
                    return state.Fail(
                        JsonXmlConversionError.InvalidValue,
                        string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidValueMessage, propertyName));
                }

                attributes.Add(new KeyValuePair<string, string>(attributeName, FormatPrimitiveValue(attributeValue)));
            }
            else if (string.Equals(propertyName, TextPropertyName, StringComparison.Ordinal))
            {
                if (property.Value is not JValue textValue)
                {
                    return state.Fail(
                        JsonXmlConversionError.InvalidValue,
                        string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.InvalidValueMessage, propertyName));
                }

                text = FormatPrimitiveValue(textValue);
            }
            else if (propertyName.StartsWith("#", StringComparison.Ordinal))
            {
                return state.Fail(
                    JsonXmlConversionError.UnsupportedProperty,
                    string.Format(CultureInfo.InvariantCulture, JsonXmlConverter.UnsupportedPropertyMessage, propertyName));
            }
            else
            {
                CollectChildren(propertyName, property.Value, children);
            }
        }

        return true;
    }

    private static void CollectChildren(string name, JToken? value, List<KeyValuePair<string, JToken>> children)
    {
        if (value is JArray array)
        {
            foreach (JToken item in array)
            {
                CollectChildren(name, item, children);
            }
        }
        else if (value is not null)
        {
            children.Add(new KeyValuePair<string, JToken>(name, value));
        }
    }

    private static string FormatPrimitiveValue(JValue value)
    {
        object? rawValue = value.Value;
        return rawValue switch
        {
            null => string.Empty,
            string stringValue => stringValue,
            bool boolValue => boolValue ? "true" : "false",
            IFormattable formattableValue => formattableValue.ToString(format: null, CultureInfo.InvariantCulture),
            _ => rawValue.ToString() ?? string.Empty
        };
    }

    private static string GetIndentation(Indentation indentation, int depth)
    {
        return indentation switch
        {
            Indentation.TwoSpaces => new string(' ', depth * 2),
            Indentation.FourSpaces => new string(' ', depth * 4),
            Indentation.OneTab => new string('\t', depth),
            _ => string.Empty
        };
    }

    private static bool IsValidElementName(string name)
    {
        return IsValidQualifiedName(name)
            && !string.Equals(name, "xmlns", StringComparison.Ordinal)
            && !name.StartsWith("xmlns:", StringComparison.Ordinal);
    }

    private static bool IsValidAttributeName(string name)
    {
        return IsValidQualifiedName(name);
    }

    private static bool IsValidQualifiedName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }

        int colonIndex = name.IndexOf(':');
        if (colonIndex < 0)
        {
            return IsValidNCName(name);
        }

        if (colonIndex != name.LastIndexOf(':') || colonIndex == 0 || colonIndex == name.Length - 1)
        {
            return false;
        }

        return IsValidNCName(name.Substring(0, colonIndex)) && IsValidNCName(name.Substring(colonIndex + 1));
    }

    private static bool IsValidNCName(string name)
    {
        try
        {
            XmlConvert.VerifyNCName(name);
            return true;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    private static string EscapeText(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }

    private static string EscapeAttributeValue(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("\r", "&#xD;")
            .Replace("\n", "&#xA;")
            .Replace("\t", "&#x9;");
    }

    private sealed class XmlBuildState
    {
        internal JsonXmlConversionError Error { get; private set; }

        internal string ErrorMessage { get; private set; } = string.Empty;

        internal bool Fail(JsonXmlConversionError error, string message)
        {
            Error = error;
            ErrorMessage = message;
            return false;
        }
    }
}