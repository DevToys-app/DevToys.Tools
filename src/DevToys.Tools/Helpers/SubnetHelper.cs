using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using DevToys.Tools.Models;

namespace DevToys.Tools.Helpers;

internal static class SubnetHelper
{
    internal enum SubnetParseError
    {
        None,
        Empty,
        InvalidFormat,
        InvalidAddress,
        InvalidPrefixLength,
        InvalidSubnetMask
    }

    private const int IPv4AddressBitLength = 32;
    private const int IPv6AddressBitLength = 128;

    internal static SubnetParseError TryCalculate(string? input, out SubnetCalculationResult? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return SubnetParseError.Empty;
        }

        string[] parts = input.Trim().Replace('/', ' ').Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is 0 or > 2)
        {
            return SubnetParseError.InvalidFormat;
        }

        if (!TryParseAddress(parts[0], out IPAddress? address, out bool isIPv6))
        {
            return SubnetParseError.InvalidAddress;
        }

        int bitLength = isIPv6 ? IPv6AddressBitLength : IPv4AddressBitLength;
        int prefixLength = bitLength;

        if (parts.Length == 2)
        {
            string suffix = parts[1];
            if (suffix.Contains('.'))
            {
                if (isIPv6 || !TryParseIPv4(suffix, out byte[]? parsedMaskBytes) || !TryGetPrefixLengthFromMask(parsedMaskBytes, out prefixLength))
                {
                    return SubnetParseError.InvalidSubnetMask;
                }
            }
            else if (!IsDigitsOnly(suffix))
            {
                return SubnetParseError.InvalidFormat;
            }
            else if (!int.TryParse(suffix, NumberStyles.None, CultureInfo.InvariantCulture, out prefixLength)
                || prefixLength < 0
                || prefixLength > bitLength)
            {
                return SubnetParseError.InvalidPrefixLength;
            }
        }

        byte[] addressBytes = address!.GetAddressBytes();
        byte[] maskBytes = CreateMaskBytes(bitLength, prefixLength);
        byte[] wildcardBytes = new byte[addressBytes.Length];
        byte[] networkBytes = new byte[addressBytes.Length];
        byte[] lastBytes = new byte[addressBytes.Length];

        for (int i = 0; i < addressBytes.Length; i++)
        {
            wildcardBytes[i] = (byte)~maskBytes[i];
            networkBytes[i] = (byte)(addressBytes[i] & maskBytes[i]);
            lastBytes[i] = (byte)(networkBytes[i] | wildcardBytes[i]);
        }

        string addressText = new IPAddress(addressBytes).ToString();
        string networkAddress = new IPAddress(networkBytes).ToString();
        string lastAddress = new IPAddress(lastBytes).ToString();
        string subnetMask = new IPAddress(maskBytes).ToString();
        string wildcardMask = new IPAddress(wildcardBytes).ToString();

        string totalAddresses;
        string? firstUsableHost = null;
        string? lastUsableHost = null;
        string? usableHosts = null;

        if (isIPv6)
        {
            totalAddresses = BigInteger.Pow(2, IPv6AddressBitLength - prefixLength).ToString(CultureInfo.InvariantCulture);
        }
        else
        {
            long total = 1L << (IPv4AddressBitLength - prefixLength);
            totalAddresses = total.ToString(CultureInfo.InvariantCulture);

            long usable;
            if (prefixLength <= 30)
            {
                firstUsableHost = new IPAddress(AddToAddress(networkBytes, 1)).ToString();
                lastUsableHost = new IPAddress(AddToAddress(lastBytes, -1)).ToString();
                usable = total - 2;
            }
            else if (prefixLength == 31)
            {
                // RFC 3021: both addresses of a /31 point-to-point link are usable.
                firstUsableHost = networkAddress;
                lastUsableHost = lastAddress;
                usable = 2;
            }
            else
            {
                firstUsableHost = addressText;
                lastUsableHost = addressText;
                usable = 1;
            }

            usableHosts = usable.ToString(CultureInfo.InvariantCulture);
        }

        result = new SubnetCalculationResult(
            Address: addressText,
            PrefixLength: prefixLength,
            IsIPv6: isIPv6,
            NetworkAddress: networkAddress,
            LastAddress: lastAddress,
            SubnetMask: subnetMask,
            WildcardMask: wildcardMask,
            FirstUsableHost: firstUsableHost,
            LastUsableHost: lastUsableHost,
            TotalAddresses: totalAddresses,
            UsableHosts: usableHosts);

        return SubnetParseError.None;
    }

    private static bool TryParseAddress(string text, out IPAddress? address, out bool isIPv6)
    {
        address = null;
        isIPv6 = false;

        if (text.Contains(':'))
        {
            // Reject IPv6 zone identifiers such as fe80::1%1.
            if (text.Contains('%')
                || !IPAddress.TryParse(text, out IPAddress? parsed)
                || parsed.AddressFamily != AddressFamily.InterNetworkV6)
            {
                return false;
            }

            address = parsed;
            isIPv6 = true;
            return true;
        }

        if (TryParseIPv4(text, out byte[]? bytes))
        {
            address = new IPAddress(bytes);
            return true;
        }

        return false;
    }

    private static bool TryParseIPv4(string text, out byte[] bytes)
    {
        bytes = new byte[4];
        string[] segments = text.Split('.');
        if (segments.Length != 4)
        {
            return false;
        }

        for (int i = 0; i < segments.Length; i++)
        {
            string segment = segments[i];
            if (segment.Length is 0 or > 3 || !IsDigitsOnly(segment))
            {
                return false;
            }

            if (segment.Length > 1 && segment[0] == '0')
            {
                // Reject octal-like notations such as 192.168.01.1.
                return false;
            }

            if (!byte.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out bytes[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryGetPrefixLengthFromMask(byte[] maskBytes, out int prefixLength)
    {
        uint mask = 0;
        foreach (byte b in maskBytes)
        {
            mask = (mask << 8) | b;
        }

        uint wildcard = ~mask;
        if ((wildcard & (wildcard + 1)) != 0)
        {
            prefixLength = 0;
            return false;
        }

        prefixLength = 0;
        while (mask != 0)
        {
            mask &= mask - 1;
            prefixLength++;
        }

        return true;
    }

    private static byte[] CreateMaskBytes(int bitLength, int prefixLength)
    {
        byte[] maskBytes = new byte[bitLength / 8];
        int fullBytes = prefixLength / 8;
        int remainingBits = prefixLength % 8;

        for (int i = 0; i < fullBytes; i++)
        {
            maskBytes[i] = 0xFF;
        }

        if (remainingBits > 0)
        {
            maskBytes[fullBytes] = (byte)(0xFF << (8 - remainingBits));
        }

        return maskBytes;
    }

    private static byte[] AddToAddress(byte[] addressBytes, int delta)
    {
        byte[] result = (byte[])addressBytes.Clone();

        for (int i = result.Length - 1; i >= 0 && delta != 0; i--)
        {
            int sum = result[i] + delta;
            if (sum is < 0 or > 0xFF)
            {
                result[i] = (byte)sum;
                delta = sum < 0 ? -1 : 1;
            }
            else
            {
                result[i] = (byte)sum;
                delta = 0;
            }
        }

        return result;
    }

    private static bool IsDigitsOnly(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        foreach (char c in text)
        {
            if (c is < '0' or > '9')
            {
                return false;
            }
        }

        return true;
    }
}
