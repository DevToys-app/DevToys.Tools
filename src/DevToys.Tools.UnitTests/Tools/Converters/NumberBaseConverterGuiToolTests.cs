using System.Globalization;
using DevToys.Tools.Models.NumberBase;
using DevToys.Tools.Tools.Converters.NumberBase;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class NumberBaseConverterGuiToolTests : TestBase
{
    private const string FormatSettingId = "number-base-format-setting";
    private const string AdvancedModeSettingId = "number-base-advanced-mode-setting";
    private const string InfoBarId = "number-base-info-bar";
    private const string InputDictionaryId = "number-base-input-dictionary-select";
    private const string OutputDictionaryId = "number-base-output-dictionary-select";
    private const string InputCustomFormatId = "number-base-input-custom-format";
    private const string InputTextId = "number-base-input-text";
    private const string OutputTextId = "number-base-output-text";

    private readonly MockISettingsProvider _settingsProvider;
    private readonly NumberBaseConverterGuiTool _tool;

    public NumberBaseConverterGuiToolTests()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        _settingsProvider = new MockISettingsProvider();
        _tool = new NumberBaseConverterGuiTool(_settingsProvider);
    }

    [Fact]
    public void AdvancedModeIsDisabledByDefault()
    {
        UIToolView view = _tool.View;

        GetSwitch(view, AdvancedModeSettingId).IsOn.Should().BeFalse();
        view.GetChildElementById(InputDictionaryId).Should().BeNull();
    }

    [Fact]
    public void AdvancedModeDictionaryListsContainBuiltInBases()
    {
        UIToolView view = EnableAdvancedMode();

        IUISelectDropDownList inputDictionaries = GetDropDownList(view, InputDictionaryId);
        IUISelectDropDownList outputDictionaries = GetDropDownList(view, OutputDictionaryId);

        inputDictionaries.Items.Select(item => item.Text).Should().Equal(
            "RFC-4648 Base16",
            "RFC-4648 Base32",
            "RFC-4648 Base32 Extended Hex",
            "RFC-4648 Base64",
            "RFC-4648 Base64 Url Encode",
            "Binary",
            "Octal",
            "Decimal",
            "Custom format");
        outputDictionaries.Items.Select(item => item.Text).Should().Equal(
            "RFC-4648 Base16",
            "RFC-4648 Base32",
            "RFC-4648 Base32 Extended Hex",
            "RFC-4648 Base64",
            "RFC-4648 Base64 Url Encode",
            "Binary",
            "Octal",
            "Decimal",
            "Custom format");

        // The default selection must stay unchanged.
        inputDictionaries.SelectedItem.Text.Should().Be("RFC-4648 Base16");
        outputDictionaries.SelectedItem.Text.Should().Be("RFC-4648 Base16");

        inputDictionaries.Items[5].Value.Should().BeOfType<UnsignedBinary>();
        inputDictionaries.Items[6].Value.Should().BeOfType<UnsignedOctal>();
        inputDictionaries.Items[7].Value.Should().BeOfType<UnsignedDecimal>();
    }

    [Theory]
    [InlineData("Binary", "0", "Decimal", true, "0")]
    [InlineData("Binary", "1010", "Decimal", true, "10")]
    [InlineData("Binary", "1010 1010", "Decimal", true, "170")]
    [InlineData("Binary", "1111 1111", "Decimal", true, "255")]
    [InlineData("Binary", "11000011010100000", "Decimal", true, "10 0000")]
    [InlineData("Binary", "1111", "Octal", true, "17")]
    [InlineData("Binary", "11111111", "Octal", true, "377")]
    [InlineData("Binary", "1111 1111 1111 1111 1111 1111 1111 1111", "Decimal", true, "42 9496 7295")]
    [InlineData("Octal", "777", "Decimal", true, "511")]
    [InlineData("Octal", "17", "Binary", true, "1111")]
    [InlineData("Octal", "4435274", "Decimal", true, "119 4684")]
    [InlineData("Decimal", "255", "Binary", true, "1111 1111")]
    [InlineData("Decimal", "170", "Binary", true, "1010 1010")]
    [InlineData("Decimal", "100000", "Binary", true, "1 1000 0110 1010 0000")]
    [InlineData("Decimal", "1194684", "Binary", true, "1 0010 0011 1010 1011 1100")]
    [InlineData("Decimal", "1194684", "Octal", true, "443 5274")]
    [InlineData("Decimal", "4294967295", "Binary", true, "1111 1111 1111 1111 1111 1111 1111 1111")]
    [InlineData("Decimal", "0", "Octal", true, "0")]
    [InlineData("Decimal", "255", "Binary", false, "11111111")]
    [InlineData("Binary", "11111111", "Decimal", false, "255")]
    [InlineData("Binary", "10101010", "Decimal", false, "170")]
    [InlineData("Decimal", "1194684", "Octal", false, "4435274")]
    public void ConvertWithBuiltInDictionaries(
        string inputDictionary,
        string inputText,
        string outputDictionary,
        bool format,
        string expectedOutput)
    {
        UIToolView view = EnableAdvancedMode();
        if (!format)
        {
            GetSwitch(view, FormatSettingId).Off();
        }

        SelectDictionary(GetDropDownList(view, InputDictionaryId), inputDictionary);
        SelectDictionary(GetDropDownList(view, OutputDictionaryId), outputDictionary);
        GetSingleLineTextInput(view, InputTextId).Text(inputText);

        GetInfoBar(view).IsOpened.Should().BeFalse();
        GetSingleLineTextInput(view, OutputTextId).Text.Should().Be(expectedOutput);
    }

    [Fact]
    public void ConvertWithBuiltInInputDictionaryAndRfc4648OutputDictionary()
    {
        UIToolView view = EnableAdvancedMode();

        SelectDictionary(GetDropDownList(view, InputDictionaryId), "Binary");
        SelectDictionary(GetDropDownList(view, OutputDictionaryId), "RFC-4648 Base16");
        GetSingleLineTextInput(view, InputTextId).Text("11111111");

        GetSingleLineTextInput(view, OutputTextId).Text.Should().Be("FF");
    }

    [Fact]
    public void ShowErrorForInvalidCharacterWithBuiltInDictionary()
    {
        UIToolView view = EnableAdvancedMode();
        SelectDictionary(GetDropDownList(view, InputDictionaryId), "Binary");
        SelectDictionary(GetDropDownList(view, OutputDictionaryId), "Decimal");
        IUISingleLineTextInput input = GetSingleLineTextInput(view, InputTextId);
        IUISingleLineTextInput output = GetSingleLineTextInput(view, OutputTextId);
        IUIInfoBar infoBar = GetInfoBar(view);

        input.Text("10102");

        infoBar.IsOpened.Should().BeTrue();
        infoBar.Title.Should().Be("The current Binary value isn't valid");
        output.Text.Should().BeEmpty();

        input.Text("1010");

        infoBar.IsOpened.Should().BeFalse();
        output.Text.Should().Be("10");
    }

    [Fact]
    public void ShowErrorWhenBuiltInDictionaryValueOverflows()
    {
        UIToolView view = EnableAdvancedMode();
        SelectDictionary(GetDropDownList(view, InputDictionaryId), "Binary");
        SelectDictionary(GetDropDownList(view, OutputDictionaryId), "Decimal");
        IUISingleLineTextInput input = GetSingleLineTextInput(view, InputTextId);
        IUIInfoBar infoBar = GetInfoBar(view);

        input.Text(new string('1', 70));

        infoBar.IsOpened.Should().BeTrue();
        infoBar.Title.Should().Be("The current Binary value cannot be converted as it exceeds the maximum value (9223372036854775807)");
        GetSingleLineTextInput(view, OutputTextId).Text.Should().BeEmpty();
    }

    [Fact]
    public void CustomFormatStillWorksNextToBuiltInDictionaries()
    {
        UIToolView view = EnableAdvancedMode();
        SelectDictionary(GetDropDownList(view, InputDictionaryId), "Custom format");
        SelectDictionary(GetDropDownList(view, OutputDictionaryId), "Decimal");

        GetSingleLineTextInput(view, InputCustomFormatId).Text("ab");
        GetSingleLineTextInput(view, InputTextId).Text("abab");

        GetInfoBar(view).IsOpened.Should().BeFalse();
        GetSingleLineTextInput(view, OutputTextId).Text.Should().Be("5");
    }

    private UIToolView EnableAdvancedMode()
    {
        UIToolView view = _tool.View;
        GetSwitch(view, AdvancedModeSettingId).On();
        return _tool.View;
    }

    private static IUISwitch GetSwitch(UIToolView view, string id)
        => (IUISwitch)((IUISetting)view.GetChildElementById(id)).InteractiveElement;

    private static IUISelectDropDownList GetDropDownList(UIToolView view, string id)
        => (IUISelectDropDownList)view.GetChildElementById(id);

    private static IUISingleLineTextInput GetSingleLineTextInput(UIToolView view, string id)
        => (IUISingleLineTextInput)view.GetChildElementById(id);

    private static IUIInfoBar GetInfoBar(UIToolView view)
        => (IUIInfoBar)view.GetChildElementById(InfoBarId);

    private static void SelectDictionary(IUISelectDropDownList dropDownList, string dictionaryName)
    {
        int index = Array.FindIndex(dropDownList.Items, item => string.Equals(item.Text, dictionaryName, StringComparison.Ordinal));
        index.Should().BeGreaterThan(-1, $"'{dictionaryName}' should be listed in the dictionary drop down list");
        dropDownList.Select(index);
    }
}
