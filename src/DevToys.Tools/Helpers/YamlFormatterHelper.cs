using System.Text;
using DevToys.Tools.Models;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace DevToys.Tools.Helpers;

internal static class YamlFormatterHelper
{
    private const string DocumentEndMarker = "...";

    /// <summary>
    /// Validates and reformats a YAML input.
    /// Returns false and fills <paramref name="errorMessage"/> when the input is not valid YAML.
    /// When the error comes with a location, <paramref name="errorLine"/> and <paramref name="errorColumn"/> are 1-based.
    /// </summary>
    internal static bool TryFormat(
        string? input,
        Indentation indentation,
        out string formatted,
        out string errorMessage,
        out int errorLine,
        out int errorColumn)
    {
        formatted = string.Empty;
        errorMessage = string.Empty;
        errorLine = 0;
        errorColumn = 0;

        if (string.IsNullOrWhiteSpace(input))
        {
            return true;
        }

        int bestIndent = indentation switch
        {
            Indentation.TwoSpaces => 2,
            Indentation.FourSpaces => 4,
            _ => throw new NotSupportedException(),
        };

        try
        {
            var stream = new YamlStream();
            using (var reader = new StringReader(input))
            {
                stream.Load(reader);
            }

            if (stream.Documents.Count == 0)
            {
                return true;
            }

            var buffer = new StringBuilder();
            using (var writer = new StringWriter(buffer))
            {
                var emitter = new Emitter(
                    writer,
                    EmitterSettings.Default
                        .WithBestIndent(bestIndent)
                        .WithIndentedSequences()
                        .WithNewLine("\n"));
                stream.Save(emitter, false);
            }

            formatted = Normalize(buffer.ToString());
            return true;
        }
        catch (YamlException ex)
        {
            errorMessage = ex.Message;
            errorLine = ex.Start.Line;
            errorColumn = ex.Start.Column;
            return false;
        }
        catch (Exception)
        {
            // Some syntax errors (e.g. an unterminated flow sequence) surface as a plain Exception from YamlDotNet.
            return false;
        }
    }

    private static string Normalize(string emittedYaml)
    {
        var lines = new List<string>();
        foreach (string line in emittedYaml.Replace("\r\n", "\n").Split('\n'))
        {
            if (line == DocumentEndMarker)
            {
                continue;
            }

            lines.Add(line);
        }

        while (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return string.Join(Environment.NewLine, lines);
    }
}
