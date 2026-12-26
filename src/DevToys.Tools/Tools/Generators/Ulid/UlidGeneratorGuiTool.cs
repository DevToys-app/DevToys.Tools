using System.Globalization;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Generators.Ulid;

[Export(typeof(IGuiTool))]
[Name("UlidGenerator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uF77D',
    GroupName = PredefinedCommonToolGroupNames.Generators,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Generators.Ulid.UlidGenerator",
    ShortDisplayTitleResourceName = nameof(UlidGenerator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(UlidGenerator.LongDisplayTitle),
    DescriptionResourceName = nameof(UlidGenerator.Description),
    AccessibleNameResourceName = nameof(UlidGenerator.AccessibleName),
    SearchKeywordsResourceName = nameof(UlidGenerator.SearchKeywords))]
internal sealed class UlidGeneratorGuiTool : IGuiTool
{
    /// <summary>
    /// How many ULIDs should be generated at once.
    /// </summary>
    private static readonly SettingDefinition<int> generateCount
        = new(
            name: $"{nameof(UlidGeneratorGuiTool)}.{nameof(generateCount)}",
            defaultValue: 1);

    private enum GridColumn
    {
        Content
    }

    private enum GridRow
    {
        Configuration,
        Generated,
        Decode
    }

    private readonly ISettingsProvider _settingsProvider;
    private readonly IUIButton _refreshButton = Button("ulid-generator-refresh-button");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("ulid-generator-output");
    private readonly IUISingleLineTextInput _decodeInput = SingleLineTextInput("ulid-generator-decode-input");
    private readonly IUIInfoBar _decodeInfoBar = InfoBar("ulid-generator-decode-info-bar");
    private readonly IUIMultiLineTextInput _decodeOutput = MultiLineTextInput("ulid-generator-decode-output");

    [ImportingConstructor]
    public UlidGeneratorGuiTool(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;

        OnGenerateButtonClick();
    }

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Configuration, Auto),
                    (GridRow.Generated, new UIGridLength(1, UIGridUnitType.Fraction)),
                    (GridRow.Decode, Auto))
                .Columns(
                    (GridColumn.Content, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Configuration,
                        GridColumn.Content,
                        Stack()
                            .Vertical()
                            .WithChildren(
                                Label()
                                    .Text(UlidGenerator.Configuration),
                                Setting("ulid-generator-count-setting")
                                    .Icon("FluentSystemIcons", '\uF57D')
                                    .Title(UlidGenerator.GenerateCountTitle)
                                    .Description(UlidGenerator.GenerateCountDescription)
                                    .InteractiveElement(
                                        NumberInput()
                                            .HideCommandBar()
                                            .Minimum(1)
                                            .Maximum(1000)
                                            .OnValueChanged(OnNumberOfUlidsToGenerateChanged)
                                            .Value(_settingsProvider.GetSetting(generateCount))))),
                    Cell(
                        GridRow.Generated,
                        GridColumn.Content,
                        _outputText
                            .Title(UlidGenerator.GeneratedOutputTitle)
                            .ReadOnly()
                            .Extendable()
                            .CommandBarExtraContent(
                                _refreshButton
                                    .Icon("FluentSystemIcons", '\uF13D')
                                    .Text(UlidGenerator.Refresh)
                                    .OnClick(OnGenerateButtonClick))),
                    Cell(
                        GridRow.Decode,
                        GridColumn.Content,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                _decodeInput
                                    .Title(UlidGenerator.DecodeInputTitle)
                                    .OnTextChanged(OnDecodeInputChanged),
                                _decodeInfoBar
                                    .NonClosable()
                                    .Title(UlidGenerator.InvalidUlidTitle)
                                    .Error(),
                                _decodeOutput
                                    .Title(UlidGenerator.DecodeOutputTitle)
                                    .ReadOnly()))));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnNumberOfUlidsToGenerateChanged(double value)
    {
        _settingsProvider.SetSetting(generateCount, (int)value);
        OnGenerateButtonClick();
    }

    private void OnGenerateButtonClick()
    {
        int count = Math.Clamp(_settingsProvider.GetSetting(generateCount), 1, 1000);
        string[] ulids = UlidHelper.Generate(count);
        _outputText.Text(string.Join(Environment.NewLine, ulids));
    }

    private void OnDecodeInputChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _decodeInfoBar.Close();
            _decodeOutput.Text(string.Empty);
            return;
        }

        UlidHelper.UlidDecodeError error = UlidHelper.TryDecode(value, out UlidDecodeResult? result);

        if (error != UlidHelper.UlidDecodeError.None || result is null)
        {
            _decodeInfoBar.Description(GetDecodeErrorMessage(error));
            _decodeInfoBar.Open();
            _decodeOutput.Text(string.Empty);
            return;
        }

        _decodeInfoBar.Close();
        _decodeOutput.Text(FormatDecodeResult(result));
    }

    private static string FormatDecodeResult(UlidDecodeResult result)
    {
        string timestampUtc;
        string timestampIso8601;

        if (result.TimestampUtc is null)
        {
            timestampUtc = UlidGenerator.TimestampOutOfRangeValue;
            timestampIso8601 = UlidGenerator.TimestampOutOfRangeValue;
        }
        else
        {
            DateTime utc = result.TimestampUtc.Value.UtcDateTime;
            timestampUtc = utc.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " UTC";
            timestampIso8601 = utc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        }

        return string.Join(
            Environment.NewLine,
            $"{UlidGenerator.TimestampMillisecondsLabel}: {result.TimestampMilliseconds}",
            $"{UlidGenerator.TimestampUtcLabel}: {timestampUtc}",
            $"{UlidGenerator.TimestampIso8601Label}: {timestampIso8601}",
            $"{UlidGenerator.RandomnessBase32Label}: {result.RandomnessBase32}",
            $"{UlidGenerator.RandomnessHexLabel}: {result.RandomnessHex}");
    }

    private static string GetDecodeErrorMessage(UlidHelper.UlidDecodeError error)
    {
        return error switch
        {
            UlidHelper.UlidDecodeError.InvalidCharacter => UlidGenerator.InvalidCharacterMessage,
            UlidHelper.UlidDecodeError.Overflow => UlidGenerator.OverflowMessage,
            _ => UlidGenerator.InvalidLengthMessage
        };
    }
}
