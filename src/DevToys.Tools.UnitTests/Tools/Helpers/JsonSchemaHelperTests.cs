using System.Text.Json;
using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class JsonSchemaHelperTests
{
    private const string Dialect = "https://json-schema.org/draft/2020-12/schema";

    [Fact]
    public void GeneratesSchemaForObjectWithPrimitiveValues()
    {
        JsonSchemaError error = JsonSchemaHelper.TryGenerate(
            "{\"name\":\"DevToys\",\"stars\":12345,\"rating\":4.5,\"active\":true,\"homepage\":null}",
            out string schema,
            out int line,
            out int position);

        error.Should().Be(JsonSchemaError.None);
        line.Should().Be(0);
        position.Should().Be(0);
        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\",\n"
            + "  \"properties\": {\n"
            + "    \"name\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"stars\": {\n"
            + "      \"type\": \"integer\"\n"
            + "    },\n"
            + "    \"rating\": {\n"
            + "      \"type\": \"number\"\n"
            + "    },\n"
            + "    \"active\": {\n"
            + "      \"type\": \"boolean\"\n"
            + "    },\n"
            + "    \"homepage\": {\n"
            + "      \"type\": \"null\"\n"
            + "    }\n"
            + "  },\n"
            + "  \"required\": [\n"
            + "    \"name\",\n"
            + "    \"stars\",\n"
            + "    \"rating\",\n"
            + "    \"active\",\n"
            + "    \"homepage\"\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForNestedObjects()
    {
        JsonSchemaHelper.TryGenerate(
            "{\"user\":{\"id\":1,\"profile\":{\"bio\":\"hi\"}}}",
            out string schema,
            out _,
            out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\",\n"
            + "  \"properties\": {\n"
            + "    \"user\": {\n"
            + "      \"type\": \"object\",\n"
            + "      \"properties\": {\n"
            + "        \"id\": {\n"
            + "          \"type\": \"integer\"\n"
            + "        },\n"
            + "        \"profile\": {\n"
            + "          \"type\": \"object\",\n"
            + "          \"properties\": {\n"
            + "            \"bio\": {\n"
            + "              \"type\": \"string\"\n"
            + "            }\n"
            + "          },\n"
            + "          \"required\": [\n"
            + "            \"bio\"\n"
            + "          ]\n"
            + "        }\n"
            + "      },\n"
            + "      \"required\": [\n"
            + "        \"id\",\n"
            + "        \"profile\"\n"
            + "      ]\n"
            + "    }\n"
            + "  },\n"
            + "  \"required\": [\n"
            + "    \"user\"\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForArrayOfStrings()
    {
        JsonSchemaHelper.TryGenerate("[\"a\",\"b\"]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": \"string\"\n"
            + "  }\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForArrayOfObjectsWithMergedProperties()
    {
        JsonSchemaHelper.TryGenerate(
            "[{\"id\":1,\"name\":\"a\"},{\"id\":2,\"email\":\"b\"}]",
            out string schema,
            out _,
            out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": \"object\",\n"
            + "    \"properties\": {\n"
            + "      \"id\": {\n"
            + "        \"type\": \"integer\"\n"
            + "      },\n"
            + "      \"name\": {\n"
            + "        \"type\": \"string\"\n"
            + "      },\n"
            + "      \"email\": {\n"
            + "        \"type\": \"string\"\n"
            + "      }\n"
            + "    },\n"
            + "    \"required\": [\n"
            + "      \"id\"\n"
            + "    ]\n"
            + "  }\n"
            + "}");
    }

    [Fact]
    public void RequiredKeepsOrderOfFirstObject()
    {
        JsonSchemaHelper.TryGenerate(
            "[{\"a\":1,\"b\":2,\"c\":3},{\"c\":4,\"b\":5}]",
            out string schema,
            out _,
            out _);

        schema.Should().Contain(
            "    \"required\": [\n"
            + "      \"b\",\n"
            + "      \"c\"\n"
            + "    ]");
    }

    [Fact]
    public void OmitsRequiredWhenNoPropertyIsShared()
    {
        JsonSchemaHelper.TryGenerate("[{\"a\":1},{\"b\":2}]", out string schema, out _, out _);

        schema.Should().NotContain("\"required\"");
        schema.Should().Contain("\"a\": {\n        \"type\": \"integer\"\n      }");
        schema.Should().Contain("\"b\": {\n        \"type\": \"integer\"\n      }");
    }

    [Fact]
    public void MergesNullAndStringIntoTypeArray()
    {
        JsonSchemaHelper.TryGenerate(
            "[{\"id\":1,\"note\":null},{\"id\":2,\"note\":\"hi\"}]",
            out string schema,
            out _,
            out _);

        schema.Should().Contain(
            "      \"note\": {\n"
            + "        \"type\": [\n"
            + "          \"string\",\n"
            + "          \"null\"\n"
            + "        ]\n"
            + "      }");
    }

    [Fact]
    public void MergesIntegerAndNumberIntoNumber()
    {
        JsonSchemaHelper.TryGenerate("[1,2.5]", out string schema, out _, out _);

        schema.Should().Contain("\"type\": \"number\"");
        schema.Should().NotContain("integer");
    }

    [Fact]
    public void KeepsIntegerForIntegerArray()
    {
        JsonSchemaHelper.TryGenerate("[1,2,3]", out string schema, out _, out _);

        schema.Should().Contain("\"type\": \"integer\"");
        schema.Should().NotContain("number");
    }

    [Fact]
    public void MergesMixedPrimitiveTypesIntoTypeArray()
    {
        JsonSchemaHelper.TryGenerate("[1,\"a\",true,null]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": [\n"
            + "      \"string\",\n"
            + "      \"integer\",\n"
            + "      \"boolean\",\n"
            + "      \"null\"\n"
            + "    ]\n"
            + "  }\n"
            + "}");
    }

    [Fact]
    public void MergesObjectAndNull()
    {
        JsonSchemaHelper.TryGenerate("[{\"a\":1},null]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": [\n"
            + "      \"object\",\n"
            + "      \"null\"\n"
            + "    ],\n"
            + "    \"properties\": {\n"
            + "      \"a\": {\n"
            + "        \"type\": \"integer\"\n"
            + "      }\n"
            + "    },\n"
            + "    \"required\": [\n"
            + "      \"a\"\n"
            + "    ]\n"
            + "  }\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForEmptyObject()
    {
        JsonSchemaHelper.TryGenerate("{}", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\"\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForEmptyArray()
    {
        JsonSchemaHelper.TryGenerate("[]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {}\n"
            + "}");
    }

    [Fact]
    public void MergesEmptyArrayWithNonEmptyArray()
    {
        JsonSchemaHelper.TryGenerate("[[],[1]]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": \"array\",\n"
            + "    \"items\": {\n"
            + "      \"type\": \"integer\"\n"
            + "    }\n"
            + "  }\n"
            + "}");
    }

    [Fact]
    public void GeneratesSchemaForNestedArrays()
    {
        JsonSchemaHelper.TryGenerate("[[1,2],[3.5]]", out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"array\",\n"
            + "  \"items\": {\n"
            + "    \"type\": \"array\",\n"
            + "    \"items\": {\n"
            + "      \"type\": \"number\"\n"
            + "    }\n"
            + "  }\n"
            + "}");
    }

    [Theory]
    [InlineData("\"hello\"", "string")]
    [InlineData("42", "integer")]
    [InlineData("-3", "integer")]
    [InlineData("0", "integer")]
    [InlineData("4.5", "number")]
    [InlineData("1e3", "number")]
    [InlineData("true", "boolean")]
    [InlineData("false", "boolean")]
    [InlineData("null", "null")]
    public void GeneratesSchemaForRootPrimitive(string input, string expectedType)
    {
        JsonSchemaHelper.TryGenerate(input, out string schema, out _, out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"" + expectedType + "\"\n"
            + "}");
    }

    [Fact]
    public void HandlesLargeIntegerWithoutFraction()
    {
        JsonSchemaHelper.TryGenerate("{\"big\":99999999999999999999,\"exp\":1e3}", out string schema, out _, out _);

        schema.Should().Contain("\"big\": {\n      \"type\": \"integer\"\n    }");
        schema.Should().Contain("\"exp\": {\n      \"type\": \"number\"\n    }");
    }

    [Fact]
    public void EscapesPropertyNamesAndKeepsUnicodeReadable()
    {
        JsonSchemaHelper.TryGenerate(
            "{\"a\\\"b\":\"x\",\"c\\\\d\":\"y\",\"caf\u00e9\":\"z\",\"\u4e2d\u6587\":\"w\",\"<tag>\":\"v\"}",
            out string schema,
            out _,
            out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\",\n"
            + "  \"properties\": {\n"
            + "    \"a\\\"b\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"c\\\\d\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"caf\u00e9\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"\u4e2d\u6587\": {\n"
            + "      \"type\": \"string\"\n"
            + "    },\n"
            + "    \"<tag>\": {\n"
            + "      \"type\": \"string\"\n"
            + "    }\n"
            + "  },\n"
            + "  \"required\": [\n"
            + "    \"a\\\"b\",\n"
            + "    \"c\\\\d\",\n"
            + "    \"caf\u00e9\",\n"
            + "    \"\u4e2d\u6587\",\n"
            + "    \"<tag>\"\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void MergesDuplicateKeysInSameObject()
    {
        JsonSchemaHelper.TryGenerate("{\"a\":1,\"a\":\"x\"}", out string schema, out _, out _);

        schema.Should().Contain(
            "    \"a\": {\n"
            + "      \"type\": [\n"
            + "        \"string\",\n"
            + "        \"integer\"\n"
            + "      ]\n"
            + "    }");
        schema.Should().Contain("  \"required\": [\n    \"a\"\n  ]");
    }

    [Fact]
    public void GeneratesSchemaForArrayOfNestedObjects()
    {
        JsonSchemaHelper.TryGenerate(
            "{\"items\":[{\"sku\":\"A\",\"qty\":1},{\"sku\":\"B\",\"qty\":2,\"tags\":[\"x\"]}]}",
            out string schema,
            out _,
            out _);

        schema.Should().Be(
            "{\n"
            + "  \"$schema\": \"" + Dialect + "\",\n"
            + "  \"type\": \"object\",\n"
            + "  \"properties\": {\n"
            + "    \"items\": {\n"
            + "      \"type\": \"array\",\n"
            + "      \"items\": {\n"
            + "        \"type\": \"object\",\n"
            + "        \"properties\": {\n"
            + "          \"sku\": {\n"
            + "            \"type\": \"string\"\n"
            + "          },\n"
            + "          \"qty\": {\n"
            + "            \"type\": \"integer\"\n"
            + "          },\n"
            + "          \"tags\": {\n"
            + "            \"type\": \"array\",\n"
            + "            \"items\": {\n"
            + "              \"type\": \"string\"\n"
            + "            }\n"
            + "          }\n"
            + "        },\n"
            + "        \"required\": [\n"
            + "          \"sku\",\n"
            + "          \"qty\"\n"
            + "        ]\n"
            + "      }\n"
            + "    }\n"
            + "  },\n"
            + "  \"required\": [\n"
            + "    \"items\"\n"
            + "  ]\n"
            + "}");
    }

    [Fact]
    public void IgnoresSurroundingWhitespace()
    {
        JsonSchemaHelper.TryGenerate("  \n {\"a\": 1} \n ", out string schema, out _, out _);

        schema.Should().Contain("\"a\": {\n      \"type\": \"integer\"\n    }");
    }

    [Fact]
    public void OutputIsValidJson()
    {
        JsonSchemaHelper.TryGenerate("{\"a\":[1,\"x\"]}", out string schema, out _, out _);

        using var document = JsonDocument.Parse(schema);
        document.RootElement.GetProperty("$schema").GetString().Should().Be(Dialect);
        document.RootElement.GetProperty("type").GetString().Should().Be("object");
        document.RootElement.TryGetProperty("properties", out _).Should().BeTrue();
    }

    [Fact]
    public void EmptyInputReturnsEmptyInputError()
    {
        foreach (string input in new[] { null, string.Empty, "   ", "\n\t " })
        {
            JsonSchemaError error = JsonSchemaHelper.TryGenerate(input, out string schema, out int line, out int position);

            error.Should().Be(JsonSchemaError.EmptyInput);
            schema.Should().BeEmpty();
            line.Should().Be(0);
            position.Should().Be(0);
        }
    }

    [Fact]
    public void InvalidJsonReturnsErrorPosition()
    {
        JsonSchemaError error = JsonSchemaHelper.TryGenerate(
            "{\n  \"a\": 1,\n  \"b\":\n}",
            out string schema,
            out int line,
            out int position);

        error.Should().Be(JsonSchemaError.InvalidJson);
        schema.Should().BeEmpty();
        line.Should().Be(4);
        position.Should().BeGreaterThan(0);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"a\":}")]
    [InlineData("{\"a\":1,}")]
    [InlineData("{'a':1}")]
    [InlineData("{\"a\":1} {}")]
    [InlineData("not json")]
    public void RejectsMalformedJson(string input)
    {
        JsonSchemaError error = JsonSchemaHelper.TryGenerate(input, out string schema, out int line, out int position);

        error.Should().Be(JsonSchemaError.InvalidJson);
        schema.Should().BeEmpty();
        line.Should().BeGreaterThan(0);
        position.Should().BeGreaterThan(0);
    }
}
