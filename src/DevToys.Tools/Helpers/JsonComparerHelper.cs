using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DevToys.Tools.Helpers;

internal static class JsonComparerHelper
{
    internal enum JsonComparerError
    {
        None,
        InvalidOriginalJson,
        InvalidModifiedJson
    }

    private enum JsonDifferenceKind
    {
        Added,
        Removed,
        Changed
    }

    private readonly record struct JsonDifference(
        JsonDifferenceKind Kind,
        string Path,
        JToken? OriginalValue,
        JToken? ModifiedValue);

    internal static bool TryCompare(
        string? originalJson,
        string? modifiedJson,
        out string result,
        out JsonComparerError error,
        out string errorMessage)
    {
        result = string.Empty;
        error = JsonComparerError.None;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(originalJson) || string.IsNullOrWhiteSpace(modifiedJson))
        {
            return true;
        }

        JToken originalToken;
        try
        {
            originalToken = ParseJson(originalJson);
        }
        catch (JsonException ex)
        {
            error = JsonComparerError.InvalidOriginalJson;
            errorMessage = ex.Message;
            return false;
        }

        JToken modifiedToken;
        try
        {
            modifiedToken = ParseJson(modifiedJson);
        }
        catch (JsonException ex)
        {
            error = JsonComparerError.InvalidModifiedJson;
            errorMessage = ex.Message;
            return false;
        }

        var differences = new List<JsonDifference>();
        CompareTokens(originalToken, modifiedToken, string.Empty, differences);

        if (differences.Count == 0)
        {
            result = "No differences found.";
            return true;
        }

        int addedCount = 0;
        int removedCount = 0;
        int changedCount = 0;
        foreach (JsonDifference difference in differences)
        {
            switch (difference.Kind)
            {
                case JsonDifferenceKind.Added:
                    addedCount++;
                    break;
                case JsonDifferenceKind.Removed:
                    removedCount++;
                    break;
                case JsonDifferenceKind.Changed:
                    changedCount++;
                    break;
            }
        }

        var builder = new StringBuilder();
        builder.Append(
            string.Format(
                CultureInfo.InvariantCulture,
                "Differences: {0} added, {1} removed, {2} changed.",
                addedCount,
                removedCount,
                changedCount));

        foreach (JsonDifference difference in differences)
        {
            builder.Append(Environment.NewLine);
            switch (difference.Kind)
            {
                case JsonDifferenceKind.Added:
                    builder.Append("+ ")
                        .Append(difference.Path)
                        .Append(": ")
                        .Append(FormatValue(difference.ModifiedValue!));
                    break;

                case JsonDifferenceKind.Removed:
                    builder.Append("- ")
                        .Append(difference.Path)
                        .Append(": ")
                        .Append(FormatValue(difference.OriginalValue!));
                    break;

                case JsonDifferenceKind.Changed:
                    builder.Append("~ ")
                        .Append(difference.Path)
                        .Append(": ")
                        .Append(FormatValue(difference.OriginalValue!))
                        .Append(" -> ")
                        .Append(FormatValue(difference.ModifiedValue!));
                    break;
            }
        }

