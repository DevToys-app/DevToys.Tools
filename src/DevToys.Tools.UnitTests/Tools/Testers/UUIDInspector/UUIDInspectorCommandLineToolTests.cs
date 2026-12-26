using DevToys.Tools.Tools.Testers.UUIDInspector;

namespace DevToys.Tools.UnitTests.Tools.Testers.UUIDInspector;

public sealed class UUIDInspectorCommandLineToolTests : TestBase
{
    private readonly UUIDInspectorCommandLineTool _tool;

    public UUIDInspectorCommandLineToolTests()
    {
        _tool = new UUIDInspectorCommandLineTool();
    }

    [Fact]
    public async Task InspectUuid()
    {
        _tool.Input = "017f22e2-79b0-7cc3-98c4-dc0c0c07398f";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();

        exitCode.Should().Be(0);
        output.Should().Be(
            "UUID: 017f22e2-79b0-7cc3-98c4-dc0c0c07398f\n"
            + "Version: 7 (Unix Epoch time-based)\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 2022-02-22T19:22:22.0000000Z\n"
            + "Unix Timestamp (ms): 1645557742000");
    }

    [Fact]
    public async Task InspectUuidFromStdinStyleInputWithSurroundingWhitespace()
    {
        _tool.Input = "  550e8400-e29b-41d4-a716-446655440000\n";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();

        exitCode.Should().Be(0);
        output.Should().Be(
            "UUID: 550e8400-e29b-41d4-a716-446655440000\n"
            + "Version: 4 (Random)\n"
            + "Variant: RFC 4122");
    }

    [Fact]
    public async Task InvalidUuidReturnsError()
    {
        _tool.Input = "not-a-uuid";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        string output = consoleOutput.GetOutput().Trim();
        string error = consoleOutput.GetError().Trim();

        exitCode.Should().Be(-1);
        output.Should().BeEmpty();
        error.Should().Be(
            "Invalid UUID. Expected 32 hexadecimal digits, optionally formatted as 8-4-4-4-12 with hyphens.");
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
        error.Should().Be("UUID cannot be empty.");
    }
}
