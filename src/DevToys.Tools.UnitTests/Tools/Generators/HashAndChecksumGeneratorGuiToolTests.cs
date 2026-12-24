using DevToys.Tools.Tools.Generators.HashAndChecksum;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public sealed class HashAndChecksumGeneratorGuiToolTests : TestBase
{
    private readonly HashAndChecksumGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISelectDropDownList _hashAlgorithmOption;
    private readonly IUISelectDropDownList _outputFormatOption;
    private readonly IUISetting _uppercaseSetting;
    private readonly IUISwitch _uppercaseSwitch;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUISingleLineTextInput _output;
    private readonly IUISingleLineTextInput _checksumVerification;
    private readonly IUIInfoBar _infoBar;

    public HashAndChecksumGeneratorGuiToolTests()
    {
        _tool = new HashAndChecksumGeneratorGuiTool(new MockISettingsProvider());
        _toolView = _tool.View;

        _hashAlgorithmOption = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("hash-checksum-generator-hash-algorithm-setting")).InteractiveElement;
        _outputFormatOption = (IUISelectDropDownList)((IUISetting)_toolView.GetChildElementById("hash-checksum-generator-output-format-setting")).InteractiveElement;
        _uppercaseSetting = (IUISetting)_toolView.GetChildElementById("hash-checksum-generator-uppercase-setting");
        _uppercaseSwitch = (IUISwitch)_uppercaseSetting.InteractiveElement;
        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("hash-checksum-generator-input-text");
        _output = (IUISingleLineTextInput)_toolView.GetChildElementById("hash-checksum-generator-output");
        _checksumVerification = (IUISingleLineTextInput)_toolView.GetChildElementById("hash-checksum-generator-checksum-verification");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("hash-checksum-generator-output-comparer-result");
    }

    [Fact]
    public async Task GenerateMd5Hexadecimal()
    {
        _inputText.Text("Hello");
        await _tool.WorkTask;

        _output.Text.Should().Be("8b1a9953c4611296a827abf8c47804d7");
        _uppercaseSetting.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateMd5UppercaseHexadecimal()
    {
        _inputText.Text("Hello");
        await _tool.WorkTask;

        _uppercaseSwitch.On();
        _output.Text.Should().Be("8B1A9953C4611296A827ABF8C47804D7");
    }

    [Fact]
    public async Task GenerateMd5Base64()
    {
        _outputFormatOption.Select(1); // Select Base64

        _inputText.Text("Hello");
        await _tool.WorkTask;

        _output.Text.Should().Be("ixqZU8RhEpaoJ6v4xHgE1w==");
    }

    [Fact]
    public async Task GenerateSha256Base64()
    {
        _hashAlgorithmOption.Select(2); // Select SHA256
        _outputFormatOption.Select(1); // Select Base64

        _inputText.Text("Hello");
        await _tool.WorkTask;

        _output.Text.Should().Be("GF+NsyJx/iX1Yab8k4suJkMG7DBO2lGAB9F2SCY4GWk=");
    }

    [Fact]
    public async Task Base64DisablesUppercaseOption()
    {
        _uppercaseSwitch.On();

        _outputFormatOption.Select(1); // Select Base64
        _inputText.Text("Hello");
        await _tool.WorkTask;

        _output.Text.Should().Be("ixqZU8RhEpaoJ6v4xHgE1w==");
        _uppercaseSetting.IsEnabled.Should().BeFalse();

        _outputFormatOption.Select(0); // Select Hexadecimal
        await _tool.WorkTask;

        _output.Text.Should().Be("8B1A9953C4611296A827ABF8C47804D7");
        _uppercaseSetting.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyBase64Checksum()
    {
        _outputFormatOption.Select(1); // Select Base64

        _inputText.Text("Hello");
        await _tool.WorkTask;

        _checksumVerification.Text("ixqZU8RhEpaoJ6v4xHgE1w==");
        _infoBar.Title.Should().Be(HashAndChecksumGenerator.HashesMatch);

        // Base64 is case-sensitive, so a differently-cased checksum must not match.
        _checksumVerification.Text("IXQZU8RHEPAOJ6V4XHGE1W==");
        _infoBar.Title.Should().Be(HashAndChecksumGenerator.HashesMismatch);
    }
}