        result = builder.ToString();
        return true;
    }

    private static JToken ParseJson(string json)
    {
        using var stringReader = new StringReader(json);
        using var reader = new JsonTextReader(stringReader)
        {
            DateParseHandling = DateParseHandling.None
        };

        while (reader.Read())
        {
            if (reader.TokenType == JsonToken.Comment)
            {
                continue;
            }

            var token = JToken.ReadFrom(reader);
            while (reader.Read())
            {
                if (reader.TokenType != JsonToken.Comment)
                {
                    throw new JsonReaderException("Additional text encountered after finished reading JSON content.");
                }
            }

            return token;
        }

        throw new JsonReaderException("No JSON content found.");
    }

    private static void CompareTokens(
        JToken original,
        JToken modified,
        string path,
        List<JsonDifference> differences)
    {
        if (IsNumber(original) && IsNumber(modified))
        {
            if (!AreNumbersEqual(original, modified))
            {
                AddDifference(differences, JsonDifferenceKind.Changed, path, original, modified);
            }

            return;
        }

        if (original.Type != modified.Type)
        {
            AddDifference(differences, JsonDifferenceKind.Changed, path, original, modified);
            return;
        }

        switch (original.Type)
        {
            case JTokenType.Object:
                CompareObjects((JObject)original, (JObject)modified, path, differences);
                break;

            case JTokenType.Array:
                CompareArrays((JArray)original, (JArray)modified, path, differences);
                break;

            default:
                if (!JToken.DeepEquals(original, modified))
                {
                    AddDifference(differences, JsonDifferenceKind.Changed, path, original, modified);
                }

                break;
        }
    }

    private static void CompareObjects(
        JObject original,
        JObject modified,
        string path,
        List<JsonDifference> differences)
    {
        foreach (JProperty originalProperty in original.Properties())
        {
            string childPath = AppendProperty(path, originalProperty.Name);
            JProperty? modifiedProperty = modified.Property(originalProperty.Name, StringComparison.Ordinal);
            if (modifiedProperty is null)
            {
                AddDifference(differences, JsonDifferenceKind.Removed, childPath, originalProperty.Value, null);
            }
            else
            {
                CompareTokens(originalProperty.Value, modifiedProperty.Value, childPath, differences);
            }
        }

        foreach (JProperty modifiedProperty in modified.Properties())
        {
            if (original.Property(modifiedProperty.Name, StringComparison.Ordinal) is null)
            {
                AddDifference(
                    differences,
                    JsonDifferenceKind.Added,
                    AppendProperty(path, modifiedProperty.Name),
                    null,
                    modifiedProperty.Value);
            }
        }
    }

    private static void CompareArrays(
        JArray original,
        JArray modified,
        string path,
        List<JsonDifference> differences)
    {
        int commonLength = Math.Min(original.Count, modified.Count);
        for (int i = 0; i < commonLength; i++)
        {
            CompareTokens(original[i], modified[i], AppendIndex(path, i), differences);
        }

        for (int i = commonLength; i < original.Count; i++)
        {
            AddDifference(differences, JsonDifferenceKind.Removed, AppendIndex(path, i), original[i], null);
        }

        for (int i = commonLength; i < modified.Count; i++)
        {
            AddDifference(differences, JsonDifferenceKind.Added, AppendIndex(path, i), null, modified[i]);
        }
    }

    private static void AddDifference(
        List<JsonDifference> differences,
        JsonDifferenceKind kind,
        string path,
        JToken? originalValue,
        JToken? modifiedValue)
    {
        differences.Add(new JsonDifference(kind, path.Length == 0 ? "/" : path, originalValue, modifiedValue));
    }

    private static string AppendProperty(string path, string propertyName)
    {
        string escapedPropertyName = propertyName
            .Replace("~", "~0", StringComparison.Ordinal)
            .Replace("/", "~1", StringComparison.Ordinal);
        return path + "/" + escapedPropertyName;
    }

    private static string AppendIndex(string path, int index)
        => path + "/" + index.ToString(CultureInfo.InvariantCulture);

    private static bool IsNumber(JToken token)
        => token.Type is JTokenType.Integer or JTokenType.Float;

    private static bool AreNumbersEqual(JToken original, JToken modified)
    {
        if (TryGetDecimal(original, out decimal originalValue)
            && TryGetDecimal(modified, out decimal modifiedValue))
        {
            return originalValue == modifiedValue;
        }

        return JToken.DeepEquals(original, modified);
    }

    private static bool TryGetDecimal(JToken token, out decimal value)
    {
        if (token.Type == JTokenType.Integer)
        {
            try
            {
                value = Convert.ToDecimal(((JValue)token).Value, CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
            {
                value = 0;
                return false;
            }
        }

        if (token.Type == JTokenType.Float)
        {
            return decimal.TryParse(
                token.ToString(Formatting.None),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        value = 0;
        return false;
    }

    private static string FormatValue(JToken token)
        => token.ToString(Formatting.None);
}
