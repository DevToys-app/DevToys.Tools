using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

/// <summary>
/// Best-effort repair of relaxed JSON-like text into strict JSON.
/// Supports the common relaxations found in JavaScript object literals, Python dictionaries and hand written JSON:
/// comments, unquoted property names, single-quoted strings, trailing or missing commas, JavaScript/Python literals
/// (True, False, None, undefined, NaN, Infinity) and unquoted string values.
/// </summary>
internal static class JsonRepairHelper
{
    private const int MaxDepth = 64;

    /// <summary>
    /// Attempts to convert <paramref name="input"/> into strict JSON text.
    /// </summary>
    /// <param name="input">The relaxed JSON-like text to repair.</param>
    /// <param name="repairedJson">When this method returns <see langword="true"/>, contains compact strict JSON text.</param>
    /// <returns><see langword="true"/> when the input could be repaired; otherwise <see langword="false"/>.</returns>
    internal static bool TryRepair(string? input, out string? repairedJson)
    {
        repairedJson = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var context = new RepairContext(input);
        context.SkipTrivia();

        if (context.IsAtEnd || !context.ParseValue())
        {
            return false;
        }

        context.SkipTrivia();

        // Tolerate a trailing semicolon, like a JavaScript assignment statement would have.
        if (!context.IsAtEnd && context.Current == ';')
        {
            context.Advance();
            context.SkipTrivia();
        }

        if (!context.IsAtEnd)
        {
            return false;
        }

        repairedJson = context.Output.ToString();
        return true;
    }

    private sealed class RepairContext
    {
        private readonly string _input;
        private readonly StringBuilder _output = new();
        private int _position;
        private int _depth;

        internal RepairContext(string input)
        {
            _input = input;
        }

        internal StringBuilder Output => _output;

        internal bool IsAtEnd => _position >= _input.Length;

        internal char Current => _input[_position];

        internal void Advance()
        {
            _position++;
        }

        internal void SkipTrivia()
        {
            while (!IsAtEnd)
            {
                char current = Current;
                if (char.IsWhiteSpace(current) || current == '\uFEFF')
                {
                    _position++;
                    continue;
                }

                if (current == '/' && _position + 1 < _input.Length)
                {
                    char next = _input[_position + 1];
                    if (next == '/')
                    {
                        _position += 2;
                        while (!IsAtEnd && Current != '\n' && Current != '\r')
                        {
                            _position++;
                        }

                        continue;
                    }

                    if (next == '*')
                    {
                        int end = _input.IndexOf("*/", _position + 2, StringComparison.Ordinal);
                        _position = end < 0 ? _input.Length : end + 2;
                        continue;
                    }
                }

                break;
            }
        }

        internal bool ParseValue()
        {
            SkipTrivia();

            if (IsAtEnd)
            {
                return false;
            }

            switch (Current)
            {
                case '{':
                    return ParseObject();
                case '[':
                    return ParseArray();
                case '"':
                case '\'':
                    return ParseQuotedString();
                default:
                    return ParseBareValue();
            }
        }

        private bool ParseObject()
        {
            if (_depth >= MaxDepth)
            {
                return false;
            }

            _depth++;
            _output.Append('{');
            Advance();

            bool hasMembers = false;
            while (true)
            {
                SkipTrivia();

                if (IsAtEnd)
                {
                    break;
                }

                if (Current == '}')
                {
                    Advance();
                    break;
                }

                if (Current == ',')
                {
                    Advance();
                    continue;
                }

                if (hasMembers)
                {
                    _output.Append(',');
                }

                if (!ParsePropertyName())
                {
                    return false;
                }

                SkipTrivia();
                if (!IsAtEnd && Current == ':')
                {
                    Advance();
                    _output.Append(':');

                    if (!ParseValue())
                    {
                        return false;
                    }
                }
                else
                {
                    // Shorthand property without a value, e.g. "{ a }". Repair it as an explicit null.
                    _output.Append(":null");
                }

                hasMembers = true;
            }

            _output.Append('}');
            _depth--;
            return true;
        }

