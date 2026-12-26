using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using Microsoft.Extensions.Logging;

namespace DevToys.Tools.Tools.Converters.SvgToCss;

[Export(typeof(ICommandLineTool))]
[Name("SvgToCssConverter")]
[CommandName(
    Name = "svg-to-css",
    Alias = "svg2css",
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.SvgToCss.SvgToCssConverter",
    DescriptionResourceName = nameof(SvgToCssConverter.Description))]
internal sealed class SvgToCssConverterCommandLineTool : ICommandLineTool
{
    [CommandLineOption(
        Name = "input",
        Alias = "i",
        IsRequired = true,
        DescriptionResourceName = nameof(SvgToCssConverter.InputOptionDescription))]
    internal string? Input { get; set; }

    [CommandLineOption(
        Name = "encoding",
        Alias = "e",
        DescriptionResourceName = nameof(SvgToCssConverter.EncodingOptionDescription))]
    internal SvgToCssEncoding Encoding { get; set; } = SvgToCssEncoding.UrlEncoded;

    public ValueTask<int> InvokeAsync(ILogger logger, CancellationToken cancellationToken)
    {
        if (!SvgToCssHelper.TryConvert(Input, Encoding, out string css, out string errorMessage))
        {
            Console.Error.WriteLine(errorMessage);
            return ValueTask.FromResult(-1);
        }

        Console.WriteLine(css);
        return ValueTask.FromResult(0);
    }
}