using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

internal enum CurlConversionError
{
    None,
    Empty,
    UnterminatedQuote,
    InvalidCommand,
    MissingValue,
    MissingUrl,
    MultipleUrls,
    InvalidHeader,
    UnsupportedOption,
    UnsupportedFileReference,
    UnsupportedUrl,
}

internal static class CurlHelper
{
    private const string FormContentType = "application/x-www-form-urlencoded";
    private const string JsonContentType = "application/json";

    private static readonly HashSet<string> IgnoredLongFlags = new(StringComparer.Ordinal)
    {
        "--silent",
        "--show-error",
        "--location",
        "--location-trusted",
        "--insecure",
        "--include",
        "--verbose",
        "--compressed",
        "--http1.0",
        "--http1.1",
        "--http2",
        "--http2-prior-knowledge",
        "--http3",
        "--no-buffer",
        "--fail",
        "--fail-with-body",
        "--globoff",
        "--ipv4",
        "--ipv6",
        "--disable",
        "--no-progress-meter",
        "--progress-bar",
        "--remote-name",
        "--remote-name-all",
        "--remote-header-name",
        "--create-dirs",
        "--path-as-is",
        "--raw",
        "--tr-encoding",
        "--tlsv1.2",
        "--tlsv1.3",
        "--ssl",
    };

    private static readonly HashSet<string> IgnoredLongOptionsWithValue = new(StringComparer.Ordinal)
    {
        "--output",
        "--output-dir",
        "--dump-header",
        "--write-out",
        "--max-time",
        "--connect-timeout",
        "--max-redirs",
        "--retry",
        "--retry-delay",
        "--retry-max-time",
        "--interface",
        "--cacert",
        "--capath",
        "--cert",
        "--key",
        "--proxy",
        "--proxy-user",
        "--cookie-jar",
        "--limit-rate",
        "--resolve",
        "--connect-to",
        "--trace",
        "--trace-ascii",
        "--stderr",
        "--config",
    };

    private const string ValueShortOptions = "XHdubAer";
    private const string IgnoredShortFlagCharacters = "sSLkivNfg46qOJR0";
    private const string IgnoredShortOptionsWithValue = "oDwmxeUcKE";

    /// <summary>
    /// Converts a curl command into a raw HTTP/1.1 request.
    /// </summary>
    internal static CurlConversionError TryConvert(string? input, out string request, out string detail)
    {
        request = string.Empty;
        detail = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            return CurlConversionError.Empty;
        }

        if (!TryTokenize(input!, out List<string> tokens, out int errorPosition))
        {
            detail = errorPosition.ToString(CultureInfo.InvariantCulture);
            return CurlConversionError.UnterminatedQuote;
        }

        if (tokens.Count == 0)
        {
            return CurlConversionError.Empty;
        }

        if (!IsCurlProgram(tokens[0]))
        {
            detail = tokens[0];
            return CurlConversionError.InvalidCommand;
        }

        var state = new ParseState();

        for (int i = 1; i < tokens.Count; i++)
        {
            string token = tokens[i];

            if (token == "--")
            {
                for (int j = i + 1; j < tokens.Count; j++)
                {
                    state.Positionals.Add(tokens[j]);
                }

                break;
            }

            if (token.StartsWith("--", StringComparison.Ordinal))
            {
                CurlConversionError error = ParseLongOption(tokens, ref i, token, state, out detail);
                if (error != CurlConversionError.None)
                {
                    return error;
                }

                continue;
            }

            if (token.Length > 1 && token[0] == '-')
            {
                CurlConversionError error = ParseShortOptions(tokens, ref i, token, state, out detail);
                if (error != CurlConversionError.None)
                {
                    return error;
                }

                continue;
            }

            state.Positionals.Add(token);
        }

