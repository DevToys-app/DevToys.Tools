using System.Text;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class HtmlMinifierBeautifierHelper
{
    private static readonly HashSet<string> VoidElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr"
    };

    private static readonly HashSet<string> InlineElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "abbr", "acronym", "audio", "b", "bdi", "bdo", "big", "br", "button", "canvas", "cite", "code",
        "data", "del", "dfn", "em", "embed", "font", "i", "img", "input", "ins", "kbd", "label", "map", "mark",
        "math", "meter", "nobr", "object", "output", "picture", "progress", "q", "rp", "rt", "ruby", "s", "samp",
        "select", "small", "source", "span", "strike", "strong", "sub", "sup", "svg", "textarea", "time", "title",
        "tt", "u", "var", "video", "wbr"
    };

    private static readonly HashSet<string> RawTextElements = new(StringComparer.OrdinalIgnoreCase)
    {
        "math", "pre", "script", "style", "svg", "textarea", "title"
    };

    private enum HtmlTokenKind
    {
        Text,
        Comment,
        Doctype,
        StartTag,
        EndTag,
        RawText
    }

    public static string Format(string input, HtmlFormattingMode mode, Indentation indentation)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        List<HtmlToken> tokens = Tokenize(input);

        return mode == HtmlFormattingMode.Minify
            ? Minify(tokens)
            : Beautify(tokens, indentation);
    }

    private static List<HtmlToken> Tokenize(string input)
    {
        var tokens = new List<HtmlToken>();
        int length = input.Length;
        int index = 0;

        while (index < length)
        {
            if (input[index] != '<')
            {
                int nextTag = input.IndexOf('<', index);
                int textEnd = nextTag < 0 ? length : nextTag;
                tokens.Add(new HtmlToken(HtmlTokenKind.Text, string.Empty, input.Substring(index, textEnd - index)));
                index = textEnd;
                continue;
            }

            if (StartsWith(input, index, "<!--"))
            {
                int end = input.IndexOf("-->", index + 4, StringComparison.Ordinal);
                if (end >= 0)
                {
                    int commentEnd = end + 3;
                    tokens.Add(new HtmlToken(HtmlTokenKind.Comment, string.Empty, input.Substring(index, commentEnd - index)));
                    index = commentEnd;
                    continue;
                }
            }
            else if (StartsWith(input, index, "<![CDATA["))
            {
                int end = input.IndexOf("]]>", index + 9, StringComparison.Ordinal);
                int cdataEnd = end < 0 ? length : end + 3;
                tokens.Add(new HtmlToken(HtmlTokenKind.RawText, string.Empty, input.Substring(index, cdataEnd - index)));
                index = cdataEnd;
                continue;
            }
            else if (StartsWith(input, index, "<!") || StartsWith(input, index, "<?"))
            {
                int end = input.IndexOf('>', index + 2);
                if (end >= 0)
                {
                    tokens.Add(new HtmlToken(HtmlTokenKind.Doctype, string.Empty, input.Substring(index, end + 1 - index)));
                    index = end + 1;
                    continue;
                }
            }
            else if (StartsWith(input, index, "</"))
            {
                int nameStart = index + 2;
                int nameEnd = nameStart;
                while (nameEnd < length && IsTagNameChar(input[nameEnd]))
                {
                    nameEnd++;
                }

                int afterName = nameEnd;
                while (afterName < length && IsHtmlWhitespace(input[afterName]))
                {
                    afterName++;
                }

                if (nameEnd > nameStart && afterName < length && input[afterName] == '>')
                {
                    string name = input.Substring(nameStart, nameEnd - nameStart);
                    tokens.Add(new HtmlToken(HtmlTokenKind.EndTag, name, input.Substring(index, afterName + 1 - index)));
                    index = afterName + 1;
                    continue;
                }
            }
            else if (index + 1 < length && char.IsLetter(input[index + 1]))
            {
                if (TryParseStartTag(input, index, out string name, out string normalizedTag, out bool isSelfClosing, out int endIndex))
                {
                    tokens.Add(new HtmlToken(HtmlTokenKind.StartTag, name, normalizedTag, isSelfClosing));
                    index = endIndex + 1;

                    if (!isSelfClosing && RawTextElements.Contains(name))
                    {
                        int contentStart = index;
                        int closingIndex = FindClosingTag(input, contentStart, name);

                        if (closingIndex < 0)
                        {
                            if (contentStart < length)
                            {
                                tokens.Add(new HtmlToken(HtmlTokenKind.RawText, name, input.Substring(contentStart)));
                            }

                            index = length;
                        }
                        else
                        {
                            if (closingIndex > contentStart)
                            {
                                tokens.Add(new HtmlToken(HtmlTokenKind.RawText, name, input.Substring(contentStart, closingIndex - contentStart)));
                            }

                            int closeTagEnd = input.IndexOf('>', closingIndex + 2 + name.Length);
                            if (closeTagEnd < 0)
                            {
                                closeTagEnd = length - 1;
                            }

                            string closingName = input.Substring(closingIndex + 2, name.Length);
                            tokens.Add(new HtmlToken(HtmlTokenKind.EndTag, closingName, "</" + closingName + ">"));
                            index = closeTagEnd + 1;
                        }
                    }

                    continue;
                }
            }

            // The '<' does not start a recognizable tag, comment or declaration: keep it as plain text.
            int nextBreak = input.IndexOf('<', index + 1);
            int fallbackEnd = nextBreak < 0 ? length : nextBreak;
            tokens.Add(new HtmlToken(HtmlTokenKind.Text, string.Empty, input.Substring(index, fallbackEnd - index)));
            index = fallbackEnd;
        }

        return tokens;
    }

    private static bool TryParseStartTag(
        string input,
        int startIndex,
        out string name,
        out string normalizedTag,
        out bool isSelfClosing,
        out int endIndex)
    {
        name = string.Empty;
        normalizedTag = string.Empty;
        isSelfClosing = false;
        endIndex = -1;

        int length = input.Length;
        int i = startIndex + 1; // skip '<'
        int nameStart = i;
        while (i < length && IsTagNameChar(input[i]))
        {
            i++;
        }

        if (i == nameStart)
        {
            return false;
        }

        string rawName = input.Substring(nameStart, i - nameStart);
        name = rawName.ToLowerInvariant();

        var builder = new StringBuilder();
        builder.Append('<').Append(rawName);

        while (true)
        {
            while (i < length && IsHtmlWhitespace(input[i]))
            {
                i++;
            }

            if (i >= length)
            {
                return false;
            }

            char c = input[i];

            if (c == '>')
            {
                endIndex = i;
                break;
            }

            if (c == '/')
            {
                if (i + 1 < length && input[i + 1] == '>')
                {
                    isSelfClosing = true;
                    endIndex = i + 1;
                    break;
                }

                // A stray slash outside of a value only separates attributes.
                i++;
                continue;
            }

            int attributeStart = i;
            while (i < length && !IsHtmlWhitespace(input[i]) && input[i] != '=' && input[i] != '>' && input[i] != '/')
            {
                i++;
            }

            if (i == attributeStart)
            {
                // Unexpected character (for example a leading '='): keep it as-is so that progress is made.
                builder.Append(' ').Append(input[i]);
                i++;
                continue;
            }

            string attributeName = input.Substring(attributeStart, i - attributeStart);
            builder.Append(' ').Append(attributeName);

            int afterName = i;
            while (i < length && IsHtmlWhitespace(input[i]))
            {
                i++;
            }

            if (i < length && input[i] == '=')
            {
                i++;
                while (i < length && IsHtmlWhitespace(input[i]))
                {
                    i++;
                }

                if (i < length && (input[i] == '"' || input[i] == '\''))
                {
                    char quote = input[i];
                    int valueStart = i;
                    i++;
                    while (i < length && input[i] != quote)
                    {
                        i++;
                    }

                    if (i >= length)
                    {
                        // Unterminated quoted value: the tag is not usable.
                        return false;
                    }

                    i++;
                    builder.Append('=').Append(input.Substring(valueStart, i - valueStart));
                }
                else
                {
                    int valueStart = i;
                    while (i < length && !IsHtmlWhitespace(input[i]) && input[i] != '>')
                    {
                        i++;
                    }

                    builder.Append('=');
                    if (i > valueStart)
                    {
                        builder.Append(input, valueStart, i - valueStart);
                    }
                }
            }
            else
            {
                i = afterName;
            }
        }

        builder.Append(isSelfClosing ? "/>" : ">");
        normalizedTag = builder.ToString();
        return true;
    }

    private static int FindClosingTag(string input, int startIndex, string name)
    {
        int i = startIndex;
        while (i < input.Length)
        {
            int index = input.IndexOf("</", i, StringComparison.Ordinal);
            if (index < 0)
            {
                return -1;
            }

            int nameStart = index + 2;
            if (nameStart + name.Length <= input.Length
                && string.Compare(input, nameStart, name, 0, name.Length, StringComparison.OrdinalIgnoreCase) == 0)
            {
                int after = nameStart + name.Length;
                if (after >= input.Length || IsHtmlWhitespace(input[after]) || input[after] == '>')
                {
                    return index;
                }
            }

            i = index + 2;
        }

        return -1;
    }

    private static string Minify(List<HtmlToken> tokens)
    {
        var builder = new StringBuilder();
        HtmlToken? previous = null;

        for (int i = 0; i < tokens.Count; i++)
        {
            HtmlToken token = tokens[i];

            if (token.Kind == HtmlTokenKind.Comment)
            {
                if (IsConditionalComment(token.Raw))
                {
                    builder.Append(token.Raw);
                }

                continue;
            }

            if (token.Kind == HtmlTokenKind.Text)
            {
                string text = BuildMinifiedText(tokens, i, previous, builder);
                if (text.Length > 0)
                {
                    builder.Append(text);
                }

                previous = token;
                continue;
            }

            if (token.Kind == HtmlTokenKind.Doctype)
            {
                builder.Append(CollapseWhitespace(token.Raw));
            }
            else
            {
                builder.Append(token.Raw);
            }

            previous = token;
        }

        return builder.ToString();
    }

    private static string BuildMinifiedText(List<HtmlToken> tokens, int index, HtmlToken? previous, StringBuilder builder)
    {
        string text = CollapseWhitespace(tokens[index].Raw);
        if (text.Length == 0)
        {
            return string.Empty;
        }

        bool previousIsInline = previous.HasValue && IsInlineBoundary(previous.Value);
        HtmlToken? next = FindNextSignificantToken(tokens, index + 1);
        bool nextIsInline = next.HasValue && IsInlineBoundary(next.Value);

        bool keepLeadingSpace = text[0] == ' ' && previousIsInline;
        bool keepTrailingSpace = text[^1] == ' ' && nextIsInline;

        if (text[0] == ' ')
        {
            text = text.Substring(1);
            if (keepLeadingSpace)
            {
                text = " " + text;
            }
        }

        if (text.Length > 0 && text[^1] == ' ')
        {
            text = text.Substring(0, text.Length - 1);
            if (keepTrailingSpace)
            {
                text += " ";
            }
        }

        if (text.Length == 0 && previousIsInline && nextIsInline)
        {
            text = " ";
        }

        if (text.Length == 0)
        {
            return string.Empty;
        }

        if (builder.Length > 0 && builder[^1] == ' ' && text[0] == ' ')
        {
            // The previous token already ends with a space (for example when a comment was removed).
            text = text.Substring(1);
        }

        return text;
    }

    private static string Beautify(List<HtmlToken> tokens, Indentation indentation)
    {
        string indentUnit = indentation switch
        {
            Indentation.TwoSpaces => "  ",
            Indentation.FourSpaces => "    ",
            Indentation.OneTab => "\t",
            _ => string.Empty
        };

        var buffer = new BeautifyBuffer(indentUnit);
        HtmlToken? previous = null;
        int rawBlockDepth = 0;

        for (int i = 0; i < tokens.Count; i++)
        {
            HtmlToken token = tokens[i];

            switch (token.Kind)
            {
                case HtmlTokenKind.Comment:
                    if (rawBlockDepth > 0 && previous.HasValue)
                    {
                        // A comment inside a raw block never happens (raw content is a single token).
                        buffer.Append(token.Raw);
                    }
                    else if (previous.HasValue && IsInlineBoundary(previous.Value) && !buffer.CurrentLineIsEmpty)
                    {
                        buffer.Append(token.Raw);
                    }
                    else
                    {
                        buffer.FlushLine();
                        buffer.Append(NormalizeNewLines(token.Raw));
                        buffer.FlushLine();
                    }

                    break;

                case HtmlTokenKind.Doctype:
                    buffer.FlushLine();
                    buffer.Append(CollapseWhitespace(token.Raw));
                    buffer.FlushLine();
                    previous = token;
                    break;

                case HtmlTokenKind.RawText:
                    buffer.Append(NormalizeNewLines(token.Raw));
                    previous = token;
                    break;

                case HtmlTokenKind.StartTag:
                    {
                        string name = token.Name;

                        if (rawBlockDepth == 0 && RawTextElements.Contains(name) && !InlineElements.Contains(name) && !token.IsSelfClosing)
                        {
                            buffer.FlushLine();
                            buffer.Append(token.Raw);
                            rawBlockDepth++;
                        }
                        else if (InlineElements.Contains(name))
                        {
                            buffer.Append(token.Raw);
                        }
                        else
                        {
                            buffer.FlushLine();
                            buffer.Append(token.Raw);
                            buffer.FlushLine();

                            if (!token.IsSelfClosing && !VoidElements.Contains(name))
                            {
                                buffer.IndentLevel++;
                            }
                        }

                        previous = token;
                        break;
                    }

                case HtmlTokenKind.EndTag:
                    {
                        string name = token.Name;

                        if (rawBlockDepth > 0)
                        {
                            buffer.Append(token.Raw);
                            rawBlockDepth--;
                            if (rawBlockDepth == 0)
                            {
                                buffer.FlushLine();
                            }
                        }
                        else if (InlineElements.Contains(name))
                        {
                            buffer.Append(token.Raw);
                        }
                        else
                        {
                            buffer.FlushLine();
                            buffer.IndentLevel--;
                            buffer.Append(token.Raw);
                            buffer.FlushLine();
                        }

                        previous = token;
                        break;
                    }

                case HtmlTokenKind.Text:
                    {
                        string text = BuildBeautifiedText(tokens, i, previous, buffer);
                        if (text.Length > 0)
                        {
                            buffer.Append(text);
                        }

                        previous = token;
                        break;
                    }
            }
        }

        return buffer.Build();
    }

    private static string BuildBeautifiedText(List<HtmlToken> tokens, int index, HtmlToken? previous, BeautifyBuffer buffer)
    {
        string text = CollapseWhitespace(tokens[index].Raw);
        if (text.Length == 0)
        {
            return string.Empty;
        }

        bool previousIsInline = previous.HasValue && IsInlineBoundary(previous.Value);
        HtmlToken? next = FindNextSignificantToken(tokens, index + 1);
        bool nextIsInline = next.HasValue && IsInlineBoundary(next.Value);

        bool keepLeadingSpace = text[0] == ' ' && previousIsInline;
        bool keepTrailingSpace = text[^1] == ' ' && nextIsInline;

        if (text[0] == ' ')
        {
            text = text.Substring(1);
            if (keepLeadingSpace && !buffer.CurrentLineIsEmpty && !buffer.CurrentLineEndsWithSpace)
            {
                text = " " + text;
            }
        }

        if (text.Length > 0 && text[^1] == ' ')
        {
            text = text.Substring(0, text.Length - 1);
            if (keepTrailingSpace)
            {
                text += " ";
            }
        }

        if (text.Length == 0 && previousIsInline && nextIsInline && !buffer.CurrentLineIsEmpty && !buffer.CurrentLineEndsWithSpace)
        {
            text = " ";
        }

        return text;
    }

    private static HtmlToken? FindNextSignificantToken(List<HtmlToken> tokens, int startIndex)
    {
        for (int i = startIndex; i < tokens.Count; i++)
        {
            if (tokens[i].Kind != HtmlTokenKind.Comment)
            {
                return tokens[i];
            }
        }

        return null;
    }

    private static bool IsInlineBoundary(HtmlToken token)
    {
        return token.Kind switch
        {
            HtmlTokenKind.Text => true,
            HtmlTokenKind.StartTag => InlineElements.Contains(token.Name),
            HtmlTokenKind.EndTag => InlineElements.Contains(token.Name),
            HtmlTokenKind.RawText => InlineElements.Contains(token.Name),
            _ => false
        };
    }

    private static bool IsConditionalComment(string comment)
    {
        return comment.StartsWith("<!--[if", StringComparison.OrdinalIgnoreCase)
            || comment.Contains("<![endif]", StringComparison.OrdinalIgnoreCase);
    }

    private static string CollapseWhitespace(string text)
    {
        var builder = new StringBuilder(text.Length);
        bool pendingSpace = false;

        foreach (char c in text)
        {
            if (IsHtmlWhitespace(c))
            {
                if (!pendingSpace)
                {
                    pendingSpace = true;
                    builder.Append(' ');
                }

                continue;
            }

            pendingSpace = false;
            builder.Append(c);
        }

        return builder.ToString();
    }

    private static string NormalizeNewLines(string text)
    {
        return text
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal)
            .Replace("\n", Environment.NewLine, StringComparison.Ordinal);
    }

    private static bool StartsWith(string input, int index, string value)
    {
        return input.Length - index >= value.Length
            && string.CompareOrdinal(input, index, value, 0, value.Length) == 0;
    }

    private static bool IsHtmlWhitespace(char c)
    {
        return c is ' ' or '\t' or '\n' or '\r' or '\f';
    }

    private static bool IsTagNameChar(char c)
    {
        return char.IsLetterOrDigit(c) || c is '-' or '_' or ':' or '.';
    }

    private readonly struct HtmlToken
    {
        public HtmlToken(HtmlTokenKind kind, string name, string raw, bool isSelfClosing = false)
        {
            Kind = kind;
            Name = name;
            Raw = raw;
            IsSelfClosing = isSelfClosing;
        }

        public HtmlTokenKind Kind { get; }

        /// <summary>
        /// Gets the tag name as written in the input for start and end tags, the owning element name for raw text, or an empty string.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the raw or normalized text carried by the token.
        /// </summary>
        public string Raw { get; }

        public bool IsSelfClosing { get; }
    }

    private sealed class BeautifyBuffer
    {
        private readonly string _indentUnit;
        private readonly List<string> _lines = new();
        private readonly StringBuilder _currentLine = new();
        private int _indentLevel;

        public BeautifyBuffer(string indentUnit)
        {
            _indentUnit = indentUnit;
        }

        public int IndentLevel
        {
            get => _indentLevel;
            set => _indentLevel = Math.Max(0, value);
        }

        public bool CurrentLineIsEmpty => _currentLine.Length == 0;

        public bool CurrentLineEndsWithSpace => _currentLine.Length > 0 && _currentLine[^1] == ' ';

        public void Append(string text)
        {
            _currentLine.Append(text);
        }

        public void FlushLine()
        {
            while (_currentLine.Length > 0 && _currentLine[^1] == ' ')
            {
                _currentLine.Length--;
            }

            if (_currentLine.Length == 0)
            {
                return;
            }

            var indent = new StringBuilder(_indentLevel * _indentUnit.Length);
            for (int i = 0; i < _indentLevel; i++)
            {
                indent.Append(_indentUnit);
            }

            _lines.Add(indent.ToString() + _currentLine.ToString());
            _currentLine.Clear();
        }

        public string Build()
        {
            FlushLine();
            return string.Join(Environment.NewLine, _lines);
        }
    }
}
