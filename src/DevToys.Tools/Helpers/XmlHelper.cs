using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using DevToys.Tools.Models;
using Microsoft.Extensions.Logging;

namespace DevToys.Tools.Helpers;

internal static class XmlHelper
{
    private const string InjectedNamespacePrefix = "urn:devtoys:undeclared-prefix:";

    /// <summary>
    /// Format a string to the specified Xml format.
    /// </summary>
    internal static ResultInfo<string> Format(string? input, Indentation indentationMode, bool newLineOnAttributes, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new(string.Empty, false);
        }

        try
        {
            string xmlToLoad = DeclareUndeclaredPrefixes(input!, out List<string> injectedPrefixes);

            var xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xmlToLoad);

            if (xmlDocument.FirstChild == null)
            {
                return new(string.Empty, false);
            }

            var xmlWriterSettings = new XmlWriterSettings()
            {
                Async = true,
                OmitXmlDeclaration = xmlDocument.FirstChild.NodeType != XmlNodeType.XmlDeclaration,
                NewLineOnAttributes = newLineOnAttributes,
            };

            switch (indentationMode)
            {
                case Indentation.TwoSpaces:
                    xmlWriterSettings.Indent = true;
                    xmlWriterSettings.IndentChars = "  ";
                    break;
                case Indentation.FourSpaces:
                    xmlWriterSettings.Indent = true;
                    xmlWriterSettings.IndentChars = "    ";
                    break;
                case Indentation.OneTab:
                    xmlWriterSettings.Indent = true;
                    xmlWriterSettings.IndentChars = "\t";
                    break;
                case Indentation.Minified:
                    xmlWriterSettings.Indent = false;
                    break;
                default:
                    throw new NotSupportedException();
            }

