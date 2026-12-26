using System.Text.RegularExpressions;
using DevToys.Tools.Tools.Generators.Ulid;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public sealed class UlidGeneratorGuiToolTests : TestBase
{
    private const string CanonicalExample = "01ARZ3NDEKTSV4RRFFQ69G5FAV";
    private const string UlidPattern = "^[0-7][0-9A-HJKMNP-TV-Z]{25}$";

    private readonly MockISettingsProvider _settingsProvider = new();
    private readonly UlidGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIButton _refreshButton;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUISingleLineTextInput _decodeInput;
    private readonly IUIInfoBar _decodeInfoBar;
    private readonly IUIMultiLineTextInput _decodeOutput;
    private readonly IUISetting _countSetting;
    private readonly IUINumberInput _countInput;

    public UlidGeneratorGuiToolTests()
    {
        _tool = new UlidGeneratorGuiTool(_settingsProvider);
        _toolView = _tool.View;

        _refreshButton = (IUIButton)_toolView.GetChildElementById("ulid-generator-refresh-button");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("ulid-generator-output");
        _decodeInput = (IUISingleLineTextInput)_toolView.GetChildElementById("ulid-generator-decode-input");
        _decodeInfoBar = (IUIInfoBar)_toolView.GetChildElementById("ulid-generator-decode-info-bar");
        _decodeOutput = (IUIMultiLineTextInput)_toolView.GetChildElementById("ulid-generator-decode-output");
        _countSetting = (IUISetting)_toolView.GetChildElementById("ulid-generator-count-setting");
        _countInput = (IUINumberInput)_countSetting.InteractiveElement;
    }

    [Fact]
    public void GenerateSingleUlidByDefault()
    {
        _countInput.Min.Should().Be(1);
        _countInput.Max.Should().Be(1000);
        _countInput.Value.Should().Be(1);

        string[] lines = _outputText.Text.Split(Environment.NewLine);
        lines.Should().HaveCount(1);
        Regex.IsMatch(lines[0], UlidPattern).Should().BeTrue();
        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().BeEmpty();
    }

    [Fact]
    public void ChangingCountGeneratesMultipleUlids()
    {
        _countInput.Text("5");

        string[] lines = _outputText.Text.Split(Environment.NewLine);
        lines.Should().HaveCount(5);
        lines.Should().OnlyHaveUniqueItems();
        foreach (string line in lines)
        {
            Regex.IsMatch(line, UlidPattern).Should().BeTrue();
        }

        var reopenedTool = new UlidGeneratorGuiTool(_settingsProvider);
        var reopenedView = reopenedTool.View;
        var reopenedOutput = (IUIMultiLineTextInput)reopenedView.GetChildElementById("ulid-generator-output");
        reopenedOutput.Text.Split(Environment.NewLine).Should().HaveCount(5);
    }

    [Fact]
    public async Task RefreshButtonGeneratesNewUlids()
    {
        string first = _outputText.Text;
        Regex.IsMatch(first, UlidPattern).Should().BeTrue();

        await _refreshButton.OnClickAction!.Invoke();

        string second = _outputText.Text;
        Regex.IsMatch(second, UlidPattern).Should().BeTrue();
        second.Should().NotBe(first);
    }

    [Fact]
    public void DecodeCanonicalExample()
    {
        _decodeInput.Text(CanonicalExample);

        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().Be(
            "Timestamp (Unix ms): 1469922850259" + Environment.NewLine +
            "Timestamp (UTC): 2016-07-30 23:54:10.259 UTC" + Environment.NewLine +
            "Timestamp (ISO 8601): 2016-07-30T23:54:10.259Z" + Environment.NewLine +
            "Randomness (Base32): TSV4RRFFQ69G5FAV" + Environment.NewLine +
            "Randomness (Hex): D6764C61EFB99302BD5B");
    }

    [Fact]
    public void DecodeLowercaseUlid()
    {
        _decodeInput.Text("01arz3ndektsv4rrffq69g5fav");

        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().Contain("Timestamp (Unix ms): 1469922850259");
        _decodeOutput.Text.Should().Contain("Randomness (Base32): TSV4RRFFQ69G5FAV");
    }

    [Fact]
    public void DecodeUlidWithTimestampAfterYear9999()
    {
        _decodeInput.Text("7ZZZZZZZZZZZZZZZZZZZZZZZZZ");

        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().Be(
            "Timestamp (Unix ms): 281474976710655" + Environment.NewLine +
            "Timestamp (UTC): Out of range" + Environment.NewLine +
            "Timestamp (ISO 8601): Out of range" + Environment.NewLine +
            "Randomness (Base32): ZZZZZZZZZZZZZZZZ" + Environment.NewLine +
            "Randomness (Hex): FFFFFFFFFFFFFFFFFFFF");
    }

    [Theory]
    [InlineData("abc", "A ULID must be 26 characters long.")]
    [InlineData("01ARZ3NDEKTSU4RRFFQ69G5FAV", "The ULID contains an invalid character. Crockford's Base32 alphabet is 0123456789ABCDEFGHJKMNPQRSTVWXYZ.")]
    [InlineData("81ARZ3NDEKTSV4RRFFQ69G5FAV", "The ULID is too large. The first character must be between 0 and 7.")]
    public void ShowErrorForInvalidUlid(string input, string expectedDescription)
    {
        _decodeInfoBar.IsOpened.Should().BeFalse();

        _decodeInput.Text(input);

        _decodeInfoBar.IsOpened.Should().BeTrue();
        _decodeInfoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _decodeInfoBar.Title.Should().Be("Invalid ULID");
        _decodeInfoBar.Description.Should().Be(expectedDescription);
        _decodeOutput.Text.Should().BeEmpty();
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _decodeInput.Text("abc");

        _decodeInfoBar.IsOpened.Should().BeTrue();

        _decodeInput.Text(CanonicalExample);

        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().Contain("Timestamp (Unix ms): 1469922850259");

        _decodeInput.Text("abc");

        _decodeInfoBar.IsOpened.Should().BeTrue();
        _decodeOutput.Text.Should().BeEmpty();
    }

    [Fact]
    public void ClearDecodeResultWhenInputIsEmptied()
    {
        _decodeInput.Text(CanonicalExample);
        _decodeOutput.Text.Should().NotBeEmpty();

        _decodeInput.Text(string.Empty);

        _decodeInfoBar.IsOpened.Should().BeFalse();
        _decodeOutput.Text.Should().BeEmpty();
    }
}
