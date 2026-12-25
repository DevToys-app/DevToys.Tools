using System.Text;
using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.Tools.Converters.Subnet;

[Export(typeof(IGuiTool))]
[Name("SubnetCalculator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '\uEE22',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(DevToysToolsResourceManagerAssemblyIdentifier),
    ResourceManagerBaseName = "DevToys.Tools.Tools.Converters.Subnet.SubnetCalculator",
    ShortDisplayTitleResourceName = nameof(SubnetCalculator.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(SubnetCalculator.LongDisplayTitle),
    DescriptionResourceName = nameof(SubnetCalculator.Description),
    AccessibleNameResourceName = nameof(SubnetCalculator.AccessibleName),
    SearchKeywordsResourceName = nameof(SubnetCalculator.SearchKeywords))]
internal sealed class SubnetCalculatorGuiTool : IGuiTool
{
    private enum GridRow
    {
        Input,
        Output
    }

    private enum GridColumn
    {
        Stretch
    }

    private readonly IUISingleLineTextInput _inputText = SingleLineTextInput("subnet-calculator-input");
    private readonly IUIInfoBar _infoBar = InfoBar("subnet-calculator-info-bar");
    private readonly IUIMultiLineTextInput _outputText = MultiLineTextInput("subnet-calculator-output");

    public UIToolView View
        => new(
            isScrollable: true,
            Grid()
                .ColumnLargeSpacing()
                .RowLargeSpacing()
                .Rows(
                    (GridRow.Input, Auto),
                    (GridRow.Output, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Columns(
                    (GridColumn.Stretch, new UIGridLength(1, UIGridUnitType.Fraction)))
                .Cells(
                    Cell(
                        GridRow.Input,
                        GridColumn.Stretch,
                        Stack()
                            .Vertical()
                            .SmallSpacing()
                            .WithChildren(
                                _inputText
                                    .Title(SubnetCalculator.InputTitle)
                                    .OnTextChanged(OnInputTextChanged),
                                _infoBar
                                    .NonClosable()
                                    .Title(SubnetCalculator.InvalidInputTitle)
                                    .Error())),
                    Cell(
                        GridRow.Output,
                        GridColumn.Stretch,
                        _outputText
                            .Title(SubnetCalculator.OutputTitle)
                            .ReadOnly()
                            .Extendable())));

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
    }

    private void OnInputTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _infoBar.Close();
            _outputText.Text(string.Empty);
            return;
        }

        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate(value, out SubnetCalculationResult? result);

        if (error != SubnetHelper.SubnetParseError.None || result is null)
        {
            _infoBar.Description(GetErrorMessage(error));
            _infoBar.Open();
            _outputText.Text(string.Empty);
            return;
        }

        _infoBar.Close();
        _outputText.Text(BuildOutput(result));
    }

    private static string GetErrorMessage(SubnetHelper.SubnetParseError error)
    {
        return error switch
        {
            SubnetHelper.SubnetParseError.InvalidAddress => SubnetCalculator.InvalidAddressMessage,
            SubnetHelper.SubnetParseError.InvalidPrefixLength => SubnetCalculator.InvalidPrefixLengthMessage,
            SubnetHelper.SubnetParseError.InvalidSubnetMask => SubnetCalculator.InvalidSubnetMaskMessage,
            _ => SubnetCalculator.InvalidFormatMessage
        };
    }

    private static string BuildOutput(SubnetCalculationResult result)
    {
        StringBuilder builder = new();

        AppendLine(builder, SubnetCalculator.AddressLabel, $"{result.Address}/{result.PrefixLength}");
        AppendLine(builder, SubnetCalculator.NetworkAddressLabel, result.NetworkAddress);
        AppendLine(builder, result.IsIPv6 ? SubnetCalculator.LastAddressLabel : SubnetCalculator.BroadcastAddressLabel, result.LastAddress);
        AppendLine(builder, SubnetCalculator.SubnetMaskLabel, result.SubnetMask);
        AppendLine(builder, SubnetCalculator.WildcardMaskLabel, result.WildcardMask);

        if (!result.IsIPv6)
        {
            AppendLine(builder, SubnetCalculator.FirstUsableHostLabel, result.FirstUsableHost);
            AppendLine(builder, SubnetCalculator.LastUsableHostLabel, result.LastUsableHost);
        }

        AppendLine(builder, SubnetCalculator.TotalAddressesLabel, result.TotalAddresses);

        if (!result.IsIPv6)
        {
            AppendLine(builder, SubnetCalculator.UsableHostsLabel, result.UsableHosts);
        }

        return builder.ToString();
    }

    private static void AppendLine(StringBuilder builder, string label, string? value)
    {
        if (builder.Length > 0)
        {
            builder.Append(Environment.NewLine);
        }

        builder.Append(label).Append(": ").Append(value);
    }
}
