using System.Text;

namespace DevToys.Tools.Helpers;

/// <summary>
/// Generates unified diff patches that follow the git diff format.
/// </summary>
internal static class UnifiedDiffHelper
{
    /// <summary>
    /// The file name used in the patch header.
    /// </summary>
    internal const string FileName = "original.txt";

    /// <summary>
    /// Number of unchanged lines displayed around each change.
    /// </summary>
    private const int ContextLineCount = 3;

    /// <summary>
    /// Maximum edit distance before falling back to a single replacement block.
    /// This keeps the memory used by the diff algorithm bounded.
    /// </summary>
    private const int MaxEditDistance = 2000;

    private const string NoNewLineAtEndOfFileMarker = "\\ No newline at end of file";

    private enum DiffOperationKind
    {
        Equal,
        Delete,
        Insert,
    }

    /// <summary>
    /// Creates a git compatible unified diff patch that transforms <paramref name="originalText"/> into <paramref name="modifiedText"/>.
    /// </summary>
    /// <param name="originalText">The text before the changes.</param>
    /// <param name="modifiedText">The text after the changes.</param>
    /// <returns>The patch, or an empty string when both texts are identical.</returns>
    internal static string CreatePatch(string? originalText, string? modifiedText)
    {
        List<DiffLine> oldLines = SplitIntoLines(originalText ?? string.Empty);
        List<DiffLine> newLines = SplitIntoLines(modifiedText ?? string.Empty);

        if (LinesAreEqual(oldLines, newLines))
        {
            return string.Empty;
        }

        List<DiffOperation> operations = ComputeOperations(oldLines, newLines);

        var builder = new StringBuilder();
        builder.Append("diff --git a/").Append(FileName).Append(" b/").Append(FileName).Append('\n');
        builder.Append("--- a/").Append(FileName).Append('\n');
        builder.Append("+++ b/").Append(FileName).Append('\n');

        int oldLastLineIndex = oldLines.Count - 1;
        int newLastLineIndex = newLines.Count - 1;

        foreach ((int start, int end) in GetHunkRanges(operations))
        {
            AppendHunk(builder, operations, oldLines, newLines, start, end, oldLastLineIndex, newLastLineIndex);
        }

        return builder.ToString();
    }

    private static List<DiffLine> SplitIntoLines(string text)
    {
        var lines = new List<DiffLine>();
        if (text.Length == 0)
        {
            return lines;
        }

        // Lines are split on '\n' only, like git does. A '\r' stays part of the line content
        // so that patches generated from CRLF texts keep applying to CRLF files.
        bool endsWithNewLine = text[^1] == '\n';
        int length = endsWithNewLine ? text.Length - 1 : text.Length;
        int lineStart = 0;
        for (int i = 0; i <= length; i++)
        {
            if (i == length || text[i] == '\n')
            {
                lines.Add(new DiffLine(text[lineStart..i], true));
                lineStart = i + 1;
            }
        }

        if (!endsWithNewLine)
        {
            lines[^1] = new DiffLine(lines[^1].Text, false);
        }

        return lines;
    }

