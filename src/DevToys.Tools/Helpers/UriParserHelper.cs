using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace DevToys.Tools.Helpers;

internal enum UriParserError
{
    None,
    Empty,
    InvalidScheme,
    InvalidHost,
    InvalidPort
}

/// <summary>
/// Parses a URI, or a raw query string, into its RFC 3986 components.
/// </summary>
internal static class UriParserHelper
{
    /// <summary>
    /// Regular expression from RFC 3986 Appendix B. Group 1 is the scheme, group 2 the authority (without "//"),
    /// group 3 the path, group 4 the query (without "?") and group 5 the fragment (without "#").
    /// </summary>
    private static readonly Regex UriPattern = new(
        @"^(?:([^:/?#]+):)?(?://([^/?#]*))?([^?#]*)(?:\?([^#]*))?(?:#(.*))?$",
        RegexOptions.CultureInvariant | RegexOptions.Singleline);

    private static readonly Regex SchemePattern = new(
        "^[A-Za-z][A-Za-z0-9+.\\-]*$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Tries to parse the given input and describe its components as JSON.
    /// </summary>
    /// <param name="input">A URI, or a raw query string when <paramref name="queryStringMode"/> is <see langword="true"/>.</param>
    /// <param name="queryStringMode">
    /// When <see langword="true"/>, the whole input is parsed as a raw query string such as <c>a=1&amp;b=2</c> instead of a URI.
    /// </param>
    /// <param name="json">The JSON description of the parsed input when parsing succeeds.</param>
    /// <param name="errorDetail">The part of the input that caused the error when parsing fails.</param>
    /// <returns>The result of the parsing.</returns>
    internal static UriParserError TryParse(string? input, bool queryStringMode, out string? json, out string? errorDetail)
    {
        json = null;
        errorDetail = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return UriParserError.Empty;
        }

        string text = input.Trim();

        string? scheme = null;
        string? userInfo = null;
        string? host = null;
        int? port = null;
        string? query;
        string path;
        string? fragment = null;

        if (queryStringMode)
        {
            query = text[0] == '?' ? text[1..] : text;
            path = string.Empty;
        }
        else
        {
            // The pattern always matches because every part of a URI is optional.
            Match match = UriPattern.Match(text);

            string? rawScheme = match.Groups[1].Success ? match.Groups[1].Value : null;
            if (rawScheme is not null && !SchemePattern.IsMatch(rawScheme))
            {
                errorDetail = rawScheme;
                return UriParserError.InvalidScheme;
            }

            scheme = rawScheme;
            path = match.Groups[3].Value;
            query = match.Groups[4].Success ? match.Groups[4].Value : null;
            fragment = match.Groups[5].Success ? match.Groups[5].Value : null;

            if (match.Groups[2].Success)
            {
                UriParserError authorityError = ParseAuthority(
                    match.Groups[2].Value,
                    out userInfo,
                    out host,
                    out port,
                    out errorDetail);

                if (authorityError != UriParserError.None)
                {
                    return authorityError;
                }
            }
        }

        List<(string Name, string Value)> parameters = ParseQueryParameters(query);

        json = BuildJson(scheme, userInfo, host, port, path, query, fragment, parameters);
        return UriParserError.None;
    }

    private static UriParserError ParseAuthority(
        string authority,
        out string? userInfo,
        out string? host,
        out int? port,
        out string? errorDetail)
    {
        userInfo = null;
        host = null;
        port = null;
        errorDetail = null;

        string hostAndPort = authority;

        int atIndex = authority.LastIndexOf('@');
        if (atIndex >= 0)
        {
            userInfo = authority[..atIndex];
            hostAndPort = authority[(atIndex + 1)..];
        }

        if (hostAndPort.Length == 0)
        {
            return UriParserError.None;
        }

        string hostText;
        string? portText = null;

        if (hostAndPort[0] == '[')
        {
            int bracketIndex = hostAndPort.IndexOf(']');
            if (bracketIndex < 0)
            {
                errorDetail = authority;
                return UriParserError.InvalidHost;
            }

            hostText = hostAndPort[..(bracketIndex + 1)];
            string remainder = hostAndPort[(bracketIndex + 1)..];
            if (remainder.Length > 0)
            {
                if (remainder[0] != ':')
                {
                    errorDetail = authority;
                    return UriParserError.InvalidHost;
                }

                portText = remainder[1..];
            }
        }
        else
        {
            int colonIndex = hostAndPort.LastIndexOf(':');
            if (colonIndex >= 0)
            {
                hostText = hostAndPort[..colonIndex];
                portText = hostAndPort[(colonIndex + 1)..];
            }
            else
            {
                hostText = hostAndPort;
            }

            if (hostText.Contains(':'))
            {
                // Unbracketed IPv6 literals and hosts with several colons are not valid.
                errorDetail = authority;
                return UriParserError.InvalidHost;
            }
        }

        if (hostText.Length > 0)
        {
            host = hostText;
        }

        if (!string.IsNullOrEmpty(portText))
        {
            if (!TryParsePort(portText, out int portNumber))
            {
                errorDetail = portText;
                return UriParserError.InvalidPort;
            }

            port = portNumber;
        }

        return UriParserError.None;
    }

