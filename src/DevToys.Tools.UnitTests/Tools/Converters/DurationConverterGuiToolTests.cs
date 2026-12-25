using DevToys.Tools.Tools.Converters.Duration;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class DurationConverterGuiToolTests : TestBase
{
    private readonly DurationConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public DurationConverterGuiToolTests()
    {
        _tool = new DurationConverterGuiTool();

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("duration-converter-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("duration-converter-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("duration-converter-info-bar");
    }

    [Fact]
    public void ShowUnitsForUnitCombination()
    {
        _inputText.Text("1h 30m");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Milliseconds: 5400000" + Environment.NewLine +
            "Seconds: 5400" + Environment.NewLine +
            "Minutes: 90" + Environment.NewLine +
            "Hours: 1.5" + Environment.NewLine +
            "Days: 0.0625" + Environment.NewLine +
            "Weeks: 0.008928571429" + Environment.NewLine +
            "Months: 0.002083333333" + Environment.NewLine +
            "Years: 0.0001712328767" + Environment.NewLine +
            "ISO 8601: PT1H30M");
    }

    [Fact]
    public void ShowUnitsForIso8601Input()
    {
        _inputText.Text("PT1H30M");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Milliseconds: 5400000" + Environment.NewLine +
            "Seconds: 5400" + Environment.NewLine +
            "Minutes: 90" + Environment.NewLine +
            "Hours: 1.5" + Environment.NewLine +
            "Days: 0.0625" + Environment.NewLine +
            "Weeks: 0.008928571429" + Environment.NewLine +
            "Months: 0.002083333333" + Environment.NewLine +
            "Years: 0.0001712328767" + Environment.NewLine +
            "ISO 8601: PT1H30M");
    }

    [Fact]
    public void ShowUnitsForCompoundDuration()
    {
        _inputText.Text("2 days 4 hours 30 minutes");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Milliseconds: 189000000" + Environment.NewLine +
            "Seconds: 189000" + Environment.NewLine +
            "Minutes: 3150" + Environment.NewLine +
            "Hours: 52.5" + Environment.NewLine +
            "Days: 2.1875" + Environment.NewLine +
            "Weeks: 0.3125" + Environment.NewLine +
            "Months: 0.07291666667" + Environment.NewLine +
            "Years: 0.005993150685" + Environment.NewLine +
            "ISO 8601: P2DT4H30M");
    }

    [Fact]
    public void ShowUnitsForOneDay()
    {
        _inputText.Text("P1D");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Milliseconds: 86400000" + Environment.NewLine +
            "Seconds: 86400" + Environment.NewLine +
            "Minutes: 1440" + Environment.NewLine +
            "Hours: 24" + Environment.NewLine +
            "Days: 1" + Environment.NewLine +
            "Weeks: 0.1428571429" + Environment.NewLine +
            "Months: 0.03333333333" + Environment.NewLine +
            "Years: 0.002739726027" + Environment.NewLine +
            "ISO 8601: P1D");
    }

    [Fact]
    public void ShowNegativeUnits()
    {
        _inputText.Text("-1h");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("Milliseconds: -3600000" + Environment.NewLine);
        _outputText.Text.Should().Contain("Minutes: -60" + Environment.NewLine);
        _outputText.Text.Should().Contain("Hours: -1" + Environment.NewLine);
        _outputText.Text.Should().EndWith("ISO 8601: -PT1H");
    }

    [Theory]
    [InlineData("abc", "The input is not a valid duration. Use a combination of units (for example 1h 30m, 2 days 4 hours, 500ms) or an ISO 8601 duration (for example PT1H30M).")]
    [InlineData("P", "The input is not a valid duration. Use a combination of units (for example 1h 30m, 2 days 4 hours, 500ms) or an ISO 8601 duration (for example PT1H30M).")]
    [InlineData("PT1H2D", "The input is not a valid duration. Use a combination of units (for example 1h 30m, 2 days 4 hours, 500ms) or an ISO 8601 duration (for example PT1H30M).")]
    [InlineData("1h 2", "Unknown or missing unit. Supported units: ms, s, min, h, d, w, mo, y or their full names (milliseconds, seconds, minutes, hours, days, weeks, months, years).")]
    [InlineData("5x", "Unknown or missing unit. Supported units: ms, s, min, h, d, w, mo, y or their full names (milliseconds, seconds, minutes, hours, days, weeks, months, years).")]
    [InlineData("10001 years", "The duration is too large. The maximum supported duration is 10000 years.")]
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

        _inputText.Text("1h");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("Hours: 1");

        _inputText.Text("abc");

        _infoBar.IsOpened.Should().BeTrue();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("1h");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}
