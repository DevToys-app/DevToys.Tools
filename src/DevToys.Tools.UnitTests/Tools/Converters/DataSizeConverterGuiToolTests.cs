using DevToys.Tools.Tools.Converters.DataSize;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class DataSizeConverterGuiToolTests : TestBase
{
    private readonly DataSizeConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public DataSizeConverterGuiToolTests()
    {
        _tool = new DataSizeConverterGuiTool();

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("data-size-converter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("data-size-converter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("data-size-converter-info-bar");
    }

    [Fact]
    public void ShowResultForBytes()
    {
        _inputText.Text("788529152");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Bytes: 788529152" + Environment.NewLine +
            "KB: 788529.152" + Environment.NewLine +
            "MB: 788.529152" + Environment.NewLine +
            "GB: 0.788529152" + Environment.NewLine +
            "TB: 0.000788529152" + Environment.NewLine +
            "PB: 0.000000788529152" + Environment.NewLine +
            "EB: 0.000000000788529152" + Environment.NewLine +
            "KiB: 770048" + Environment.NewLine +
            "MiB: 752" + Environment.NewLine +
            "GiB: 0.734375" + Environment.NewLine +
            "TiB: 0.0007171630859" + Environment.NewLine +
            "PiB: 0.0000007003545761" + Environment.NewLine +
            "EiB: 0.0000000006839400157");
    }

    [Fact]
    public void ShowResultForValueWithUnit()
    {
        _inputText.Text("1.5 GiB");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Bytes: 1610612736" + Environment.NewLine +
            "KB: 1610612.736" + Environment.NewLine +
            "MB: 1610.612736" + Environment.NewLine +
            "GB: 1.610612736" + Environment.NewLine +
            "TB: 0.001610612736" + Environment.NewLine +
            "PB: 0.000001610612736" + Environment.NewLine +
            "EB: 0.000000001610612736" + Environment.NewLine +
            "KiB: 1572864" + Environment.NewLine +
            "MiB: 1536" + Environment.NewLine +
            "GiB: 1.5" + Environment.NewLine +
            "TiB: 0.00146484375" + Environment.NewLine +
            "PiB: 0.000001430511475" + Environment.NewLine +
            "EiB: 0.000000001396983862");
    }

    [Theory]
    [InlineData("1024 XB", "The unit is not supported. Use B, KB, MB, GB, TB, PB, EB, KiB, MiB, GiB, TiB, PiB or EiB.")]
    [InlineData("abc", "The value is not a valid non-negative number, for example 1024 or 1.5.")]
    [InlineData("1024 MB extra", "The input is not valid. Enter a number with an optional unit, for example 1024 MB or 788529152.")]
    [InlineData("79228162514264337593543950335 EB", "The value is too large to convert.")]
    public void ShowErrorForInvalidInput(string input, string expectedDescription)
    {
        _infoBar.IsOpened.Should().BeFalse();

        _inputText.Text(input);

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid input");
        _infoBar.Description.Should().Be(expectedDescription);
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputText.Text("1024 XB");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _inputText.Text("1024 MB");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("MB: 1024");

        _inputText.Text("1024 XB");

        _infoBar.IsOpened.Should().BeTrue();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("1024 MB");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}
