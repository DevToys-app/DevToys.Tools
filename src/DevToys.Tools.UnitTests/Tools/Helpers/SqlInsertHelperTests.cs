using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class SqlInsertHelperTests
{
    private static SqlInsertError Generate(
        string tableName,
        string columns,
        string input,
        out string sql,
        SqlInsertMode mode = SqlInsertMode.SingleStatement,
        SqlInsertDelimiter delimiter = SqlInsertDelimiter.Auto,
        int maxRows = SqlInsertHelper.DefaultMaxRowsPerStatement)
    {
        return SqlInsertHelper.TryGenerate(
            new SqlInsertOptions
            {
                Delimiter = delimiter,
                Mode = mode,
                TableName = tableName,
                Columns = columns,
                Input = input,
                MaxRowsPerStatement = maxRows
            },
            out sql);
    }

    [Fact]
    public void SingleRowProducesInsertStatement()
    {
        SqlInsertError error = Generate("users", null, "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO users VALUES\n('1', 'Alice');");
    }

    [Fact]
    public void MultipleRowsWithColumnsProduceMultiRowInsert()
    {
        SqlInsertError error = Generate("users", "id, name", "1,Alice\n2,Bob", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO users (id, name) VALUES\n('1', 'Alice'),\n('2', 'Bob');");
    }

    [Fact]
    public void OnePerRowModeProducesOneStatementPerRow()
    {
        SqlInsertError error = Generate("users", "id, name", "1,Alice\n2,Bob", out string sql, mode: SqlInsertMode.OnePerRow);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO users (id, name) VALUES ('1', 'Alice');\nINSERT INTO users (id, name) VALUES ('2', 'Bob');");
    }

    [Fact]
    public void QuotedValueKeepsDelimiterAndDoubledQuotes()
    {
        SqlInsertError error = Generate("people", null, "1,\"Smith, John\",\"He said \"\"hi\"\"\"", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Smith, John', 'He said \"hi\"');");
    }

    [Fact]
    public void QuotedValueCanContainNewLine()
    {
        SqlInsertError error = Generate("notes", null, "1,\"line1\nline2\"", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO notes VALUES\n('1', 'line1\nline2');");
    }

    [Fact]
    public void SingleQuoteInValueIsDoubled()
    {
        SqlInsertError error = Generate("people", null, "1,O'Brien", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'O''Brien');");
    }

    [Fact]
    public void EmptyUnquotedValueBecomesNull()
    {
        SqlInsertError error = Generate("people", null, "1,,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', NULL, 'Alice');");
    }

    [Fact]
    public void QuotedEmptyValueBecomesEmptyString()
    {
        SqlInsertError error = Generate("people", null, "1,\"\",Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', '', 'Alice');");
    }

    [Fact]
    public void UnquotedValuesAreTrimmed()
    {
        SqlInsertError error = Generate("people", null, " 1 ,  Alice  ", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice');");
    }

    [Fact]
    public void QuotedValuesKeepWhitespace()
    {
        SqlInsertError error = Generate("people", null, "1,\" b \"", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', ' b ');");
    }

    [Fact]
    public void TabDelimiterWithExplicitSetting()
    {
        SqlInsertError error = Generate("people", "id, name, note", "1\tAlice\t\n2\tBob\tx", out string sql, delimiter: SqlInsertDelimiter.Tab);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people (id, name, note) VALUES\n('1', 'Alice', NULL),\n('2', 'Bob', 'x');");
    }

    [Fact]
    public void TabDelimiterIsAutoDetected()
    {
        SqlInsertError error = Generate("people", null, "1\tAlice\n2\tBob", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice'),\n('2', 'Bob');");
    }

    [Fact]
    public void CommaInsideQuotedValueIsIgnoredWhenDetectingDelimiter()
    {
        SqlInsertError error = Generate("people", null, "1\t\"a,b\"\n2\tc", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'a,b'),\n('2', 'c');");
    }

    [Fact]
    public void CrlfLineEndingsAreSupported()
    {
        SqlInsertError error = Generate("people", null, "1,Alice\r\n2,Bob\r\n", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice'),\n('2', 'Bob');");
    }

    [Fact]
    public void BlankLinesAreSkipped()
    {
        SqlInsertError error = Generate("people", null, "1,Alice\n\n2,Bob\n   \n", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice'),\n('2', 'Bob');");
    }

    [Fact]
    public void ColumnNamesAreTrimmed()
    {
        SqlInsertError error = Generate("people", " id , name ", "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people (id, name) VALUES\n('1', 'Alice');");
    }

    [Fact]
    public void TableNameIsTrimmed()
    {
        SqlInsertError error = Generate("  people  ", null, "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice');");
    }

    [Fact]
    public void WhitespaceColumnsAreIgnored()
    {
        SqlInsertError error = Generate("people", "   ", "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO people VALUES\n('1', 'Alice');");
    }

    [Fact]
    public void NullTableNameReturnsError()
    {
        SqlInsertError error = Generate(null, null, "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.MissingTableName);
        sql.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankTableNameReturnsError(string tableName)
    {
        SqlInsertError error = Generate(tableName, null, "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.MissingTableName);
        sql.Should().BeEmpty();
    }

    [Fact]
    public void NullInputReturnsError()
    {
        SqlInsertError error = Generate("people", null, null, out string sql);

        error.Should().Be(SqlInsertError.MissingInput);
        sql.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\n")]
    public void BlankInputReturnsError(string input)
    {
        SqlInsertError error = Generate("people", null, input, out string sql);

        error.Should().Be(SqlInsertError.MissingInput);
        sql.Should().BeEmpty();
    }

    [Fact]
    public void InconsistentColumnCountReturnsError()
    {
        SqlInsertError error = Generate("people", null, "1,Alice\n2", out string sql);

        error.Should().Be(SqlInsertError.InconsistentColumnCount);
        sql.Should().BeEmpty();
    }

    [Fact]
    public void ColumnCountMismatchReturnsError()
    {
        SqlInsertError error = Generate("people", "id", "1,Alice", out string sql);

        error.Should().Be(SqlInsertError.ColumnCountMismatch);
        sql.Should().BeEmpty();
    }

    [Theory]
    [InlineData("id,,name")]
    [InlineData("id,name,")]
    [InlineData(",")]
    public void EmptyColumnNameReturnsError(string columns)
    {
        SqlInsertError error = Generate("people", columns, "1,Alice,3", out string sql);

        error.Should().Be(SqlInsertError.EmptyColumnName);
        sql.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidMaxRowsReturnsError(int maxRows)
    {
        SqlInsertError error = Generate("people", null, "1,Alice", out string sql, maxRows: maxRows);

        error.Should().Be(SqlInsertError.InvalidMaxRows);
        sql.Should().BeEmpty();
    }

    [Fact]
    public void RowsAreSplitIntoChunks()
    {
        SqlInsertError error = Generate("t", null, "1\n2\n3\n4\n5", out string sql, maxRows: 2);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be(
            "INSERT INTO t VALUES\n('1'),\n('2');\n"
            + "INSERT INTO t VALUES\n('3'),\n('4');\n"
            + "INSERT INTO t VALUES\n('5');");
    }

    [Fact]
    public void DefaultChunkSizeIsOneThousandRows()
    {
        var input = new System.Text.StringBuilder();
        for (int i = 1; i <= 1001; i++)
        {
            if (i > 1)
            {
                input.Append('\n');
            }

            input.Append(i);
        }

        SqlInsertError error = Generate("t", null, input.ToString(), out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Split("INSERT INTO t VALUES").Length.Should().Be(3);
        sql.Should().Contain("('999'),\n('1000');");
        sql.Should().Contain("INSERT INTO t VALUES\n('1001');");
    }

    [Fact]
    public void SemicolonInsideValueIsPreserved()
    {
        SqlInsertError error = Generate("cfg", null, "1,\"a;b\"", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO cfg VALUES\n('1', 'a;b');");
    }

    [Fact]
    public void HeaderRowIsTreatedAsData()
    {
        SqlInsertError error = Generate("users", null, "id,name\n1,Alice", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO users VALUES\n('id', 'name'),\n('1', 'Alice');");
    }

    [Fact]
    public void SingleColumnCsvIsSupported()
    {
        SqlInsertError error = Generate("tags", "name", "red\nblue", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO tags (name) VALUES\n('red'),\n('blue');");
    }

    [Fact]
    public void NumericLookingValuesAreQuotedAsStrings()
    {
        SqlInsertError error = Generate("t", null, "42", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO t VALUES\n('42');");
    }

    [Fact]
    public void AutoDelimiterTiePrefersComma()
    {
        SqlInsertError error = Generate("t", null, "1,2", out string sql);

        error.Should().Be(SqlInsertError.None);
        sql.Should().Be("INSERT INTO t VALUES\n('1', '2');");
    }
}
