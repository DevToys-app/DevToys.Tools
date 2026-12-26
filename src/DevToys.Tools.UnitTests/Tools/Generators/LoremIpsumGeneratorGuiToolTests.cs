using DevToys.Tools.Helpers.LoremIpsum;
using DevToys.Tools.Tools.Generators.LoremIpsum;

namespace DevToys.Tools.UnitTests.Tools.Generators;

public class LoremIpsumGeneratorGuiToolTests : TestBase
{
    private readonly LoremIpsumGeneratorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUISelectDropDownList _typeDropDownList;
    private readonly IUINumberInput _lengthNumberInput;

    public LoremIpsumGeneratorGuiToolTests()
    {
        var settingsProvider = new MockISettingsProvider();
        _tool = new LoremIpsumGeneratorGuiTool(settingsProvider);
        _toolView = _tool.View;

        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("lorem-ipsum-output");
        var typeSetting = (IUISetting)_toolView.GetChildElementById("lorem-ipsum-type-setting");
        _typeDropDownList = (IUISelectDropDownList)typeSetting.InteractiveElement;
        _lengthNumberInput = (IUINumberInput)_toolView.GetChildElementById("lorem-ipsum-length-input");
    }

    [Fact(DisplayName = "Characters should be available as a type option")]
    public void CharactersShouldBeAvailableAsTypeOption()
    {
        _typeDropDownList.Items.Should().HaveCount(4);
        _typeDropDownList.Items[3].Value.Should().Be(Features.Characters);
        _typeDropDownList.Items[3].Text.ToString().Should().Be("Characters");
    }

    [Fact(DisplayName = "Selecting Characters should generate one character by default")]
    public void SelectingCharactersShouldGenerateOneCharacterByDefault()
    {
        _typeDropDownList.Select(3);

        _outputText.Text.Should().Be("l");
    }

    [Fact(DisplayName = "Selecting Characters with a length should generate the exact number of characters")]
    public void SelectingCharactersWithLengthShouldGenerateExactNumberOfCharacters()
    {
        _typeDropDownList.Select(3);
        _lengthNumberInput.Value(50);

        string expected = new LipsumGenerator(LipsumsCorpus.LoremIpsum).GenerateLipsum(50, Features.Characters);
        _outputText.Text.Should().Be(expected);
        _outputText.Text.Length.Should().Be(50);
        char.IsWhiteSpace(_outputText.Text[^1]).Should().BeFalse();
    }

    [Fact(DisplayName = "Setting the length before selecting Characters should generate that number of characters")]
    public void SettingLengthBeforeSelectingCharactersShouldGenerateRequestedLength()
    {
        _lengthNumberInput.Value(25);
        _typeDropDownList.Select(3);

        _outputText.Text.Length.Should().Be(25);
    }

    [Fact(DisplayName = "Switching from Characters back to Words should generate the requested number of words")]
    public void SwitchingFromCharactersBackToWordsShouldGenerateWords()
    {
        _lengthNumberInput.Value(10);
        _typeDropDownList.Select(3);
        _typeDropDownList.Select(0);

        _outputText.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Should().HaveCount(10);
    }
}
