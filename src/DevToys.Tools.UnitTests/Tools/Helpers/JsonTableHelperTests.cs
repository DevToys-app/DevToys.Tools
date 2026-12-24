using DevToys.Tools.Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class JsonTableHelperTests
{
    [Theory]
    [InlineData("{\"a\":{\"b\":{\"c\":1}}}", "{\"a_b_c\":1}")]
    [InlineData("{\"a\":{\"b\":{\"c\":[]}}}", "{}")]
    [InlineData("{\"a\":{\"b\":1,\"c\":{\"d\":2},\"e\":[3,4]},\"f\":[5,6]}", "{\"a_b\":1,\"a_c_d\":2}")]
    public void Flatten(string inputJson, string expectedJson)
    {
        var obj = JsonConvert.DeserializeObject(inputJson) as JObject;
        JObject flattened = JsonTableHelper.FlattenJsonObject(obj);
        string serialized = JsonConvert.SerializeObject(flattened);
        serialized.Should().Be(expectedJson);
    }

    [Fact]
    public void ConvertFromJson_Csv_QuotesFieldsContainingComma()
    {
        const string input = "[{\"name\":\"Doe, John\",\"age\":30}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.CSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Text.Should().Be($"name,age{Environment.NewLine}\"Doe, John\",30{Environment.NewLine}");
    }

    [Fact]
    public void ConvertFromJson_Csv_DoublesEmbeddedQuotesAndQuotesLineBreaks()
    {
        const string input = "[{\"quote\":\"say \\\"hi\\\"\",\"text\":\"line1\\nline2\"}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.CSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Text.Should().Be($"quote,text{Environment.NewLine}\"say \"\"hi\"\"\",\"line1{Environment.NewLine}line2\"{Environment.NewLine}");
    }

    [Fact]
    public void ConvertFromJson_Csv_EscapesCommaInPropertyName()
    {
        const string input = "[{\"a,b\":1}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.CSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Text.Should().Be($"\"a,b\"{Environment.NewLine}1{Environment.NewLine}");
    }

    [Fact]
    public void ConvertFromJson_Tsv_QuotesFieldsContainingTab()
    {
        const string input = "[{\"a\":\"x\\ty\",\"b\":\"plain\"}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.TSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Text.Should().Be($"a\tb{Environment.NewLine}\"x\ty\"\tplain{Environment.NewLine}");
    }

    [Fact]
    public void ConvertFromJson_Fsv_OnlyQuotesFieldsContainingSeparator()
    {
        const string input = "[{\"a\":\"x;y\",\"b\":\"1,2\"}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.FSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Text.Should().Be($"a;b{Environment.NewLine}\"x;y\";1,2{Environment.NewLine}");
    }

    [Fact]
    public void ConvertFromJson_KeepsRawValuesInDataGrid()
    {
        const string input = "[{\"name\":\"Doe, John\"}]";

        JsonTableHelper.ConvertResult result = JsonTableHelper.ConvertFromJson(input, JsonTableHelper.CopyFormat.CSV, CancellationToken.None);

        result.Error.Should().Be(JsonTableHelper.ConvertResultError.None);
        result.Data.Should().NotBeNull();
        result.Data!.Rows[0][0].Should().Be("Doe, John");
    }
}
