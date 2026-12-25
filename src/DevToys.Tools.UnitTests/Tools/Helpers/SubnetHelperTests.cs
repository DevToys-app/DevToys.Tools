using DevToys.Tools.Helpers;
using DevToys.Tools.Models;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public sealed class SubnetHelperTests
{
    [Fact]
    public void CalculateIPv4Slash24()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("192.168.1.10/24", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "192.168.1.10",
            PrefixLength: 24,
            IsIPv6: false,
            NetworkAddress: "192.168.1.0",
            LastAddress: "192.168.1.255",
            SubnetMask: "255.255.255.0",
            WildcardMask: "0.0.0.255",
            FirstUsableHost: "192.168.1.1",
            LastUsableHost: "192.168.1.254",
            TotalAddresses: "256",
            UsableHosts: "254"));
    }

    [Fact]
    public void CalculateIPv4Slash30()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("192.168.1.10/30", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "192.168.1.10",
            PrefixLength: 30,
            IsIPv6: false,
            NetworkAddress: "192.168.1.8",
            LastAddress: "192.168.1.11",
            SubnetMask: "255.255.255.252",
            WildcardMask: "0.0.0.3",
            FirstUsableHost: "192.168.1.9",
            LastUsableHost: "192.168.1.10",
            TotalAddresses: "4",
            UsableHosts: "2"));
    }

    [Fact]
    public void CalculateIPv4Slash31UsesRfc3021()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("192.168.1.10/31", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "192.168.1.10",
            PrefixLength: 31,
            IsIPv6: false,
            NetworkAddress: "192.168.1.10",
            LastAddress: "192.168.1.11",
            SubnetMask: "255.255.255.254",
            WildcardMask: "0.0.0.1",
            FirstUsableHost: "192.168.1.10",
            LastUsableHost: "192.168.1.11",
            TotalAddresses: "2",
            UsableHosts: "2"));
    }

    [Fact]
    public void CalculateIPv4Slash32()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("192.168.1.10/32", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "192.168.1.10",
            PrefixLength: 32,
            IsIPv6: false,
            NetworkAddress: "192.168.1.10",
            LastAddress: "192.168.1.10",
            SubnetMask: "255.255.255.255",
            WildcardMask: "0.0.0.0",
            FirstUsableHost: "192.168.1.10",
            LastUsableHost: "192.168.1.10",
            TotalAddresses: "1",
            UsableHosts: "1"));
    }

    [Fact]
    public void CalculateIPv4Slash0()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("10.0.0.1/0", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "10.0.0.1",
            PrefixLength: 0,
            IsIPv6: false,
            NetworkAddress: "0.0.0.0",
            LastAddress: "255.255.255.255",
            SubnetMask: "0.0.0.0",
            WildcardMask: "255.255.255.255",
            FirstUsableHost: "0.0.0.1",
            LastUsableHost: "255.255.255.254",
            TotalAddresses: "4294967296",
            UsableHosts: "4294967294"));
    }

    [Theory]
    [InlineData("10.0.0.5/255.255.255.0", 24, "10.0.0.0", "10.0.0.255", "255.255.255.0", "0.0.0.255")]
    [InlineData("172.16.5.4 255.255.0.0", 16, "172.16.0.0", "172.16.255.255", "255.255.0.0", "0.0.255.255")]
    [InlineData("192.168.1.10/255.255.255.255", 32, "192.168.1.10", "192.168.1.10", "255.255.255.255", "0.0.0.0")]
    [InlineData("10.0.0.1/0.0.0.0", 0, "0.0.0.0", "255.255.255.255", "0.0.0.0", "255.255.255.255")]
    [InlineData("192.168.1.10", 32, "192.168.1.10", "192.168.1.10", "255.255.255.255", "0.0.0.0")]
    [InlineData("  192.168.1.10 / 24  ", 24, "192.168.1.0", "192.168.1.255", "255.255.255.0", "0.0.0.255")]
    internal void CalculateIPv4FromSubnetMask(
        string input,
        int expectedPrefixLength,
        string expectedNetworkAddress,
        string expectedLastAddress,
        string expectedSubnetMask,
        string expectedWildcardMask)
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate(input, out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().NotBeNull();
        result.IsIPv6.Should().BeFalse();
        result.PrefixLength.Should().Be(expectedPrefixLength);
        result.NetworkAddress.Should().Be(expectedNetworkAddress);
        result.LastAddress.Should().Be(expectedLastAddress);
        result.SubnetMask.Should().Be(expectedSubnetMask);
        result.WildcardMask.Should().Be(expectedWildcardMask);
    }

    [Fact]
    public void CalculateIPv4Slash20()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("172.16.5.4/20", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "172.16.5.4",
            PrefixLength: 20,
            IsIPv6: false,
            NetworkAddress: "172.16.0.0",
            LastAddress: "172.16.15.255",
            SubnetMask: "255.255.240.0",
            WildcardMask: "0.0.15.255",
            FirstUsableHost: "172.16.0.1",
            LastUsableHost: "172.16.15.254",
            TotalAddresses: "4096",
            UsableHosts: "4094"));
    }

    [Fact]
    public void CalculateIPv6Slash64()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("2001:db8::1/64", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "2001:db8::1",
            PrefixLength: 64,
            IsIPv6: true,
            NetworkAddress: "2001:db8::",
            LastAddress: "2001:db8::ffff:ffff:ffff:ffff",
            SubnetMask: "ffff:ffff:ffff:ffff::",
            WildcardMask: "::ffff:ffff:ffff:ffff",
            FirstUsableHost: null,
            LastUsableHost: null,
            TotalAddresses: "18446744073709551616",
            UsableHosts: null));
    }

    [Fact]
    public void CalculateIPv6Slash128()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("2001:db8::1/128", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "2001:db8::1",
            PrefixLength: 128,
            IsIPv6: true,
            NetworkAddress: "2001:db8::1",
            LastAddress: "2001:db8::1",
            SubnetMask: "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff",
            WildcardMask: "::",
            FirstUsableHost: null,
            LastUsableHost: null,
            TotalAddresses: "1",
            UsableHosts: null));
    }

    [Fact]
    public void CalculateIPv6Slash0()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("::1/0", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "::1",
            PrefixLength: 0,
            IsIPv6: true,
            NetworkAddress: "::",
            LastAddress: "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff",
            SubnetMask: "::",
            WildcardMask: "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff",
            FirstUsableHost: null,
            LastUsableHost: null,
            TotalAddresses: "340282366920938463463374607431768211456",
            UsableHosts: null));
    }

    [Fact]
    public void CalculateIPv6WithoutPrefixAndCanonicalizeAddress()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate("2001:0DB8:0000:0000:0000:0000:0000:0001", out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.None);
        result.Should().Be(new SubnetCalculationResult(
            Address: "2001:db8::1",
            PrefixLength: 128,
            IsIPv6: true,
            NetworkAddress: "2001:db8::1",
            LastAddress: "2001:db8::1",
            SubnetMask: "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff",
            WildcardMask: "::",
            FirstUsableHost: null,
            LastUsableHost: null,
            TotalAddresses: "1",
            UsableHosts: null));
    }

    [Fact]
    public void ReportEmptyInputForNull()
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate(null, out SubnetCalculationResult result);

        error.Should().Be(SubnetHelper.SubnetParseError.Empty);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("", SubnetHelper.SubnetParseError.Empty)]
    [InlineData("   ", SubnetHelper.SubnetParseError.Empty)]
    [InlineData("not-an-ip", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("192.168.1", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("192.168.1.256/24", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("192.168.1.10.", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("192.168.01.1/24", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("192.168.1.10/24/16", SubnetHelper.SubnetParseError.InvalidFormat)]
    [InlineData("192.168.1.10/24 extra", SubnetHelper.SubnetParseError.InvalidFormat)]
    [InlineData("192.168.1.10/abc", SubnetHelper.SubnetParseError.InvalidFormat)]
    [InlineData("192.168.1.10/-1", SubnetHelper.SubnetParseError.InvalidFormat)]
    [InlineData("192.168.1.10/33", SubnetHelper.SubnetParseError.InvalidPrefixLength)]
    [InlineData("192.168.1.10/99999999999999999999", SubnetHelper.SubnetParseError.InvalidPrefixLength)]
    [InlineData("2001:db8::1/129", SubnetHelper.SubnetParseError.InvalidPrefixLength)]
    [InlineData("192.168.1.10/255.0.255.0", SubnetHelper.SubnetParseError.InvalidSubnetMask)]
    [InlineData("192.168.1.10/255.255.255.01", SubnetHelper.SubnetParseError.InvalidSubnetMask)]
    [InlineData("192.168.1.10/255.255.256.0", SubnetHelper.SubnetParseError.InvalidSubnetMask)]
    [InlineData("2001:db8::1/255.255.255.0", SubnetHelper.SubnetParseError.InvalidSubnetMask)]
    [InlineData("fe80::1%1/64", SubnetHelper.SubnetParseError.InvalidAddress)]
    [InlineData("1.2.3.4.5/24", SubnetHelper.SubnetParseError.InvalidAddress)]
    internal void ReportInvalidInput(string input, SubnetHelper.SubnetParseError expectedError)
    {
        SubnetHelper.SubnetParseError error = SubnetHelper.TryCalculate(input, out SubnetCalculationResult result);

        error.Should().Be(expectedError);
        result.Should().BeNull();
    }
}