        return BuildRequest(state, out request, out detail);
    }

    private static bool TryTokenize(string command, out List<string> tokens, out int errorPosition)
    {
        tokens = new List<string>();
        errorPosition = -1;

        var current = new StringBuilder();
        bool hasToken = false;
        int i = 0;

        while (i < command.Length)
        {
            char c = command[i];

            if (char.IsWhiteSpace(c))
            {
                if (hasToken)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    hasToken = false;
                }

                i++;
                continue;
            }

            if (c == '\'')
            {
                int quoteStart = i;
                i++;
                hasToken = true;
                int segmentStart = i;

                while (i < command.Length && command[i] != '\'')
                {
                    i++;
                }

                if (i >= command.Length)
                {
                    errorPosition = quoteStart;
                    return false;
                }

                current.Append(command, segmentStart, i - segmentStart);
                i++;
                continue;
            }

            if (c == '"')
            {
                int quoteStart = i;
                i++;
                hasToken = true;

                while (i < command.Length && command[i] != '"')
                {
                    char d = command[i];
                    if (d == '\\' && i + 1 < command.Length)
                    {
                        char escaped = command[i + 1];
                        if (escaped == '"' || escaped == '\\' || escaped == '$' || escaped == '`')
                        {
                            current.Append(escaped);
                            i += 2;
                            continue;
                        }

                        if (escaped == '\n')
                        {
                            i += 2;
                            continue;
                        }

                        if (escaped == '\r' && i + 2 < command.Length && command[i + 2] == '\n')
                        {
                            i += 3;
                            continue;
                        }
                    }

                    current.Append(d);
                    i++;
                }

                if (i >= command.Length)
                {
                    errorPosition = quoteStart;
                    return false;
                }

                i++;
                continue;
            }

            if (c == '\\')
            {
                if (i + 1 < command.Length)
                {
                    char escaped = command[i + 1];
                    if (escaped == '\n')
                    {
                        i += 2;
                        continue;
                    }

                    if (escaped == '\r' && i + 2 < command.Length && command[i + 2] == '\n')
                    {
                        i += 3;
                        continue;
                    }

                    current.Append(escaped);
                    i += 2;
                    hasToken = true;
                    continue;
                }

                current.Append(c);
                i++;
                hasToken = true;
                continue;
            }

            current.Append(c);
            hasToken = true;
            i++;
        }

        if (hasToken)
        {
            tokens.Add(current.ToString());
        }

        return true;
    }

    private static bool IsCurlProgram(string program)
    {
        int separator = program.LastIndexOfAny(new[] { '/', '\\' });
        string name = separator >= 0 ? program.Substring(separator + 1) : program;
        return string.Equals(name, "curl", StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "curl.exe", StringComparison.OrdinalIgnoreCase);
    }

    private static CurlConversionError ParseLongOption(List<string> tokens, ref int index, string token, ParseState state, out string detail)
    {
        detail = string.Empty;

        string name = token;
        string? inlineValue = null;
        int separator = token.IndexOf('=');
        if (separator > 0)
        {
            name = token.Substring(0, separator);
            inlineValue = token.Substring(separator + 1);
        }

        char option;
        switch (name)
        {
            case "--request":
                option = 'X';
                break;
            case "--header":
                option = 'H';
                break;
            case "--data":
            case "--data-ascii":
            case "--data-binary":
                option = 'd';
                break;
            case "--data-raw":
                option = 'D';
                break;
            case "--data-urlencode":
                option = 'E';
                break;
            case "--json":
                option = 'J';
                break;
            case "--user":
                option = 'u';
                break;
            case "--cookie":
                option = 'b';
                break;
            case "--user-agent":
                option = 'A';
                break;
            case "--referer":
                option = 'e';
                break;
            case "--range":
                option = 'r';
                break;
            case "--url":
                option = 'U';
                break;
            case "--get":
                state.GetMode = true;
                return CurlConversionError.None;
            case "--head":
                state.HeadMode = true;
                return CurlConversionError.None;
            default:
                if (IgnoredLongFlags.Contains(name))
                {
                    return CurlConversionError.None;
                }

                if (IgnoredLongOptionsWithValue.Contains(name))
                {
                    if (inlineValue is null && !TryTakeNext(tokens, ref index, out _))
                    {
                        detail = name;
                        return CurlConversionError.MissingValue;
                    }

                    return CurlConversionError.None;
                }

                detail = name;
                return CurlConversionError.UnsupportedOption;
        }

        string value;
        if (inlineValue is not null)
        {
            value = inlineValue;
        }
        else if (TryTakeNext(tokens, ref index, out string next))
        {
            value = next;
        }
        else
        {
            detail = name;
            return CurlConversionError.MissingValue;
        }

        return ApplyValue(option, value, state, out detail);
    }

    private static CurlConversionError ParseShortOptions(List<string> tokens, ref int index, string token, ParseState state, out string detail)
    {
        detail = string.Empty;

        int position = 1;
        while (position < token.Length)
        {
            char option = token[position];

            if (option == 'G')
            {
                state.GetMode = true;
                position++;
                continue;
            }

            if (option == 'I')
            {
                state.HeadMode = true;
                position++;
                continue;
            }

            if (IgnoredShortFlagCharacters.IndexOf(option) >= 0)
            {
                position++;
                continue;
            }

            bool takesValue = ValueShortOptions.IndexOf(option) >= 0;
            bool ignoredWithValue = IgnoredShortOptionsWithValue.IndexOf(option) >= 0;
            if (!takesValue && !ignoredWithValue)
            {
                detail = "-" + option;
                return CurlConversionError.UnsupportedOption;
            }

            string value;
            if (position + 1 < token.Length)
            {
                value = token.Substring(position + 1);
            }
            else if (TryTakeNext(tokens, ref index, out string next))
            {
                value = next;
            }
            else
            {
                detail = "-" + option;
                return CurlConversionError.MissingValue;
            }

            position = token.Length;

            if (takesValue)
            {
                CurlConversionError error = ApplyValue(option, value, state, out detail);
                if (error != CurlConversionError.None)
                {
                    return error;
                }
            }
        }

        return CurlConversionError.None;
    }

    private static bool TryTakeNext(List<string> tokens, ref int index, out string value)
    {
        if (index + 1 < tokens.Count)
        {
            index++;
            value = tokens[index];
            return true;
        }

        value = string.Empty;
        return false;
    }

    private static CurlConversionError ApplyValue(char option, string value, ParseState state, out string detail)
    {
        detail = string.Empty;

        switch (option)
        {
            case 'X':
                state.Method = value.Trim();
                return CurlConversionError.None;
            case 'H':
                return TryAddHeader(state.Headers, value, out detail);
            case 'd':
                if (value.StartsWith("@", StringComparison.Ordinal))
                {
                    detail = value;
                    return CurlConversionError.UnsupportedFileReference;
                }

                state.DataParts.Add(value);
                return CurlConversionError.None;
            case 'D':
                state.DataParts.Add(value);
                return CurlConversionError.None;
            case 'E':
                if (!TryEncodeUrlEncoded(value, out string encoded, out detail))
                {
                    return CurlConversionError.UnsupportedFileReference;
                }

                state.DataParts.Add(encoded);
                return CurlConversionError.None;
            case 'J':
                if (value.StartsWith("@", StringComparison.Ordinal))
                {
                    detail = value;
                    return CurlConversionError.UnsupportedFileReference;
                }

                state.JsonMode = true;
                state.DataParts.Add(value);
                return CurlConversionError.None;
            case 'u':
                state.UserCredentials = value;
                return CurlConversionError.None;
            case 'b':
                state.Cookie = value;
                return CurlConversionError.None;
            case 'A':
                state.UserAgent = value;
                return CurlConversionError.None;
            case 'e':
                state.Referer = value;
                return CurlConversionError.None;
            case 'r':
                state.Range = value;
                return CurlConversionError.None;
            case 'U':
                state.Url = value;
                return CurlConversionError.None;
            default:
                return CurlConversionError.None;
        }
    }

    private static CurlConversionError TryAddHeader(List<(string Name, string Value)> headers, string raw, out string detail)
    {
        detail = string.Empty;

        int colon = raw.IndexOf(':');
        string name = colon > 0 ? raw.Substring(0, colon).Trim() : string.Empty;
        if (colon < 0 || name.Length == 0)
        {
            detail = raw;
            return CurlConversionError.InvalidHeader;
        }

        headers.Add((name, raw.Substring(colon + 1).Trim()));
        return CurlConversionError.None;
    }

    private static bool TryEncodeUrlEncoded(string value, out string encoded, out string detail)
    {
        encoded = string.Empty;
        detail = string.Empty;

        int separator = value.IndexOf('=');
        if (separator < 0)
        {
            if (value.Contains('@'))
            {
                detail = value;
                return false;
            }

            encoded = Uri.EscapeDataString(value);
            return true;
        }

        string name = value.Substring(0, separator);
        string content = value.Substring(separator + 1);
        if (content.StartsWith("@", StringComparison.Ordinal))
        {
            detail = value;
            return false;
        }

        string encodedContent = Uri.EscapeDataString(content);
        encoded = name.Length == 0 ? encodedContent : name + "=" + encodedContent;
        return true;
    }

    private static CurlConversionError BuildRequest(ParseState state, out string request, out string detail)
    {
        request = string.Empty;
        detail = string.Empty;

        string? url;
        if (state.Url is not null)
        {
            if (state.Positionals.Count > 0)
            {
                detail = state.Positionals[0];
                return CurlConversionError.MultipleUrls;
            }

            url = state.Url;
        }
        else if (state.Positionals.Count == 0)
        {
            return CurlConversionError.MissingUrl;
        }
        else if (state.Positionals.Count > 1)
        {
            detail = state.Positionals[1];
            return CurlConversionError.MultipleUrls;
        }
        else
        {
            url = state.Positionals[0];
        }

        string normalizedUrl = url.Trim();
        if (normalizedUrl.Length == 0)
        {
            return CurlConversionError.MissingUrl;
        }

        if (!normalizedUrl.Contains("://", StringComparison.Ordinal))
        {
            normalizedUrl = "http://" + normalizedUrl;
        }

        if (!Uri.TryCreate(normalizedUrl, UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            detail = url;
            return CurlConversionError.UnsupportedUrl;
        }

        string body = state.GetMode ? string.Empty : string.Join("&", state.DataParts);

        string method;
        if (state.HeadMode)
        {
            method = "HEAD";
        }
        else if (!string.IsNullOrEmpty(state.Method))
        {
            method = state.Method!;
        }
        else if (body.Length > 0)
        {
            method = "POST";
        }
        else
        {
            method = "GET";
        }

        string target = uri.PathAndQuery;
        if (string.IsNullOrEmpty(target))
        {
            target = "/";
        }

        if (state.GetMode && state.DataParts.Count > 0)
        {
            string query = string.Join("&", state.DataParts);
            target = target.Contains('?') ? target + "&" + query : target + "?" + query;
        }

        var builder = new StringBuilder();
        builder.Append(method).Append(' ').Append(target).Append(" HTTP/1.1\n");

        var writtenHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach ((string name, string _) in state.Headers)
        {
            writtenHeaders.Add(name);
        }

        if (!writtenHeaders.Contains("Host"))
        {
            builder.Append("Host: ").Append(uri.Authority).Append('\n');
            writtenHeaders.Add("Host");
        }

        foreach ((string name, string value) in state.Headers)
        {
            builder.Append(name).Append(": ").Append(value).Append('\n');
        }

        AppendHeaderOnce(builder, writtenHeaders, "User-Agent", state.UserAgent);
        AppendHeaderOnce(builder, writtenHeaders, "Referer", state.Referer);
        AppendHeaderOnce(builder, writtenHeaders, "Cookie", state.Cookie);

        if (!string.IsNullOrEmpty(state.UserCredentials))
        {
            string credentials = state.UserCredentials!.Contains(':') ? state.UserCredentials! : state.UserCredentials! + ":";
            string token = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
            AppendHeaderOnce(builder, writtenHeaders, "Authorization", "Basic " + token);
        }

        if (!string.IsNullOrEmpty(state.Range))
        {
            AppendHeaderOnce(builder, writtenHeaders, "Range", "bytes=" + state.Range);
        }

        if (state.JsonMode && body.Length > 0)
        {
            AppendHeaderOnce(builder, writtenHeaders, "Accept", JsonContentType);
            AppendHeaderOnce(builder, writtenHeaders, "Content-Type", JsonContentType);
        }
        else if (body.Length > 0)
        {
            AppendHeaderOnce(builder, writtenHeaders, "Content-Type", FormContentType);
        }

        if (body.Length > 0)
        {
            AppendHeaderOnce(builder, writtenHeaders, "Content-Length", Encoding.UTF8.GetByteCount(body).ToString(CultureInfo.InvariantCulture));
            builder.Append('\n').Append(body);
        }

        request = builder.ToString();
        if (body.Length == 0)
        {
            request = request.Substring(0, request.Length - 1);
        }

        return CurlConversionError.None;
    }

    private static void AppendHeaderOnce(StringBuilder builder, HashSet<string> writtenHeaders, string name, string? value)
    {
        if (string.IsNullOrEmpty(value) || writtenHeaders.Contains(name))
        {
            return;
        }

        builder.Append(name).Append(": ").Append(value).Append('\n');
        writtenHeaders.Add(name);
    }

    private sealed class ParseState
    {
        public string? Method { get; set; }

        public string? Url { get; set; }

        public string? UserAgent { get; set; }

        public string? Referer { get; set; }

        public string? Cookie { get; set; }

        public string? UserCredentials { get; set; }

        public string? Range { get; set; }

        public bool GetMode { get; set; }

        public bool HeadMode { get; set; }

        public bool JsonMode { get; set; }

        public List<(string Name, string Value)> Headers { get; } = new();

        public List<string> DataParts { get; } = new();

        public List<string> Positionals { get; } = new();
    }
}
