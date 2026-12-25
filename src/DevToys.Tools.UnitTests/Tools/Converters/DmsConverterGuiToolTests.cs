using DevToys.Tools.Tools.Converters.Dms;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class DmsConverterGuiToolTests : TestBase
{
    private readonly DmsConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public DmsConverterGuiToolTests()
    {
        _tool = new DmsConverterGuiTool();

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("dms-converter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("dms-converter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("dms-converter-info-bar");
    }

    [Fact]
    public void ShowResultForDecimalDegrees()
    {
        _inputText.Text("40.446389");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Decimal degrees: 40.446389" + Environment.NewLine +
            "DMS: 40°26′47″");
    }

    [Fact]
    public void ShowResultForDmsWithHemisphere()
    {
        _inputText.Text("40°26′47″N");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Decimal degrees: 40.446389" + Environment.NewLine +
            "DMS: 40°26′47″N");
    }

    [Fact]
    public void ShowResultForNegativeDecimalDegrees()
    {
        _inputText.Text("-73.985664");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Decimal degrees: -73.985664" + Environment.NewLine +
            "DMS: -73°59′08.39″");
    }

    [Fact]
    public void ShowResultForDegreesMinutesSecondsWithWestHemisphere()
    {
        _inputText.Text("73°59′08.39″W");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Decimal degrees: -73.985664" + Environment.NewLine +
            "DMS: 73°59′08.39″W");
    }

    [Theory]
    [InlineData("abc", "The input is not valid. Enter decimal degrees (for example 40.446389) or degrees-minutes-seconds (for example 40°26′47″N).")]
    [InlineData("40°60′", "The coordinate is out of range. Degrees must be between 0 and 180 (0 and 90 for N/S), and minutes and seconds must be less than 60.")]
    [InlineData("-40.5N", "The hemisphere letter cannot be combined with a sign or another hemisphere. Use N, S, E or W.")]
    [InlineData("40°26.5′47″", "The input is not valid. Enter decimal degrees (for example 40.446389) or degrees-minutes-seconds (for example 40°26′47″N).")]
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
        _inputText.Text("abc");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _inputText.Text("40.446389");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("Decimal degrees: 40.446389");

        _inputText.Text("abc");

        _infoBar.IsOpened.Should().BeTrue();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("40.446389");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}