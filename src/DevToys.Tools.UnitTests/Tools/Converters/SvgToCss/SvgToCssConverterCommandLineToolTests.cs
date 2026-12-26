using DevToys.Tools.Models;
using DevToys.Tools.Tools.Converters.SvgToCss;

namespace DevToys.Tools.UnitTests.Tools.Converters.SvgToCss;

public sealed class SvgToCssConverterCommandLineToolTests : TestBase
{
    private const string SimpleSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><rect width=\"10\" height=\"10\" fill=\"#ff0000\"/></svg>";

    private readonly SvgToCssConverterCommandLineTool _tool;

    public SvgToCssConverterCommandLineToolTests()
    {
        _tool = new SvgToCssConverterCommandLineTool();
    }

    [Fact]
    public async Task ConvertUrlEncoded()
    {
        _tool.Input = "\n" + SimpleSvg + "\n";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();

        exitCode.Should().Be(0);
        output.Should().Be(
            "background-image: url(\"data:image/svg+xml,"
            + "%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%20width%3D%2210%22%20height%3D%2210%22%3E"
            + "%3Crect%20width%3D%2210%22%20height%3D%2210%22%20fill%3D%22%23ff0000%22%2F%3E%3C%2Fsvg%3E\");");
    }

    [Fact]
    public async Task ConvertBase64()
    {
        _tool.Input = SimpleSvg;
        _tool.Encoding = SvgToCssEncoding.Base64;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();

        exitCode.Should().Be(0);
        output.Should().Be(
            "background-image: url(\"data:image/svg+xml;base64,"
            + "PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHdpZHRoPSIxMCIgaGVpZ2h0PSIxMCI+"
            + "PHJlY3Qgd2lkdGg9IjEwIiBoZWlnaHQ9IjEwIiBmaWxsPSIjZmYwMDAwIi8+PC9zdmc+\");");
    }

    [Fact]
    public async Task InvalidSvgReturnsError()
    {
        _tool.Input = "<html></html>";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();
        string error = consoleOutput.GetError().Trim();

        exitCode.Should().Be(-1);
        output.Should().BeEmpty();
        error.Should().Be("The root element must be <svg>.");
    }

    [Fact]
    public async Task MissingInputReturnsError()
    {
        _tool.Input = null;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();
        string error = consoleOutput.GetError().Trim();

        exitCode.Should().Be(-1);
        output.Should().BeEmpty();
        error.Should().Be("SVG content is required.");
    }
}