using DevToys.Tools.Tools.Converters.Subnet;

namespace DevToys.Tools.UnitTests.Tools.Converters;

public sealed class SubnetCalculatorGuiToolTests : TestBase
{
    private readonly SubnetCalculatorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISingleLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public SubnetCalculatorGuiToolTests()
    {
        _tool = new SubnetCalculatorGuiTool();

        _toolView = _tool.View;

        _inputText = (IUISingleLineTextInput)_toolView.GetChildElementById("subnet-calculator-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("subnet-calculator-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("subnet-calculator-info-bar");
    }

    [Fact]
    public void CalculateIPv4()
    {
        _inputText.Text("192.168.1.10/24");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Address: 192.168.1.10/24" + Environment.NewLine +
            "Network address: 192.168.1.0" + Environment.NewLine +
            "Broadcast address: 192.168.1.255" + Environment.NewLine +
            "Subnet mask: 255.255.255.0" + Environment.NewLine +
            "Wildcard mask: 0.0.0.255" + Environment.NewLine +
            "First usable host: 192.168.1.1" + Environment.NewLine +
            "Last usable host: 192.168.1.254" + Environment.NewLine +
            "Total addresses: 256" + Environment.NewLine +
            "Usable hosts: 254");
    }

    [Fact]
    public void CalculateIPv4FromSubnetMask()
    {
        _inputText.Text("172.16.5.4 255.255.0.0");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Address: 172.16.5.4/16" + Environment.NewLine +
            "Network address: 172.16.0.0" + Environment.NewLine +
            "Broadcast address: 172.16.255.255" + Environment.NewLine +
            "Subnet mask: 255.255.0.0" + Environment.NewLine +
            "Wildcard mask: 0.0.255.255" + Environment.NewLine +
            "First usable host: 172.16.0.1" + Environment.NewLine +
            "Last usable host: 172.16.255.254" + Environment.NewLine +
            "Total addresses: 65536" + Environment.NewLine +
            "Usable hosts: 65534");
    }

    [Fact]
    public void CalculateIPv6()
    {
        _inputText.Text("2001:db8::1/64");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "Address: 2001:db8::1/64" + Environment.NewLine +
            "Network address: 2001:db8::" + Environment.NewLine +
            "Last address: 2001:db8::ffff:ffff:ffff:ffff" + Environment.NewLine +
            "Subnet mask: ffff:ffff:ffff:ffff::" + Environment.NewLine +
            "Wildcard mask: ::ffff:ffff:ffff:ffff" + Environment.NewLine +
            "Total addresses: 18446744073709551616");
    }

    [Theory]
    [InlineData("192.168.1.10/33")]
    [InlineData("192.168.1.10/255.0.255.0")]
    [InlineData("not-an-ip")]
    public void ShowErrorForInvalidInput(string input)
    {
        _infoBar.IsOpened.Should().BeFalse();

        _inputText.Text(input);

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);
        _infoBar.Title.Should().Be("Invalid input");
        _infoBar.Description.Should().NotBeNullOrEmpty();
        _outputText.Text.Should().Be(string.Empty);
    }

    [Fact]
    public void CloseErrorWhenInputBecomesValid()
    {
        _inputText.Text("192.168.1.10/33");

        _infoBar.IsOpened.Should().BeTrue();
        _infoBar.Severity.Should().Be(UIInfoBarSeverity.Error);

        _inputText.Text("192.168.1.10/24");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Contain("Network address: 192.168.1.0");

        _inputText.Text("192.168.1.10/33");

        _infoBar.IsOpened.Should().BeTrue();
    }

    [Fact]
    public void ClearOutputWhenInputIsEmptied()
    {
        _inputText.Text("192.168.1.10/24");
        _outputText.Text.Should().NotBeEmpty();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(string.Empty);
    }
}
