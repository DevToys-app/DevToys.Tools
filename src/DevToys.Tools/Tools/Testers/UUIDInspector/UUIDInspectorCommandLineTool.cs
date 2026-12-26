using DevToys.Tools.Helpers;
using Microsoft.Extensions.Logging;

namespace DevToys.Tools.Tools.Testers.UUIDInspector;

[Export(typeof(ICommandLineTool))]
[Name("UUIDInspector")]
[CommandName(
    Name = "uuid-inspect",
    Alias = "uuid-decode",
    ResourceManagerBaseName = "DevToys.Tools.Tools.Testers.UUIDInspector.UUIDInspector",
    DescriptionResourceName = nameof(UUIDInspector.Description))]
internal sealed class UUIDInspectorCommandLineTool : ICommandLineTool
{
    [CommandLineOption(
        Name = "input",
        Alias = "i",
        IsRequired = true,
        DescriptionResourceName = nameof(UUIDInspector.InputOptionDescription))]
    internal string? Input { get; set; }

    public ValueTask<int> InvokeAsync(ILogger logger, CancellationToken cancellationToken)
    {
        if (!UuidInspectorHelper.TryInspect(Input, out string report, out string errorMessage))
        {
            Console.Error.WriteLine(errorMessage);
            return ValueTask.FromResult(-1);
        }

        Console.WriteLine(report);
        return ValueTask.FromResult(0);
    }
}