            var stringBuilder = new StringBuilder();
            using (var xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
            {
                xmlDocument.Save(xmlWriter);
            }

            if (xmlDocument.FirstChild.NodeType == XmlNodeType.XmlDeclaration)
            {
                Match match = Regex.Match(xmlDocument.FirstChild.InnerText, @"(?<=encoding\s*=\s*"")[^""]*", RegexOptions.None);
                if (match.Success)
                {
                    stringBuilder = stringBuilder.Replace("utf-16", match.Value);
                }
                else
                {
                    stringBuilder = stringBuilder.Replace("encoding=\"utf-16\"", "");
                }
            }

            string result = stringBuilder.ToString();
            if (injectedPrefixes.Count > 0)
            {
                result = RemoveInjectedPrefixDeclarations(result, injectedPrefixes);
            }

            return new(result);
        }
        catch (XmlException ex)
        {
            return new(ex.Message, false);
        }
        catch (Exception ex) // some other exception
        {
            logger.LogError(ex, "Xml formatter. Indentation: {indentationMode}", indentationMode);
            return new(ex.Message, false);
        }
    }

    /// <summary>
    /// Adds a placeholder namespace declaration to the root element for every prefix that is used in an element
    /// or attribute name of the document without a matching xmlns declaration. <see cref="XmlDocument"/> rejects
    /// such documents, although they are well-formed and can be formatted.
    /// </summary>
    private static string DeclareUndeclaredPrefixes(string input, out List<string> injectedPrefixes)
    {
        injectedPrefixes = new List<string>();

        var declaredPrefixes = new HashSet<string>(StringComparer.Ordinal) { "xml", "xmlns" };
        var usedPrefixes = new HashSet<string>(StringComparer.Ordinal);
        string? rootName;

        try
        {
            using var reader = new XmlTextReader(new StringReader(input))
            {
                Namespaces = false,
                DtdProcessing = DtdProcessing.Parse,
                XmlResolver = null,
            };

            rootName = null;
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                rootName ??= reader.Name;
                CollectPrefix(reader.Name, usedPrefixes);

                if (!reader.MoveToFirstAttribute())
                {
                    continue;
                }

                do
                {
                    if (reader.Name.StartsWith("xmlns:", StringComparison.Ordinal))
                    {
                        declaredPrefixes.Add(reader.Name.Substring("xmlns:".Length));
                    }
                    else
                    {
                        CollectPrefix(reader.Name, usedPrefixes);
                    }
                }
                while (reader.MoveToNextAttribute());

                reader.MoveToElement();
            }
        }
        catch (XmlException)
        {
            // Let XmlDocument.LoadXml report the error, as it did before.
            return input;
        }

        if (rootName is null)
        {
            return input;
        }

        var undeclaredPrefixes = usedPrefixes
            .Where(prefix => !declaredPrefixes.Contains(prefix))
            .OrderBy(prefix => prefix, StringComparer.Ordinal)
            .ToList();
        if (undeclaredPrefixes.Count == 0)
        {
            return input;
        }

        int tagStart = FindRootStartTag(input);
        if (tagStart < 0
            || tagStart + 1 + rootName.Length > input.Length
            || string.CompareOrdinal(input, tagStart + 1, rootName, 0, rootName.Length) != 0)
        {
            return input;
        }

        var declarations = new StringBuilder();
        foreach (string prefix in undeclaredPrefixes)
        {
            declarations
                .Append(" xmlns:")
                .Append(prefix)
                .Append("=\"")
                .Append(InjectedNamespacePrefix)
                .Append(prefix)
                .Append('"');
            injectedPrefixes.Add(prefix);
        }

        return input.Insert(tagStart + 1 + rootName.Length, declarations.ToString());
    }

    private static void CollectPrefix(string qualifiedName, HashSet<string> prefixes)
    {
        int colon = qualifiedName.IndexOf(':');
        if (colon > 0 && colon < qualifiedName.Length - 1)
        {
            prefixes.Add(qualifiedName.Substring(0, colon));
        }
    }

    private static int FindRootStartTag(string input)
    {
        int index = 0;
        while (index < input.Length)
        {
            if (char.IsWhiteSpace(input[index]))
            {
                index++;
                continue;
            }

            if (input[index] != '<' || index + 1 >= input.Length)
            {
                return -1;
            }

            if (input[index + 1] == '?')
            {
                index = input.IndexOf("?>", index + 2, StringComparison.Ordinal);
                if (index < 0)
                {
                    return -1;
                }

                index += 2;
                continue;
            }

            if (input[index + 1] == '!')
            {
                index = SkipMarkupDeclaration(input, index);
                if (index < 0)
                {
                    return -1;
                }

                continue;
            }

            return index;
        }

        return -1;
    }

    private static int SkipMarkupDeclaration(string input, int start)
    {
        if (string.CompareOrdinal(input, start, "<!--", 0, 4) == 0)
        {
            int commentEnd = input.IndexOf("-->", start + 4, StringComparison.Ordinal);
            return commentEnd < 0 ? -1 : commentEnd + 3;
        }

        if (string.CompareOrdinal(input, start, "<![CDATA[", 0, 9) == 0)
        {
            int cdataEnd = input.IndexOf("]]>", start + 9, StringComparison.Ordinal);
            return cdataEnd < 0 ? -1 : cdataEnd + 3;
        }

        int index = start + 2;
        int bracketDepth = 0;
        char quote = '\0';
        while (index < input.Length)
        {
            char c = input[index];
            if (quote != '\0')
            {
                if (c == quote)
                {
                    quote = '\0';
                }
            }
            else if (c == '"' || c == '\'')
            {
                quote = c;
            }
            else if (c == '[')
            {
                bracketDepth++;
            }
            else if (c == ']')
            {
                bracketDepth--;
            }
            else if (c == '>' && bracketDepth <= 0)
            {
                return index + 1;
            }

            index++;
        }

        return -1;
    }

    private static string RemoveInjectedPrefixDeclarations(string xml, List<string> prefixes)
    {
        foreach (string prefix in prefixes)
        {
            string pattern = @"\s*xmlns:" + Regex.Escape(prefix) + @"=""" + Regex.Escape(InjectedNamespacePrefix + prefix) + @"""";
            xml = Regex.Replace(xml, pattern, string.Empty);
        }

        return xml;
    }
}
