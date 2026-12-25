namespace DevToys.Tools.Models;

internal sealed record SubnetCalculationResult(
    string Address,
    int PrefixLength,
    bool IsIPv6,
    string NetworkAddress,
    string LastAddress,
    string SubnetMask,
    string WildcardMask,
    string? FirstUsableHost,
    string? LastUsableHost,
    string TotalAddresses,
    string? UsableHosts);
