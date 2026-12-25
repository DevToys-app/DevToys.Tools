using System.Globalization;
using System.Text;

namespace DevToys.Tools.Helpers;

internal enum SqlInsertDelimiter
{
    Auto,
    Comma,
    Tab
}

internal enum SqlInsertMode
{
    SingleStatement,
    OnePerRow
}

internal enum SqlInsertError
{
    None,
    MissingTableName,
    MissingInput,
    InconsistentColumnCount,
    ColumnCountMismatch,
    EmptyColumnName,
    InvalidMaxRows
}

internal sealed class SqlInsertOptions
{
    public SqlInsertDelimiter Delimiter { get; init; }

    public SqlInsertMode Mode { get; init; }

    public string? TableName { get; init; }

    public string? Columns { get; init; }

    public string? Input { get; init; }

    public int MaxRowsPerStatement { get; init; } = SqlInsertHelper.DefaultMaxRowsPerStatement;
}

/// <summary>
/// Turns CSV / TSV data into SQL INSERT statements.
/// </summary>
internal static class SqlInsertHelper
{
    internal const int DefaultMaxRowsPerStatement = 1000;

    public static SqlInsertError TryGenerate(SqlInsertOptions options, out string sql)
    {
        sql = string.Empty;

        string tableName = (options.TableName ?? string.Empty).Trim();
        if (tableName.Length == 0)
        {
            return SqlInsertError.MissingTableName;
        }

        string input = options.Input ?? string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
            return SqlInsertError.MissingInput;
        }

        if (options.MaxRowsPerStatement <= 0)
        {
            return SqlInsertError.InvalidMaxRows;
        }

        List<string?[]> rows = ParseRows(input, options.Delimiter);
        if (rows.Count == 0)
        {
            return SqlInsertError.MissingInput;
        }

        int columnCount = rows[0].Length;
        if (columnCount == 0)
        {
            return SqlInsertError.MissingInput;
        }

        for (int i = 1; i < rows.Count; i++)
        {
            if (rows[i].Length != columnCount)
            {
                return SqlInsertError.InconsistentColumnCount;
            }
        }

        List<string> columns = ParseColumns(options.Columns, out bool hasColumns, out bool hasEmptyName);
        if (hasColumns)
        {
            if (hasEmptyName)
            {
                return SqlInsertError.EmptyColumnName;
            }

            if (columns.Count != columnCount)
            {
                return SqlInsertError.ColumnCountMismatch;
            }
        }

        string columnList = hasColumns
            ? " (" + string.Join(", ", columns) + ")"
            : string.Empty;

        var builder = new StringBuilder();
        if (options.Mode == SqlInsertMode.OnePerRow)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append('\n');
                }

                builder.Append("INSERT INTO ").Append(tableName).Append(columnList).Append(" VALUES (").Append(FormatRow(rows[i])).Append(");");
            }
        }
        else
        {
            int chunkSize = options.MaxRowsPerStatement;
            for (int start = 0; start < rows.Count; start += chunkSize)
            {
                if (start > 0)
                {
                    builder.Append('\n');
                }

                int end = Math.Min(start + chunkSize, rows.Count);
                builder.Append("INSERT INTO ").Append(tableName).Append(columnList).Append(" VALUES\n");
                for (int i = start; i < end; i++)
                {
                    if (i > start)
                    {
                        builder.Append(",\n");
                    }

                    builder.Append('(').Append(FormatRow(rows[i])).Append(')');
                }

                builder.Append(';');
            }
        }

        sql = builder.ToString();
        return SqlInsertError.None;
    }

    internal static List<string?[]> ParseRows(string input, SqlInsertDelimiter delimiter)
    {
        char separator = delimiter switch
        {
            SqlInsertDelimiter.Comma => ',',
            SqlInsertDelimiter.Tab => '\t',
            _ => DetectDelimiter(input)
        };

        var rows = new List<string?[]>();
        var fields = new List<string?>();
        var current = new StringBuilder();
        bool inQuotes = false;
        bool fieldQuoted = false;
        bool fieldWasQuoted = false;

        void EndField()
        {
            string value = current.ToString();
            if (fieldQuoted)
            {
                fields.Add(value);
            }
            else
            {
                string trimmed = value.Trim();
                fields.Add(trimmed.Length == 0 ? null : trimmed);
            }

            if (fieldQuoted)
            {
                fieldWasQuoted = true;
            }

            current.Clear();
            fieldQuoted = false;
        }

        void EndRow()
        {
            bool isBlankRow = fields.Count == 0 && !fieldQuoted && !fieldWasQuoted && string.IsNullOrWhiteSpace(current.ToString());
            if (!isBlankRow)
            {
                EndField();
                rows.Add(fields.ToArray());
            }

            fields.Clear();
            current.Clear();
            fieldQuoted = false;
            fieldWasQuoted = false;
        }

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < input.Length && input[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }

                continue;
            }

            if (c == '"' && current.Length == 0 && !fieldQuoted)
            {
                inQuotes = true;
                fieldQuoted = true;
            }
            else if (c == separator)
            {
                EndField();
            }
            else if (c == '\r' || c == '\n')
            {
                if (c == '\r' && i + 1 < input.Length && input[i + 1] == '\n')
                {
                    i++;
                }

                EndRow();
            }
            else
            {
                current.Append(c);
            }
        }

        if (current.Length > 0 || fieldQuoted || fieldWasQuoted || fields.Count > 0)
        {
            EndRow();
        }

        return rows;
    }

    private static char DetectDelimiter(string input)
    {
        int tabs = 0;
        int commas = 0;
        bool inQuotes = false;
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < input.Length && input[i + 1] == '"')
                {
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (!inQuotes)
            {
                if (c == '\t')
                {
                    tabs++;
                }
                else if (c == ',')
                {
                    commas++;
                }
                else if (c == '\n' || c == '\r')
                {
                    break;
                }
            }
        }

        return tabs > commas ? '\t' : ',';
    }

    private static List<string> ParseColumns(string? columns, out bool hasColumns, out bool hasEmptyName)
    {
        hasColumns = !string.IsNullOrWhiteSpace(columns);
        hasEmptyName = false;
        var result = new List<string>();
        if (!hasColumns)
        {
            return result;
        }

        foreach (string part in columns!.Split(','))
        {
            string name = part.Trim();
            if (name.Length == 0)
            {
                hasEmptyName = true;
            }

            result.Add(name);
        }

        return result;
    }

    private static string FormatRow(string?[] row)
    {
        var builder = new StringBuilder();
        for (int i = 0; i < row.Length; i++)
        {
            if (i > 0)
            {
                builder.Append(", ");
            }

            string? value = row[i];
            if (value is null)
            {
                builder.Append("NULL");
            }
            else
            {
                builder.Append('\'').Append(value.Replace("'", "''")).Append('\'');
            }
        }

        return builder.ToString();
    }
}