    private static bool TryParsePort(string portText, out int port)
    {
        port = 0;

        string digits = portText.TrimStart('0');
        if (digits.Length > 5)
        {
            return false;
        }

        foreach (char c in digits)
        {
            if (c < '0' || c > '9')
            {
                return false;
            }
        }

        // When every digit was a leading zero (for example "0" or "000"), the port is 0.
        if (digits.Length == 0)
        {
            return true;
        }

        int value = int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        if (value > 65535)
        {
            return false;
        }

        port = value;
        return true;
    }

    private static List<(string Name, string Value)> ParseQueryParameters(string? query)
    {
        var parameters = new List<(string Name, string Value)>();

        if (string.IsNullOrEmpty(query))
        {
            return parameters;
        }

        foreach (string segment in query.Split('&'))
        {
            if (segment.Length == 0)
            {
                continue;
            }

            int equalsIndex = segment.IndexOf('=');
            string rawName = equalsIndex >= 0 ? segment[..equalsIndex] : segment;
            string rawValue = equalsIndex >= 0 ? segment[(equalsIndex + 1)..] : string.Empty;

            parameters.Add((DecodeFormComponent(rawName), DecodeFormComponent(rawValue)));
        }

        return parameters;
    }

    /// <summary>
    /// Decodes an application/x-www-form-urlencoded component: '+' becomes a space and %XX escapes are decoded as UTF-8.
    /// Invalid escapes are kept as written.
    /// </summary>
    private static string DecodeFormComponent(string value)
    {
        var bytes = new List<byte>(value.Length);

        for (int i = 0; i < value.Length;)
        {
            char c = value[i];

            if (c == '+')
            {
                bytes.Add((byte)' ');
                i++;
            }
            else if (c == '%'
                && i + 2 < value.Length
                && TryGetHexDigitValue(value[i + 1], out int high)
                && TryGetHexDigitValue(value[i + 2], out int low))
            {
                bytes.Add((byte)((high << 4) | low));
                i += 3;
            }
            else
            {
                int charLength = char.IsHighSurrogate(c)
                    && i + 1 < value.Length
                    && char.IsLowSurrogate(value[i + 1])
                        ? 2
                        : 1;

                bytes.AddRange(Encoding.UTF8.GetBytes(value.Substring(i, charLength)));
                i += charLength;
            }
        }

        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    private static bool TryGetHexDigitValue(char c, out int value)
    {
        if (c >= '0' && c <= '9')
        {
            value = c - '0';
            return true;
        }

        if (c >= 'a' && c <= 'f')
        {
            value = c - 'a' + 10;
            return true;
        }

        if (c >= 'A' && c <= 'F')
        {
            value = c - 'A' + 10;
            return true;
        }

        value = 0;
        return false;
    }

    private static string BuildJson(
        string? scheme,
        string? userInfo,
        string? host,
        int? port,
        string path,
        string? query,
        string? fragment,
        IReadOnlyList<(string Name, string Value)> parameters)
    {
        var stringBuilder = new StringBuilder();
        using (var stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
        using (var jsonWriter = new JsonTextWriter(stringWriter))
        {
            jsonWriter.Formatting = Formatting.Indented;
            jsonWriter.IndentChar = ' ';
            jsonWriter.Indentation = 2;

            jsonWriter.WriteStartObject();
            WriteStringOrNull(jsonWriter, "scheme", scheme);
            WriteStringOrNull(jsonWriter, "userInfo", userInfo);
            WriteStringOrNull(jsonWriter, "host", host);
            jsonWriter.WritePropertyName("port");
            if (port.HasValue)
            {
                jsonWriter.WriteValue(port.Value);
            }
            else
            {
                jsonWriter.WriteNull();
            }

            WriteStringOrNull(jsonWriter, "path", path);
            WriteStringOrNull(jsonWriter, "query", query);
            WriteStringOrNull(jsonWriter, "fragment", fragment);

            jsonWriter.WritePropertyName("queryParameters");
            jsonWriter.WriteStartArray();
            foreach ((string name, string value) in parameters)
            {
                jsonWriter.WriteStartObject();
                WriteStringOrNull(jsonWriter, "name", name);
                WriteStringOrNull(jsonWriter, "value", value);
                jsonWriter.WriteEndObject();
            }

            jsonWriter.WriteEndArray();
            jsonWriter.WriteEndObject();
        }

        return stringBuilder.ToString();
    }

    private static void WriteStringOrNull(JsonTextWriter writer, string propertyName, string? value)
    {
        writer.WritePropertyName(propertyName);
        if (value is null)
        {
            writer.WriteNull();
        }
        else
        {
            writer.WriteValue(value);
        }
    }
}
