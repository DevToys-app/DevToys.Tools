using System.Globalization;
using System.Text;
using Newtonsoft.Json;

namespace DevToys.Tools.Helpers;

internal static class EnvJsonHelper
{
    internal enum EnvJsonParseError
    {
        None,
        Empty,
        MissingEquals,
        MissingKey,
        InvalidKey,
        UnterminatedQuote,
        InvalidValue
    }

    internal static EnvJsonParseError TryConvert(string? input, out string? json, out int errorLineNumber)
    {
        json = null;
        errorLineNumber = 0;

        if (string.IsNullOrWhiteSpace(input))
        {
            return EnvJsonParseError.Empty;
        }

        var variables = new List<(string Key, string Value)>();
        var indexByKey = new Dictionary<string, int>(StringComparer.Ordinal);
        string[] lines = input.ReplaceLineEndings("\n").Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            string line = lines[i].Trim();

            if (line.Length == 0 || line[0] == '#')
            {
                continue;
            }

            if (TryStripExportPrefix(line, out string remaining))
            {
                line = remaining.TrimStart();
                if (line.Length == 0)
                {
                    continue;
                }
            }

            int equalsIndex = line.IndexOf('=');
            if (equalsIndex < 0)
            {
                errorLineNumber = lineNumber;
                return EnvJsonParseError.MissingEquals;
            }

            string key = line[..equalsIndex].TrimEnd();
            if (key.Length == 0)
            {
                errorLineNumber = lineNumber;
                return EnvJsonParseError.MissingKey;
            }

            if (!IsValidKey(key))
            {
                errorLineNumber = lineNumber;
                return EnvJsonParseError.InvalidKey;
            }

            string valueText = line[(equalsIndex + 1)..];
            string trimmedValueText = valueText.TrimStart();

            string value;
            if (valueText.Length > trimmedValueText.Length && trimmedValueText.StartsWith('#'))
            {
                // The value is empty and only contains a comment, e.g. "KEY= # note".
                value = string.Empty;
            }
            else
            {
                EnvJsonParseError valueError = ParseValue(trimmedValueText, out value);
                if (valueError != EnvJsonParseError.None)
                {
                    errorLineNumber = lineNumber;
                    return valueError;
                }
            }

            if (indexByKey.TryGetValue(key, out int existingIndex))
            {
                variables[existingIndex] = (key, value);
            }
            else
            {
                indexByKey.Add(key, variables.Count);
                variables.Add((key, value));
            }
        }

        json = BuildJson(variables);
        return EnvJsonParseError.None;
    }

    private static bool TryStripExportPrefix(string line, out string remaining)
    {
        const string ExportPrefix = "export";

        if (line.Length > ExportPrefix.Length
            && line.StartsWith(ExportPrefix, StringComparison.Ordinal)
            && char.IsWhiteSpace(line[ExportPrefix.Length]))
        {
            remaining = line[ExportPrefix.Length..];
            return true;
        }

        remaining = line;
        return false;
    }

    private static bool IsValidKey(string key)
    {
        foreach (char c in key)
        {
            if (!char.IsLetterOrDigit(c) && c != '_' && c != '.' && c != '-')
            {
                return false;
            }
        }

        return true;
    }

    private static EnvJsonParseError ParseValue(string rawValue, out string value)
    {
        value = string.Empty;

        if (rawValue.Length == 0)
        {
            return EnvJsonParseError.None;
        }

        if (rawValue[0] == '"')
        {
            return ParseDoubleQuotedValue(rawValue, out value);
        }

        if (rawValue[0] == '\'')
        {
            return ParseSingleQuotedValue(rawValue, out value);
        }

        value = StripInlineComment(rawValue).TrimEnd(' ', '\t');
        return EnvJsonParseError.None;
    }

    private static EnvJsonParseError ParseDoubleQuotedValue(string rawValue, out string value)
    {
        value = string.Empty;
        var builder = new StringBuilder(rawValue.Length);

        for (int i = 1; i < rawValue.Length; i++)
        {
            char c = rawValue[i];

            if (c == '\\')
            {
                if (i + 1 >= rawValue.Length)
                {
                    return EnvJsonParseError.UnterminatedQuote;
                }

                i++;
                char escaped = rawValue[i];
                switch (escaped)
                {
                    case 'n':
                        builder.Append('\n');
                        break;
                    case 'r':
                        builder.Append('\r');
                        break;
                    case 't':
                        builder.Append('\t');
                        break;
                    case '\\':
                    case '"':
                    case '\'':
                        builder.Append(escaped);
                        break;
                    default:
                        builder.Append('\\').Append(escaped);
                        break;
                }
            }
            else if (c == '"')
            {
                if (!HasOnlyTrailingWhitespaceOrComment(rawValue, i + 1))
                {
                    return EnvJsonParseError.InvalidValue;
                }

                value = builder.ToString();
                return EnvJsonParseError.None;
            }
            else
            {
                builder.Append(c);
            }
        }

        return EnvJsonParseError.UnterminatedQuote;
    }

    private static EnvJsonParseError ParseSingleQuotedValue(string rawValue, out string value)
    {
        value = string.Empty;
        int closingIndex = rawValue.IndexOf('\'', 1);
        if (closingIndex < 0)
        {
            return EnvJsonParseError.UnterminatedQuote;
        }

        if (!HasOnlyTrailingWhitespaceOrComment(rawValue, closingIndex + 1))
        {
            return EnvJsonParseError.InvalidValue;
        }

        value = rawValue[1..closingIndex];
        return EnvJsonParseError.None;
    }

    private static bool HasOnlyTrailingWhitespaceOrComment(string text, int startIndex)
    {
        for (int i = startIndex; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '#')
            {
                return true;
            }

            if (!char.IsWhiteSpace(c))
            {
                return false;
            }
        }

        return true;
    }

    private static string StripInlineComment(string value)
    {
        for (int i = 0; i < value.Length - 1; i++)
        {
            if ((value[i] == ' ' || value[i] == '\t') && value[i + 1] == '#')
            {
                return value[..i];
            }
        }

        return value;
    }

    private static string BuildJson(IReadOnlyList<(string Key, string Value)> variables)
    {
        var stringBuilder = new StringBuilder();
        using (var stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
        using (var jsonWriter = new JsonTextWriter(stringWriter))
        {
            jsonWriter.Formatting = Formatting.Indented;
            jsonWriter.IndentChar = ' ';
            jsonWriter.Indentation = 2;

            jsonWriter.WriteStartObject();
            foreach ((string key, string value) in variables)
            {
                jsonWriter.WritePropertyName(key);
                jsonWriter.WriteValue(value);
            }
            jsonWriter.WriteEndObject();
        }

        return stringBuilder.ToString();
    }
}
