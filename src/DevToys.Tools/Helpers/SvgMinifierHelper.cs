using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace DevToys.Tools.Helpers;

/// <summary>
/// Reduces the size of SVG documents by removing comments, editor specific data and insignificant whitespace.
/// </summary>
internal static class SvgMinifierHelper
{
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    internal const string NotSvgErrorMessage = "The input is not an SVG document: the root element must be <svg>.";

    /// <summary>
    /// Namespaces that are only used by SVG editors (Inkscape, Sodipodi, Adobe Illustrator, Sketch) or by the
    /// RDF metadata block inside &lt;metadata&gt;. Elements, attributes and namespace declarations in these
    /// namespaces do not affect rendering and are removed.
    /// </summary>
    private static readonly HashSet<string> EditorNamespaces = new(StringComparer.Ordinal)
    {
        "http://www.inkscape.org/namespaces/inkscape",
        "http://sodipodi.sourceforge.net/DTD/sodipodi-0.dtd",
        "http://ns.adobe.com/AdobeIllustrator/10.0/",
        "http://www.bohemiancoding.com/sketch/ns",
        "http://www.w3.org/1999/02/22-rdf-syntax-ns#",
        "http://creativecommons.org/ns#",
        "http://purl.org/dc/elements/1.1/",
        "http://www.openswatchbook.org/uri/2009/osb"
    };

    /// <summary>
    /// Elements whose text content is rendered or executed, so whitespace inside them must be preserved.
    /// </summary>
    private static readonly HashSet<string> WhitespaceSensitiveElements = new(StringComparer.Ordinal)
    {
        "text",
        "tspan",
        "tref",
        "textPath",
        "altGlyph",
        "title",
        "desc",
        "style",
        "script"
    };

    /// <summary>
    /// Minifies an SVG document.
    /// </summary>
    /// <param name="input">The SVG document text.</param>
    /// <returns>
    /// On success, the minified SVG document. On failure, the error message to display.
    /// </returns>
    internal static ResultInfo<string> Minify(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new(string.Empty, false);
        }

        XDocument document;
        try
        {
            var readerSettings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,
                XmlResolver = null,
                IgnoreComments = false,
                IgnoreWhitespace = false,
                IgnoreProcessingInstructions = false,
                MaxCharactersInDocument = 50L * 1024 * 1024,
                MaxCharactersFromEntities = 1024 * 1024
            };

            using var stringReader = new StringReader(input);
            using var xmlReader = XmlReader.Create(stringReader, readerSettings);
            document = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace);
        }
        catch (XmlException ex)
        {
            return new(ex.Message, false);
        }
        catch (InvalidOperationException ex)
        {
            return new(ex.Message, false);
        }

        XElement? root = document.Root;
        if (root is null || !string.Equals(root.Name.LocalName, "svg", StringComparison.OrdinalIgnoreCase))
        {
            return new(NotSvgErrorMessage, false);
        }

        RemoveDocumentLevelNodes(document);
        RemoveComments(root);
        RemoveEditorData(root);
        RemoveInsignificantWhitespace(root);
        RemoveUnusedEditorNamespaceDeclarations(root);

        var writerSettings = new XmlWriterSettings
        {
            OmitXmlDeclaration = true,
            Indent = false,
            NewLineHandling = NewLineHandling.None,
            ConformanceLevel = ConformanceLevel.Document
        };

        var builder = new StringBuilder();
        using (var writer = XmlWriter.Create(builder, writerSettings))
        {
            document.Save(writer);
        }

        return new(builder.ToString());
    }

    private static void RemoveDocumentLevelNodes(XDocument document)
    {
        foreach (XNode node in document.Nodes().ToList())
        {
            if (node is XComment or XDocumentType)
            {
                node.Remove();
            }
            else if (node is XText text && string.IsNullOrWhiteSpace(text.Value))
            {
                text.Remove();
            }
        }
    }

    private static void RemoveComments(XElement root)
    {
        foreach (XComment comment in root.DescendantNodes().OfType<XComment>().ToList())
        {
            comment.Remove();
        }
    }

    private static void RemoveEditorData(XElement root)
    {
        foreach (XElement element in root.DescendantsAndSelf().ToList())
        {
            bool isMetadata = element.Name.LocalName == "metadata"
                && (element.Name.NamespaceName.Length == 0 || element.Name.NamespaceName == SvgNamespace);

            if (isMetadata || EditorNamespaces.Contains(element.Name.NamespaceName))
            {
                if (!ReferenceEquals(element, root))
                {
                    element.Remove();
                }
            }
        }

        foreach (XElement element in root.DescendantsAndSelf())
        {
            foreach (XAttribute attribute in element.Attributes().ToList())
            {
                if (!attribute.IsNamespaceDeclaration && EditorNamespaces.Contains(attribute.Name.NamespaceName))
                {
                    attribute.Remove();
                }
            }
        }
    }

    private static void RemoveInsignificantWhitespace(XElement root)
    {
        foreach (XElement element in root.DescendantsAndSelf())
        {
            if (IsWhitespaceSensitive(element))
            {
                continue;
            }

            foreach (XNode node in element.Nodes().ToList())
            {
                if (node is XText text && node is not XCData && string.IsNullOrWhiteSpace(text.Value))
                {
                    text.Remove();
                }
            }
        }
    }

    private static bool IsWhitespaceSensitive(XElement element)
    {
        for (XElement? current = element; current is not null; current = current.Parent)
        {
            if (WhitespaceSensitiveElements.Contains(current.Name.LocalName))
            {
                return true;
            }
        }

        return false;
    }

    private static void RemoveUnusedEditorNamespaceDeclarations(XElement root)
    {
        var usedNamespaces = new HashSet<string>(StringComparer.Ordinal);
        foreach (XElement element in root.DescendantsAndSelf())
        {
            if (element.Name.NamespaceName.Length > 0)
            {
                usedNamespaces.Add(element.Name.NamespaceName);
            }

            foreach (XAttribute attribute in element.Attributes())
            {
                if (!attribute.IsNamespaceDeclaration && attribute.Name.NamespaceName.Length > 0)
                {
                    usedNamespaces.Add(attribute.Name.NamespaceName);
                }
            }
        }

        foreach (XElement element in root.DescendantsAndSelf())
        {
            foreach (XAttribute attribute in element.Attributes().ToList())
            {
                if (attribute.IsNamespaceDeclaration
                    && EditorNamespaces.Contains(attribute.Value)
                    && !usedNamespaces.Contains(attribute.Value))
                {
                    attribute.Remove();
                }
            }
        }
    }
}
