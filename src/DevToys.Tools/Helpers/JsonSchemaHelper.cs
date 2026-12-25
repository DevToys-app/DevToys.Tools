using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DevToys.Tools.Helpers;

internal enum JsonSchemaError
{
    None,
    EmptyInput,
    InvalidJson
}

/// <summary>
/// Infers a JSON Schema (draft 2020-12) from a JSON sample.
/// </summary>
internal static class JsonSchemaHelper
{
    private const string SchemaDialect = "https://json-schema.org/draft/2020-12/schema";

    private static readonly JsonSerializerOptions StringSerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false
    };

    [Flags]
    private enum SchemaType
    {
        None = 0,
        Object = 1,
        Array = 2,
        String = 4,
        Integer = 8,
        Number = 16,
        Boolean = 32,
        Null = 64
    }

    private sealed class SchemaNode
    {
        public SchemaType Types;

        public List<string> PropertyOrder { get; } = new();

        public Dictionary<string, SchemaNode> Properties { get; } = new(StringComparer.Ordinal);

        public List<string> Required { get; set; } = new();

        public SchemaNode? Items { get; set; }
    }

    /// <summary>
    /// Tries to generate a JSON Schema from the given JSON sample.
    /// </summary>
    /// <param name="input">The JSON sample.</param>
    /// <param name="schema">The generated JSON Schema when the method succeeds.</param>
    /// <param name="errorLine">The 1-based line of the first JSON syntax error, when the input is invalid.</param>
    /// <param name="errorPosition">The 1-based position within the line of the first JSON syntax error, when the input is invalid.</param>
    /// <returns>The result of the generation.</returns>
    internal static JsonSchemaError TryGenerate(string? input, out string schema, out int errorLine, out int errorPosition)
    {
        schema = string.Empty;
        errorLine = 0;
        errorPosition = 0;

        if (string.IsNullOrWhiteSpace(input))
        {
            return JsonSchemaError.EmptyInput;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(input);
        }
        catch (JsonException ex)
        {
            errorLine = (int)(ex.LineNumber ?? 0) + 1;
            errorPosition = (int)(ex.BytePositionInLine ?? 0) + 1;
            return JsonSchemaError.InvalidJson;
        }

        using (document)
        {
            SchemaNode root = Infer(document.RootElement);
            var builder = new StringBuilder();
            WriteNode(builder, root, 0, isRoot: true);
            schema = builder.ToString();
        }

        return JsonSchemaError.None;
    }

    private static SchemaNode Infer(JsonElement element)
    {
        var node = new SchemaNode();

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                node.Types = SchemaType.Object;
                var required = new List<string>();
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    SchemaNode propertySchema = Infer(property.Value);
                    if (node.Properties.TryGetValue(property.Name, out SchemaNode? existing))
                    {
                        node.Properties[property.Name] = Merge(existing, propertySchema);
                    }
                    else
                    {
                        node.PropertyOrder.Add(property.Name);
                        node.Properties[property.Name] = propertySchema;
                        required.Add(property.Name);
                    }
                }

                node.Required = required;
                break;

            case JsonValueKind.Array:
                node.Types = SchemaType.Array;
                SchemaNode? items = null;
                foreach (JsonElement item in element.EnumerateArray())
                {
                    SchemaNode itemSchema = Infer(item);
                    items = items is null ? itemSchema : Merge(items, itemSchema);
                }

                node.Items = items;
                break;

            case JsonValueKind.String:
                node.Types = SchemaType.String;
                break;

            case JsonValueKind.Number:
                string rawText = element.GetRawText();
                bool isInteger = rawText.IndexOf('.') < 0
                    && rawText.IndexOf('e') < 0
                    && rawText.IndexOf('E') < 0;
                node.Types = isInteger ? SchemaType.Integer : SchemaType.Number;
                break;

            case JsonValueKind.True:
            case JsonValueKind.False:
                node.Types = SchemaType.Boolean;
                break;

            case JsonValueKind.Null:
                node.Types = SchemaType.Null;
                break;
        }

        return node;
    }

    private static SchemaNode Merge(SchemaNode left, SchemaNode right)
    {
        var result = new SchemaNode
        {
            Types = left.Types | right.Types
        };

        // An integer is also a valid number, so a mix of both is just a number.
        if ((result.Types & SchemaType.Integer) != 0 && (result.Types & SchemaType.Number) != 0)
        {
            result.Types &= ~SchemaType.Integer;
        }

        if ((result.Types & SchemaType.Object) != 0)
        {
            foreach (string name in left.PropertyOrder)
            {
                result.PropertyOrder.Add(name);
                result.Properties[name] = left.Properties[name];
            }

            foreach (string name in right.PropertyOrder)
            {
                if (result.Properties.TryGetValue(name, out SchemaNode? existing))
                {
                    result.Properties[name] = Merge(existing, right.Properties[name]);
                }
                else
                {
                    result.PropertyOrder.Add(name);
                    result.Properties[name] = right.Properties[name];
                }
            }

            bool leftHasObject = (left.Types & SchemaType.Object) != 0;
            bool rightHasObject = (right.Types & SchemaType.Object) != 0;
            if (leftHasObject && rightHasObject)
            {
                // A property is required only if every object that was seen has it.
                result.Required = left.Required.Where(name => right.Required.Contains(name)).ToList();
            }
            else if (leftHasObject)
            {
                result.Required = left.Required.ToList();
            }
            else if (rightHasObject)
            {
                result.Required = right.Required.ToList();
            }
        }

        if ((result.Types & SchemaType.Array) != 0)
        {
            if (left.Items is not null && right.Items is not null)
            {
                result.Items = Merge(left.Items, right.Items);
            }
            else
            {
                result.Items = left.Items ?? right.Items;
            }
        }

        return result;
    }

    private static void WriteNode(StringBuilder builder, SchemaNode node, int indent, bool isRoot)
    {
        string pad = new(' ', indent * 2);
        string childPad = new(' ', (indent + 1) * 2);
        bool hasMember = false;

        void BeginMember(string name)
        {
            if (hasMember)
            {
                builder.Append(",\n");
            }

            hasMember = true;
            builder.Append(childPad);
            AppendString(builder, name);
            builder.Append(": ");
        }

        builder.Append("{\n");

        if (isRoot)
        {
            BeginMember("$schema");
            AppendString(builder, SchemaDialect);
        }

        BeginMember("type");
        WriteType(builder, node.Types, indent + 1);

        if ((node.Types & SchemaType.Object) != 0 && node.PropertyOrder.Count > 0)
        {
            BeginMember("properties");
            builder.Append("{\n");
            string propertyPad = new(' ', (indent + 2) * 2);
            for (int i = 0; i < node.PropertyOrder.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(",\n");
                }

                string name = node.PropertyOrder[i];
                builder.Append(propertyPad);
                AppendString(builder, name);
                builder.Append(": ");
                WriteNode(builder, node.Properties[name], indent + 2, isRoot: false);
            }

            builder.Append('\n').Append(childPad).Append('}');
        }

        if ((node.Types & SchemaType.Object) != 0 && node.Required.Count > 0)
        {
            BeginMember("required");
            builder.Append("[\n");
            string itemPad = new(' ', (indent + 2) * 2);
            for (int i = 0; i < node.Required.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(",\n");
                }

                builder.Append(itemPad);
                AppendString(builder, node.Required[i]);
            }

            builder.Append('\n').Append(childPad).Append(']');
        }

        if ((node.Types & SchemaType.Array) != 0)
        {
            BeginMember("items");
            if (node.Items is null)
            {
                builder.Append("{}");
            }
            else
            {
                WriteNode(builder, node.Items, indent + 1, isRoot: false);
            }
        }

        builder.Append('\n').Append(pad).Append('}');
    }

    private static void WriteType(StringBuilder builder, SchemaType types, int memberIndent)
    {
        var names = new List<string>();
        if ((types & SchemaType.Object) != 0)
        {
            names.Add("object");
        }

        if ((types & SchemaType.Array) != 0)
        {
            names.Add("array");
        }

        if ((types & SchemaType.String) != 0)
        {
            names.Add("string");
        }

        if ((types & SchemaType.Number) != 0)
        {
            names.Add("number");
        }
        else if ((types & SchemaType.Integer) != 0)
        {
            names.Add("integer");
        }

        if ((types & SchemaType.Boolean) != 0)
        {
            names.Add("boolean");
        }

        if ((types & SchemaType.Null) != 0)
        {
            names.Add("null");
        }

        if (names.Count == 1)
        {
            AppendString(builder, names[0]);
            return;
        }

        builder.Append("[\n");
        string itemPad = new(' ', (memberIndent + 1) * 2);
        for (int i = 0; i < names.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(",\n");
            }

            builder.Append(itemPad);
            AppendString(builder, names[i]);
        }

        builder.Append('\n').Append(new string(' ', memberIndent * 2)).Append(']');
    }

    private static void AppendString(StringBuilder builder, string value)
    {
        builder.Append(JsonSerializer.Serialize(value, StringSerializerOptions));
    }
}
