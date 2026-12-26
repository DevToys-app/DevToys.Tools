using DevToys.Tools.Tools.Generators.Chmod;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public sealed class ChmodCalculatorGuiToolTests : TestBase
{
    private const string InvalidModeTitle = "Invalid mode";
    private const string InvalidLengthMessage = "Enter a 3-digit octal mode (for example 755) or a 9-character symbolic mode (for example rwxr-xr-x).";
    private const string InvalidOctalDigitMessage = "An octal mode can only contain digits between 0 and 7.";
    private const string InvalidFormatMessage = "The mode contains an invalid character. Enter a 3-digit octal mode such as 755 or a 9-character symbolic mode such as rwxr-xr-x.";
    private const string InvalidSymbolicFormatMessage = "A symbolic mode must look like rwxr-xr-x: r, w and x in this order, with - for a missing permission.";
    private const string SpecialBitsNotSupportedMessage = "Special bits (setuid, setgid and sticky) are not supported. Enter a 3-digit octal mode such as 755.";

    private readonly ChmodCalculatorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISwitch _ownerReadSwitch;
    private readonly IUISwitch _ownerWriteSwitch;
    private readonly IUISwitch _ownerExecuteSwitch;
    private readonly IUISwitch _groupReadSwitch;
    private readonly IUISwitch _groupWriteSwitch;
    private readonly IUISwitch _groupExecuteSwitch;
    private readonly IUISwitch _otherReadSwitch;
    private readonly IUISwitch _otherWriteSwitch;
    private readonly IUISwitch _otherExecuteSwitch;
    private readonly IUISingleLineTextInput _modeInput;
    private readonly IUIInfoBar _invalidModeInfoBar;
    private readonly IUIMultiLineTextInput _outputText;

    public ChmodCalculatorGuiToolTests()
    {
        _tool = new ChmodCalculatorGuiTool();
        _toolView = _tool.View;

        _ownerReadSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-owner-read-switch");
        _ownerWriteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-owner-write-switch");
        _ownerExecuteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-owner-execute-switch");
        _groupReadSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-group-read-switch");
        _groupWriteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-group-write-switch");
        _groupExecuteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-group-execute-switch");
        _otherReadSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-other-read-switch");
        _otherWriteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-other-write-switch");
        _otherExecuteSwitch = (IUISwitch)_toolView.GetChildElementById("chmod-other-execute-switch");
        _modeInput = (IUISingleLineTextInput)_toolView.GetChildElementById("chmod-mode-input");
        _invalidModeInfoBar = (IUIInfoBar)_toolView.GetChildElementById("chmod-invalid-mode-info-bar");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("chmod-output");
    }

    [Fact]
    public void DefaultStateShows644()
    {
        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
        _ownerExecuteSwitch.IsOn.Should().BeFalse();
        _groupReadSwitch.IsOn.Should().BeTrue();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeFalse();
        _otherReadSwitch.IsOn.Should().BeTrue();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeFalse();

        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
        _invalidModeInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void TogglingOwnerExecuteUpdatesOutput()
    {
        _ownerExecuteSwitch.On();

        _outputText.Text.Should().Be(ExpectedOutput("744", "rwxr--r--", "chmod 744"));
    }

    [Fact]
    public void SelectingPermissionsFromIssueExampleShows751()
    {
        _ownerExecuteSwitch.On();
        _groupExecuteSwitch.On();
        _otherReadSwitch.Off();
        _otherExecuteSwitch.On();

        _outputText.Text.Should().Be(ExpectedOutput("751", "rwxr-x--x", "chmod 751"));
    }

    [Fact]
    public void TurningAllPermissionsOffShows000()
    {
        _ownerReadSwitch.Off();
        _ownerWriteSwitch.Off();
        _groupReadSwitch.Off();
        _otherReadSwitch.Off();

        _outputText.Text.Should().Be(ExpectedOutput("000", "---------", "chmod 000"));
    }

    [Fact]
    public void TurningAllPermissionsOnShows777()
    {
        _ownerExecuteSwitch.On();
        _groupWriteSwitch.On();
        _groupExecuteSwitch.On();
        _otherWriteSwitch.On();
        _otherExecuteSwitch.On();

        _outputText.Text.Should().Be(ExpectedOutput("777", "rwxrwxrwx", "chmod 777"));
    }

    [Fact]
    public void ParsingOctalModeUpdatesSwitchesAndOutput()
    {
        _modeInput.Text("755");

        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
        _ownerExecuteSwitch.IsOn.Should().BeTrue();
        _groupReadSwitch.IsOn.Should().BeTrue();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeTrue();
        _otherReadSwitch.IsOn.Should().BeTrue();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeTrue();
        _outputText.Text.Should().Be(ExpectedOutput("755", "rwxr-xr-x", "chmod 755"));
        _invalidModeInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ParsingOctalModeFromIssueExampleShows751()
    {
        _modeInput.Text("751");

        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
        _ownerExecuteSwitch.IsOn.Should().BeTrue();
        _groupReadSwitch.IsOn.Should().BeTrue();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeTrue();
        _otherReadSwitch.IsOn.Should().BeFalse();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeTrue();
        _outputText.Text.Should().Be(ExpectedOutput("751", "rwxr-x--x", "chmod 751"));
    }

    [Fact]
    public void ParsingSymbolicModeUpdatesSwitchesAndOutput()
    {
        _modeInput.Text("rwxr-x--x");

        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
        _ownerExecuteSwitch.IsOn.Should().BeTrue();
        _groupReadSwitch.IsOn.Should().BeTrue();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeTrue();
        _otherReadSwitch.IsOn.Should().BeFalse();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeTrue();
        _outputText.Text.Should().Be(ExpectedOutput("751", "rwxr-x--x", "chmod 751"));
        _invalidModeInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ParsingChmodCommandIsSupported()
    {
        _modeInput.Text("chmod 640");

        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
        _ownerExecuteSwitch.IsOn.Should().BeFalse();
        _groupReadSwitch.IsOn.Should().BeTrue();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeFalse();
        _otherReadSwitch.IsOn.Should().BeFalse();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeFalse();
        _outputText.Text.Should().Be(ExpectedOutput("640", "rw-r-----", "chmod 640"));
    }

    [Fact]
    public void ParsingFourDigitModeWithLeadingZeroIsSupported()
    {
        _modeInput.Text("0755");

        _outputText.Text.Should().Be(ExpectedOutput("755", "rwxr-xr-x", "chmod 755"));
        _invalidModeInfoBar.IsOpened.Should().BeFalse();
    }

    [Fact]
    public void ParsingZeroModeTurnsAllSwitchesOff()
    {
        _modeInput.Text("000");

        _ownerReadSwitch.IsOn.Should().BeFalse();
        _ownerWriteSwitch.IsOn.Should().BeFalse();
        _ownerExecuteSwitch.IsOn.Should().BeFalse();
        _groupReadSwitch.IsOn.Should().BeFalse();
        _groupWriteSwitch.IsOn.Should().BeFalse();
        _groupExecuteSwitch.IsOn.Should().BeFalse();
        _otherReadSwitch.IsOn.Should().BeFalse();
        _otherWriteSwitch.IsOn.Should().BeFalse();
        _otherExecuteSwitch.IsOn.Should().BeFalse();
        _outputText.Text.Should().Be(ExpectedOutput("000", "---------", "chmod 000"));
    }

    [Fact]
    public void InvalidOctalDigitShowsError()
    {
        _modeInput.Text("758");

        AssertError(InvalidOctalDigitMessage);
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
        _ownerReadSwitch.IsOn.Should().BeTrue();
        _ownerWriteSwitch.IsOn.Should().BeTrue();
    }

    [Fact]
    public void InvalidFormatShowsError()
    {
        _modeInput.Text("abc");

        AssertError(InvalidFormatMessage);
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
    }

    [Fact]
    public void InvalidLengthShowsError()
    {
        _modeInput.Text("rwx");

        AssertError(InvalidLengthMessage);
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
    }

    [Fact]
    public void InvalidSymbolicFormatShowsError()
    {
        _modeInput.Text("xrwxrwxrw");

        AssertError(InvalidSymbolicFormatMessage);
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
    }

    [Fact]
    public void SpecialBitsShowError()
    {
        _modeInput.Text("4755");

        AssertError(SpecialBitsNotSupportedMessage);
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
    }

    [Fact]
    public void InvalidInputKeepsThePreviousResult()
    {
        _modeInput.Text("755");
        _modeInput.Text("759");

        AssertError(InvalidOctalDigitMessage);
        _outputText.Text.Should().Be(ExpectedOutput("755", "rwxr-xr-x", "chmod 755"));
    }

    [Fact]
    public void ValidInputClosesTheError()
    {
        _modeInput.Text("abc");
        _invalidModeInfoBar.IsOpened.Should().BeTrue();

        _modeInput.Text("640");

        _invalidModeInfoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(ExpectedOutput("640", "rw-r-----", "chmod 640"));
    }

    [Fact]
    public void ClearingInputClosesTheError()
    {
        _modeInput.Text("abc");
        _invalidModeInfoBar.IsOpened.Should().BeTrue();

        _modeInput.Text(string.Empty);

        _invalidModeInfoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(ExpectedOutput("644", "rw-r--r--", "chmod 644"));
    }

    [Fact]
    public void TogglingSwitchClosesTheErrorAndUpdatesOutput()
    {
        _modeInput.Text("abc");
        _invalidModeInfoBar.IsOpened.Should().BeTrue();

        _groupExecuteSwitch.On();

        _invalidModeInfoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(ExpectedOutput("654", "rw-r-xr--", "chmod 654"));
    }

    private void AssertError(string expectedDescription)
    {
        _invalidModeInfoBar.IsOpened.Should().BeTrue();
        _invalidModeInfoBar.Title.Should().Be(InvalidModeTitle);
        _invalidModeInfoBar.Description.Should().Be(expectedDescription);
        _invalidModeInfoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
    }

    private static string ExpectedOutput(string octal, string symbolic, string command)
        => string.Join(
            Environment.NewLine,
            $"Octal: {octal}",
            $"Symbolic: {symbolic}",
            $"Command: {command}");
}