        private bool ParseArray()
        {
            if (_depth >= MaxDepth)
            {
                return false;
            }

            _depth++;
            _output.Append('[');
            Advance();

            bool hasItems = false;
            while (true)
            {
                SkipTrivia();

                if (IsAtEnd)
                {
                    break;
                }

                if (Current == ']')
                {
                    Advance();
                    break;
                }

                if (Current == ',')
                {
                    Advance();
                    continue;
                }

                if (hasItems)
                {
                    _output.Append(',');
                }

                if (!ParseValue())
                {
                    return false;
                }

                hasItems = true;
            }

            _output.Append(']');
            _depth--;
            return true;
        }

        private bool ParsePropertyName()
        {
            SkipTrivia();

            if (IsAtEnd)
            {
                return false;
            }

            char current = Current;
            if (current == '"' || current == '\'')
            {
                return ParseQuotedString();
            }

            if (current == '{' || current == '}' || current == '[' || current == ']' || current == ',' || current == ':')
            {
                return false;
            }

            string name = ReadBareToken(stopAtColon: true);
            if (name.Length == 0)
            {
                return false;
            }

            AppendJsonString(name);
            return true;
        }

        private bool ParseQuotedString()
        {
            char quote = Current;
            Advance();
            _output.Append('"');

            while (!IsAtEnd)
            {
                char current = Current;

                if (current == quote)
                {
                    Advance();
                    _output.Append('"');
                    return true;
                }

                if (current == '\\')
                {
                    Advance();
                    if (IsAtEnd)
                    {
                        // Dangling backslash at the end of the input: drop it and close the string.
                        break;
                    }

                    char escaped = Current;
                    Advance();
                    switch (escaped)
                    {
                        case '"':
                            _output.Append("\\\"");
                            break;
                        case '\'':
                            _output.Append('\'');
                            break;
                        case '\\':
                            _output.Append("\\\\");
                            break;
                        case '/':
                            _output.Append('/');
                            break;
                        case 'b':
                        case 'f':
                        case 'n':
                        case 'r':
                        case 't':
                            _output.Append('\\').Append(escaped);
                            break;
                        case 'u':
                            if (_position + 4 <= _input.Length && IsHexDigits(_input, _position, 4))
                            {
                                _output.Append("\\u").Append(_input, _position, 4);
                                _position += 4;
                            }
                            else
                            {
                                _output.Append('u');
                            }

                            break;
                        case '\r':
                            if (!IsAtEnd && Current == '\n')
                            {
                                Advance();
                            }

                            break;
                        case '\n':
                            break;
                        default:
                            AppendEscapedChar(escaped);
                            break;
                    }

                    continue;
                }

                if (current == '"')
                {
                    // A double quote inside a single-quoted string.
                    _output.Append("\\\"");
                    Advance();
                    continue;
                }

                if (current == '\r')
                {
                    if (_position + 1 < _input.Length && _input[_position + 1] == '\n')
                    {
                        Advance();
                    }

                    _output.Append("\\n");
                    Advance();
                    continue;
                }

                AppendEscapedChar(current);
                Advance();
            }

            _output.Append('"');
            return true;
        }

        private bool ParseBareValue()
        {
            string token = ReadBareToken(stopAtColon: false);
            if (token.Length == 0)
            {
                return false;
            }

            switch (token)
            {
                case "true":
                case "True":
                case "TRUE":
                    _output.Append("true");
                    return true;
                case "false":
                case "False":
                case "FALSE":
                    _output.Append("false");
                    return true;
                case "null":
                case "Null":
                case "NULL":
                case "None":
                case "undefined":
                case "NaN":
                case "nan":
                case "Infinity":
                case "-Infinity":
                case "+Infinity":
                case "inf":
                case "-inf":
                    _output.Append("null");
                    return true;
            }

            if (TryNormalizeNumber(token, out string normalizedNumber))
            {
                _output.Append(normalizedNumber);
                return true;
            }

            AppendJsonString(token);
            return true;
        }