    private static bool LinesAreEqual(List<DiffLine> oldLines, List<DiffLine> newLines)
    {
        if (oldLines.Count != newLines.Count)
        {
            return false;
        }

        for (int i = 0; i < oldLines.Count; i++)
        {
            if (!oldLines[i].Equals(newLines[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static List<DiffOperation> ComputeOperations(List<DiffLine> oldLines, List<DiffLine> newLines)
    {
        int prefixLength = 0;
        while (prefixLength < oldLines.Count
            && prefixLength < newLines.Count
            && oldLines[prefixLength].Equals(newLines[prefixLength]))
        {
            prefixLength++;
        }

        int suffixLength = 0;
        while (suffixLength < oldLines.Count - prefixLength
            && suffixLength < newLines.Count - prefixLength
            && oldLines[^(suffixLength + 1)].Equals(newLines[^(suffixLength + 1)]))
        {
            suffixLength++;
        }

        var oldMiddle = oldLines.GetRange(prefixLength, oldLines.Count - prefixLength - suffixLength);
        var newMiddle = newLines.GetRange(prefixLength, newLines.Count - prefixLength - suffixLength);
        List<DiffOperation>? middleOperations = ComputeMyersOperations(oldMiddle, newMiddle);

        var operations = new List<DiffOperation>(oldLines.Count + newLines.Count);

        for (int i = 0; i < prefixLength; i++)
        {
            operations.Add(new DiffOperation(DiffOperationKind.Equal, i, i));
        }

        if (middleOperations is null)
        {
            // The middle parts are too different: fall back to a single block replacing everything.
            for (int i = 0; i < oldMiddle.Count; i++)
            {
                operations.Add(new DiffOperation(DiffOperationKind.Delete, prefixLength + i, -1));
            }

            for (int j = 0; j < newMiddle.Count; j++)
            {
                operations.Add(new DiffOperation(DiffOperationKind.Insert, -1, prefixLength + j));
            }
        }
        else
        {
            foreach (DiffOperation operation in middleOperations)
            {
                operations.Add(new DiffOperation(
                    operation.Kind,
                    operation.OldIndex < 0 ? -1 : operation.OldIndex + prefixLength,
                    operation.NewIndex < 0 ? -1 : operation.NewIndex + prefixLength));
            }
        }

        for (int i = 0; i < suffixLength; i++)
        {
            int oldIndex = oldLines.Count - suffixLength + i;
            int newIndex = newLines.Count - suffixLength + i;
            operations.Add(new DiffOperation(DiffOperationKind.Equal, oldIndex, newIndex));
        }

        return operations;
    }

    /// <summary>
    /// Myers diff algorithm. Returns null when the edit distance exceeds <see cref="MaxEditDistance"/>.
    /// </summary>
    private static List<DiffOperation>? ComputeMyersOperations(List<DiffLine> oldLines, List<DiffLine> newLines)
    {
        int oldCount = oldLines.Count;
        int newCount = newLines.Count;
        int maxDistance = oldCount + newCount;
        int offset = maxDistance + 1;
        var furthestX = new int[(2 * maxDistance) + 3];
        var trace = new List<int[]>();

        for (int distance = 0; distance <= maxDistance; distance++)
        {
            if (distance > MaxEditDistance)
            {
                return null;
            }

            // Save the state of the previous iteration for backtracking.
            var state = new int[(2 * distance) + 1];
            Array.Copy(furthestX, offset - distance, state, 0, (2 * distance) + 1);
            trace.Add(state);

            for (int k = -distance; k <= distance; k += 2)
            {
                int x;
                if (k == -distance || (k != distance && furthestX[offset + k - 1] < furthestX[offset + k + 1]))
                {
                    x = furthestX[offset + k + 1];
                }
                else
                {
                    x = furthestX[offset + k - 1] + 1;
                }

                int y = x - k;
                while (x < oldCount && y < newCount && oldLines[x].Equals(newLines[y]))
                {
                    x++;
                    y++;
                }

                furthestX[offset + k] = x;

                if (x >= oldCount && y >= newCount)
                {
                    return Backtrack(trace, oldCount, newCount);
                }
            }
        }

        return null;
    }

    private static List<DiffOperation> Backtrack(List<int[]> trace, int oldCount, int newCount)
    {
        var operations = new List<DiffOperation>(oldCount + newCount);
        int x = oldCount;
        int y = newCount;

        for (int distance = trace.Count - 1; distance > 0; distance--)
        {
            int[] state = trace[distance];
            int k = x - y;
            int previousK;
            if (k == -distance || (k != distance && state[k - 1 + distance] < state[k + 1 + distance]))
            {
                previousK = k + 1;
            }
            else
            {
                previousK = k - 1;
            }

            int previousX = state[previousK + distance];
            int previousY = previousX - previousK;

            while (x > previousX && y > previousY)
            {
                operations.Add(new DiffOperation(DiffOperationKind.Equal, x - 1, y - 1));
                x--;
                y--;
            }

            if (x == previousX)
            {
                operations.Add(new DiffOperation(DiffOperationKind.Insert, -1, y - 1));
                y--;
            }
            else
            {
                operations.Add(new DiffOperation(DiffOperationKind.Delete, x - 1, -1));
                x--;
            }
        }

        while (x > 0 && y > 0)
        {
            operations.Add(new DiffOperation(DiffOperationKind.Equal, x - 1, y - 1));
            x--;
            y--;
        }

        operations.Reverse();
        return operations;
    }

    private static List<(int Start, int End)> GetHunkRanges(List<DiffOperation> operations)
    {
        var changeIndexes = new List<int>();
        for (int i = 0; i < operations.Count; i++)
        {
            if (operations[i].Kind != DiffOperationKind.Equal)
            {
                changeIndexes.Add(i);
            }
        }

        var ranges = new List<(int Start, int End)>();
        int groupFirst = changeIndexes[0];
        int groupLast = changeIndexes[0];

        for (int i = 1; i < changeIndexes.Count; i++)
        {
            int current = changeIndexes[i];
            if (current - groupLast - 1 <= ContextLineCount * 2)
            {
                groupLast = current;
            }
            else
            {
                ranges.Add(GetHunkRange(operations.Count, groupFirst, groupLast));
                groupFirst = current;
                groupLast = current;
            }
        }

        ranges.Add(GetHunkRange(operations.Count, groupFirst, groupLast));

        return ranges;
    }

    private static (int Start, int End) GetHunkRange(int operationCount, int groupFirst, int groupLast)
    {
        return (
            Math.Max(0, groupFirst - ContextLineCount),
            Math.Min(operationCount - 1, groupLast + ContextLineCount));
    }

    private static void AppendHunk(
        StringBuilder builder,
        List<DiffOperation> operations,
        List<DiffLine> oldLines,
        List<DiffLine> newLines,
        int start,
        int end,
        int oldLastLineIndex,
        int newLastLineIndex)
    {
        int oldLinesBefore = 0;
        int newLinesBefore = 0;
        for (int i = 0; i < start; i++)
        {
            DiffOperationKind kind = operations[i].Kind;
            if (kind != DiffOperationKind.Insert)
            {
                oldLinesBefore++;
            }

            if (kind != DiffOperationKind.Delete)
            {
                newLinesBefore++;
            }
        }

        int oldLineCount = 0;
        int newLineCount = 0;
        for (int i = start; i <= end; i++)
        {
            DiffOperationKind kind = operations[i].Kind;
            if (kind != DiffOperationKind.Insert)
            {
                oldLineCount++;
            }

            if (kind != DiffOperationKind.Delete)
            {
                newLineCount++;
            }
        }

        builder
            .Append("@@ ")
            .Append(FormatRange('-', oldLinesBefore, oldLineCount))
            .Append(' ')
            .Append(FormatRange('+', newLinesBefore, newLineCount))
            .Append(" @@\n");

        for (int i = start; i <= end; i++)
        {
            DiffOperation operation = operations[i];
            switch (operation.Kind)
            {
                case DiffOperationKind.Equal:
                    AppendLine(builder, ' ', oldLines[operation.OldIndex]);
                    bool oldIsUnterminatedLastLine = operation.OldIndex == oldLastLineIndex && !oldLines[operation.OldIndex].IsTerminated;
                    bool newIsUnterminatedLastLine = operation.NewIndex == newLastLineIndex && !newLines[operation.NewIndex].IsTerminated;
                    if (oldIsUnterminatedLastLine || newIsUnterminatedLastLine)
                    {
                        builder.Append(NoNewLineAtEndOfFileMarker).Append('\n');
                    }

                    break;

                case DiffOperationKind.Delete:
                    AppendLine(builder, '-', oldLines[operation.OldIndex]);
                    if (operation.OldIndex == oldLastLineIndex && !oldLines[operation.OldIndex].IsTerminated)
                    {
                        builder.Append(NoNewLineAtEndOfFileMarker).Append('\n');
                    }

                    break;

                case DiffOperationKind.Insert:
                    AppendLine(builder, '+', newLines[operation.NewIndex]);
                    if (operation.NewIndex == newLastLineIndex && !newLines[operation.NewIndex].IsTerminated)
                    {
                        builder.Append(NoNewLineAtEndOfFileMarker).Append('\n');
                    }

                    break;
            }
        }
    }

    private static void AppendLine(StringBuilder builder, char prefix, DiffLine line)
    {
        builder.Append(prefix).Append(line.Text).Append('\n');
    }

    private static string FormatRange(char sign, int linesBefore, int lineCount)
    {
        return lineCount switch
        {
            0 => FormattableString.Invariant($"{sign}{linesBefore},0"),
            1 => FormattableString.Invariant($"{sign}{linesBefore + 1}"),
            _ => FormattableString.Invariant($"{sign}{linesBefore + 1},{lineCount}"),
        };
    }

    private readonly record struct DiffLine(string Text, bool IsTerminated);

    private readonly record struct DiffOperation(DiffOperationKind Kind, int OldIndex, int NewIndex);
}
