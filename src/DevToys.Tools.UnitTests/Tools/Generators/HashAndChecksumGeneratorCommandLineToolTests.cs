using DevToys.Tools.Models;
using DevToys.Tools.Tools.Generators.HashAndChecksum;

namespace DevToys.Tools.UnitTests.Tools.Generators;

[Collection(nameof(TestParallelizationDisabled))]
public sealed class HashAndChecksumGeneratorCommandLineToolTests : TestBase
{
    private readonly MockIFileStorage _fileStorage = new();
    private readonly HashAndChecksumGeneratorCommandLineTool _tool;
    private readonly string _baseTestDataDirectory = Path.Combine("Tools", "TestData", nameof(HashAndChecksumGenerator));

    public HashAndChecksumGeneratorCommandLineToolTests()
    {
        _tool = new HashAndChecksumGeneratorCommandLineTool();
        _tool.Silent = true;
        _tool._fileStorage = _fileStorage;
    }

    [Fact]
    public async Task HashText()
    {
        _tool.Input = "hello";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("5d41402abc4b2a76b9719d911017c592");
    }

    [Fact]
    public async Task HashFile()
    {
        _tool.Input = TestDataProvider.GetFile(Path.Combine(_baseTestDataDirectory, "File.txt"));

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("3e25960a79dbc69b674cd4ec67a72c62");
    }

    [Fact]
    public async Task HashNonExistentFileOutputsError()
    {
        _tool.Input = TestDataProvider.GetFile(Path.Combine(_baseTestDataDirectory, "DoesNotExist.txt"));
        _fileStorage.FileExistsResult = false;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(-1);

        string result = consoleOutput.GetError().Trim();
        result.Should().Be(HashAndChecksumGenerator.InvalidInputOrFileCommand);
    }

    [Fact]
    public async Task HashNoAlgorithm()
    {
        _tool.Input = "Hello";
        _tool.HashAlgorithm = System.Security.Authentication.HashAlgorithmType.None;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(-1);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task HashUppercase()
    {
        _tool.Input = "Hello";
        _tool.Uppercase = true;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("8B1A9953C4611296A827ABF8C47804D7");
    }

    [Fact]
    public async Task HashHmac()
    {
        _tool.Input = "Hello";
        _tool.HmacSecretKey = "secret";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("f386803b6309719e8adad577a10d77c3");
    }

    [Fact]
    public async Task HashChecksum()
    {
        _tool.Input = "Hello";
        _tool.ChecksumVerification = "8B1A9953C4611296A827ABF8C47804D7";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be(HashAndChecksumGenerator.ChecksumVerificationSucceeded);

        _tool.Input = "Hello";
        _tool.ChecksumVerification = "foo";

        exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(-1);

        result = consoleOutput.GetOutput().Trim();
        result.Should().Be(HashAndChecksumGenerator.ChecksumVerificationFailed);

        _tool.Input = "Hello";
        _tool.ChecksumVerification = TestDataProvider.GetFile(Path.Combine(_baseTestDataDirectory, "Checksum.txt"));

        exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        result = consoleOutput.GetOutput().Trim();
        result.Should().Be(HashAndChecksumGenerator.ChecksumVerificationSucceeded);
    }

    [Fact]
    public async Task HashTextAsBase64()
    {
        _tool.Input = "hello";
        _tool.OutputFormat = HashOutputFormat.Base64;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("XUFAKrxLKna5cZ2REBfFkg==");
    }

    [Fact]
    public async Task HashTextSha256AsBase64IgnoresUppercase()
    {
        _tool.Input = "Hello";
        _tool.HashAlgorithm = System.Security.Authentication.HashAlgorithmType.Sha256;
        _tool.Uppercase = true;
        _tool.OutputFormat = HashOutputFormat.Base64;

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be("GF+NsyJx/iX1Yab8k4suJkMG7DBO2lGAB9F2SCY4GWk=");
    }

    [Fact]
    public async Task HashChecksumBase64()
    {
        _tool.Input = "Hello";
        _tool.OutputFormat = HashOutputFormat.Base64;
        _tool.ChecksumVerification = "ixqZU8RhEpaoJ6v4xHgE1w==";

        using var consoleOutput = new ConsoleOutputMonitor();
        int exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(0);

        string result = consoleOutput.GetOutput().Trim();
        result.Should().Be(HashAndChecksumGenerator.ChecksumVerificationSucceeded);

        // Base64 is case-sensitive, so a differently-cased checksum must not match.
        _tool.ChecksumVerification = "IXQZU8RHEPAOJ6V4XHGE1W==";

        exitCode = await _tool.InvokeAsync(new MockILogger(), CancellationToken.None);
        exitCode.Should().Be(-1);

        result = consoleOutput.GetOutput().Trim();
        result.Should().Be(HashAndChecksumGenerator.ChecksumVerificationFailed);
    }
}