        private string ReadBareToken(bool stopAtColon)
        {
            int start = _position;
            while (!IsAtEnd)
            {
                char current = Current;
                if (char.IsWhiteSpace(current)
                    || current == '{' || current == '}' || current == '[' || current == ']'
                    || current == ',' || current == '"' || current == '\''
                    || (stopAtColon && current == ':'))
                {
                    break;
                }

                Advance();
            }

            return _input.Substring(start, _position - start);
        }

        private void AppendJsonString(string value)
        {
            _output.Append('"');
            foreach (char c in value)
            {
                AppendEscapedChar(c);
            }

            _output.Append('"');
        }

        private void AppendEscapedChar(char value)
        {
            switch (value)
            {
                case '"':
                    _output.Append("\\\"");
                    break;
                case '\\':
                    _output.Append("\\\\");
                    break;
                case '\b':
                    _output.Append("\\b");
                    break;
                case '\f':
                    _output.Append("\\f");
                    break;
                case '\n':
                    _output.Append("\\n");
                    break;
                case '\r':
                    _output.Append("\\r");
                    break;
                case '\t':
                    _output.Append("\\t");
                    break;
                default:
                    if (value < 0x20)
                    {
                        _output.Append("\\u").Append(((int)value).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        _output.Append(value);
                    }

                    break;
            }
        }

        private static bool TryNormalizeNumber(string token, out string normalizedNumber)
        {
            normalizedNumber = string.Empty;
            int index = 0;
            bool negative = false;
            if (token[0] == '+' || token[0] == '-')
            {
                negative = token[0] == '-';
                index = 1;
            }

            int integerStart = index;
            while (index < token.Length && IsAsciiDigit(token[index]))
            {
                index++;
            }

            int integerEnd = index;
            int fractionStart = -1;
            int fractionEnd = -1;
            if (index < token.Length && token[index] == '.')
            {
                index++;
                fractionStart = index;
                while (index < token.Length && IsAsciiDigit(token[index]))
                {
                    index++;
                }

                fractionEnd = index;
            }

            if (integerEnd == integerStart && fractionEnd == fractionStart)
            {
                return false;
            }

            int exponentStart = -1;
            if (index < token.Length && (token[index] == 'e' || token[index] == 'E'))
            {
                exponentStart = index;
                index++;
                if (index < token.Length && (token[index] == '+' || token[index] == '-'))
                {
                    index++;
                }

                int exponentDigitsStart = index;
                while (index < token.Length && IsAsciiDigit(token[index]))
                {
                    index++;
                }

                if (index == exponentDigitsStart)
                {
                    return false;
                }
            }

            if (index != token.Length)
            {
                return false;
            }

            string integerPart = token.Substring(integerStart, integerEnd - integerStart).TrimStart('0');
            if (integerPart.Length == 0)
            {
                integerPart = "0";
            }

            var builder = new StringBuilder();
            if (negative)
            {
                builder.Append('-');
            }

            builder.Append(integerPart);
            if (fractionStart >= 0)
            {
                string fractionPart = token.Substring(fractionStart, fractionEnd - fractionStart);
                builder.Append('.').Append(fractionPart.Length == 0 ? "0" : fractionPart);
            }

            if (exponentStart >= 0)
            {
                builder.Append(token, exponentStart, token.Length - exponentStart);
            }

            normalizedNumber = builder.ToString();
            return true;
        }

        private static bool IsAsciiDigit(char value)
        {
            return value >= '0' && value <= '9';
        }

        private static bool IsHexDigits(string input, int start, int count)
        {
            for (int i = 0; i < count; i++)
            {
                char c = input[start + i];
                bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!isHex)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
