using System.Text;

namespace DevToys.Tools.Helpers;

internal enum MarkdownTableError
{
    None,
    EmptyInput,
    NoTableFound
}

/// <summary>
/// Aligns and pads Markdown pipe tables so that every column has the same width.
/// </summary>
internal static class MarkdownTableFormatterHelper
{
    private enum ColumnAlignment
    {
        None,
        Left,
        Center,
        Right
    }

    public static MarkdownTableError TryFormat(string? input, out string output)
    {
        output = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            return MarkdownTableError.EmptyInput;
        }

        string lineEnding = input.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        string[] lines = input.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var result = new List<string>(lines.Length);
        bool foundTable = false;
        bool inCodeFence = false;
        int index = 0;

        while (index < lines.Length)
        {
            string line = lines[index];

            if (IsCodeFence(line))
            {
                inCodeFence = !inCodeFence;
                result.Add(line);
                index++;
                continue;
            }

            if (!inCodeFence
                && index + 1 < lines.Length
                && TryGetCells(line, out List<string> headerCells)
                && TryParseDelimiterRow(lines[index + 1], headerCells.Count, out List<ColumnAlignment> alignments))
            {
                var bodyRows = new List<List<string>>();
                int next = index + 2;
                while (next < lines.Length && TryGetCells(lines[next], out List<string> bodyCells))
                {
                    bodyRows.Add(bodyCells);
                    next++;
                }

                result.AddRange(FormatTable(headerCells, alignments, bodyRows));
                foundTable = true;
                index = next;
                continue;
            }

            result.Add(line);
            index++;
        }

        if (!foundTable)
        {
            return MarkdownTableError.NoTableFound;
        }

        output = string.Join(lineEnding, result);
        return MarkdownTableError.None;
    }

    private static bool IsCodeFence(string line)
    {
        string trimmed = line.TrimStart();
        return trimmed.StartsWith("```", StringComparison.Ordinal)
            || trimmed.StartsWith("~~~", StringComparison.Ordinal);
    }

    private static bool TryGetCells(string line, out List<string> cells)
    {
        cells = new List<string>();

        string trimmed = line.Trim();
        if (trimmed.Length == 0 || !ContainsUnescapedPipe(trimmed))
        {
            return false;
        }

        int start = trimmed[0] == '|' ? 1 : 0;
        int end = trimmed.Length;
        if (end > start && trimmed[end - 1] == '|' && !IsEscaped(trimmed, end - 1))
        {
            end--;
        }

        var current = new StringBuilder();
        for (int i = start; i < end; i++)
        {
            char c = trimmed[i];
            if (c == '\\' && i + 1 < end && (trimmed[i + 1] == '\\' || trimmed[i + 1] == '|'))
            {
                current.Append(c).Append(trimmed[i + 1]);
                i++;
                continue;
            }

            if (c == '|')
            {
                cells.Add(current.ToString().Trim());
                current.Clear();
                continue;
            }

            current.Append(c);
        }

        cells.Add(current.ToString().Trim());
        return true;
    }

    private static bool ContainsUnescapedPipe(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '\\' && i + 1 < text.Length && (text[i + 1] == '\\' || text[i + 1] == '|'))
            {
                i++;
                continue;
            }

            if (c == '|')
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsEscaped(string text, int index)
    {
        int backslashes = 0;
        for (int i = index - 1; i >= 0 && text[i] == '\\'; i--)
        {
            backslashes++;
        }

        return backslashes % 2 == 1;
    }

    private static bool TryParseDelimiterRow(string line, int expectedColumns, out List<ColumnAlignment> alignments)
    {
        alignments = new List<ColumnAlignment>();

        if (expectedColumns == 0
            || !TryGetCells(line, out List<string> cells)
            || cells.Count != expectedColumns)
        {
            return false;
        }

        foreach (string cell in cells)
        {
            if (cell.Length == 0 || cell.Contains('\\'))
            {
                return false;
            }

            bool left = cell[0] == ':';
            bool right = cell[cell.Length - 1] == ':';
            int start = left ? 1 : 0;
            int end = right ? cell.Length - 1 : cell.Length;
            if (end <= start)
            {
                return false;
            }

            for (int i = start; i < end; i++)
            {
                if (cell[i] != '-')
                {
                    return false;
                }
            }

            alignments.Add(
                left && right
                    ? ColumnAlignment.Center
                    : left
                        ? ColumnAlignment.Left
                        : right
                            ? ColumnAlignment.Right
                            : ColumnAlignment.None);
        }

        return true;
    }

    private static List<string> FormatTable(
        List<string> headerCells,
        List<ColumnAlignment> alignments,
        List<List<string>> bodyRows)
    {
        int columns = headerCells.Count;
        foreach (List<string> row in bodyRows)
        {
            columns = Math.Max(columns, row.Count);
        }

        PadRow(headerCells, columns);
        foreach (List<string> row in bodyRows)
        {
            PadRow(row, columns);
        }

        while (alignments.Count < columns)
        {
            alignments.Add(ColumnAlignment.None);
        }

        var widths = new int[columns];
        for (int column = 0; column < columns; column++)
        {
            widths[column] = Math.Max(1, Math.Max(headerCells[column].Length, MaxBodyLength(bodyRows, column)));
        }

        var formatted = new List<string>(bodyRows.Count + 2)
        {
            RenderRow(headerCells, widths, alignments),
            RenderDelimiterRow(widths, alignments)
        };

        foreach (List<string> row in bodyRows)
        {
            formatted.Add(RenderRow(row, widths, alignments));
        }

        return formatted;
    }

    private static void PadRow(List<string> row, int columns)
    {
        while (row.Count < columns)
        {
            row.Add(string.Empty);
        }
    }

    private static int MaxBodyLength(List<List<string>> bodyRows, int column)
    {
        int max = 0;
        foreach (List<string> row in bodyRows)
        {
            max = Math.Max(max, row[column].Length);
        }

        return max;
    }

    private static string RenderRow(List<string> cells, int[] widths, List<ColumnAlignment> alignments)
    {
        var builder = new StringBuilder();
        builder.Append('|');
        for (int column = 0; column < cells.Count; column++)
        {
            string cell = cells[column];
            int padding = widths[column] - cell.Length;
            int paddingLeft;
            int paddingRight;
            switch (alignments[column])
            {
                case ColumnAlignment.Center:
                    paddingLeft = padding / 2;
                    paddingRight = padding - paddingLeft;
                    break;
                case ColumnAlignment.Right:
                    paddingLeft = padding;
                    paddingRight = 0;
                    break;
                default:
                    paddingLeft = 0;
                    paddingRight = padding;
                    break;
            }

            builder
                .Append(' ')
                .Append(' ', paddingLeft)
                .Append(cell)
                .Append(' ', paddingRight)
                .Append(" |");
        }

        return builder.ToString();
    }

    private static string RenderDelimiterRow(int[] widths, List<ColumnAlignment> alignments)
    {
        var builder = new StringBuilder();
        builder.Append('|');
        for (int column = 0; column < widths.Length; column++)
        {
            int total = widths[column] + 2;
            string cell;
            switch (alignments[column])
            {
                case ColumnAlignment.Left:
                    cell = ":" + new string('-', total - 1);
                    break;
                case ColumnAlignment.Right:
                    cell = new string('-', total - 1) + ":";
                    break;
                case ColumnAlignment.Center:
                    cell = ":" + new string('-', total - 2) + ":";
                    break;
                default:
                    cell = new string('-', total);
                    break;
            }

            builder.Append(cell).Append('|');
        }

        return builder.ToString();
    }
}
