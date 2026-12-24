using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using DevToys.Tools.Tools.EncodersDecoders.Certificate;
using Microsoft.Extensions.Logging;

namespace DevToys.Tools.Helpers;

internal static class CertificateHelper
{
    private const string BeginCertificate = "BEGIN CERTIFICATE";
    private const string BeginCertificateRequest = "BEGIN CERTIFICATE REQUEST";

    // "The specified password is not correct." (ERROR_INVALID_PASSWORD)
    private const int ERROR_INVALID_PASSWORD_HRESULT = unchecked((int)0x80070056);

    private const string CertificateSeparator = "----------------------------------------------------------------";

    private static readonly Regex PemCertificateRegex
        = new(@"-----BEGIN (?:X509 |TRUSTED )?CERTIFICATE-----(?<data>.*?)-----END (?:X509 |TRUSTED )?CERTIFICATE-----", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Returns the friendly formatted, decoded certificate details.
    /// PEM bundles containing multiple certificates are supported: each certificate is decoded and the results are separated by a dashed line.
    /// CSR format is currently not supported in UWP, but is in .NET 7 <see href="https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.x509certificates.certificaterequest.loadsigningrequest?view=net-7.0"/>
    /// PEM format is limited by the current framework version <see href="https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.x509certificates.x509certificate2.createfrompemfile?view=net-7.0"/>
    /// </summary>
    /// <param name="input">Certificate data</param>
    /// <param name="password">Password for protected private key.  This should only be relevant for decoding pfx format.</param>
    /// <returns>Certificate details</returns>
    internal static bool TryDecodeCertificate(ILogger logger, string input, string? password, out string? decoded)
    {
        decoded = null;

        if (input.Contains("-----BEGIN", StringComparison.OrdinalIgnoreCase))
        {
            if (input.Contains(BeginCertificateRequest, StringComparison.OrdinalIgnoreCase))
            {
                decoded = CertificateDecoder.UnsupportedFormatError;
                return false;
            }

            MatchCollection matches = PemCertificateRegex.Matches(input);
            if (matches.Count > 0)
            {
                var certificates = new List<string>(matches.Count);
                foreach (Match match in matches)
                {
                    if (!TryDecodeSingleCertificate(logger, match.Groups["data"].Value, password, out string? certificateDecoded))
                    {
                        decoded = certificateDecoded;
                        return false;
                    }

                    certificates.Add(certificateDecoded!);
                }

                decoded = string.Join(
                    string.Concat(Environment.NewLine, Environment.NewLine, CertificateSeparator, Environment.NewLine, Environment.NewLine),
                    certificates);
                return true;
            }
        }

        // Not a PEM certificate: either a base64 encoded DER/PFX certificate or invalid data.
        return TryDecodeSingleCertificate(logger, input, password, out decoded);
    }

    private static bool TryDecodeSingleCertificate(ILogger logger, string base64EncodedCertificate, string? password, out string? decoded)
    {
        X509Certificate2 certificate;
        try
        {
            certificate = new X509Certificate2(Convert.FromBase64String(base64EncodedCertificate), password);
            decoded = certificate.ToString();
        }
        catch (CryptographicException wce)
        {
            // If this is a valid certificate, but an incorrect/missing password, we should still return true
            decoded = wce.HResult == ERROR_INVALID_PASSWORD_HRESULT
                ? CertificateDecoder.InvalidPasswordError
                : CertificateDecoder.UnsupportedFormatError;
            return false;
        }
        catch (Exception)
        {
            decoded = CertificateDecoder.UnsupportedFormatError;
            return false;
        }

        if (!string.IsNullOrEmpty(decoded) && certificate.Extensions.OfType<X509Extension>().Any())
        {
            decoded = string.Join(Environment.NewLine, decoded, DecodeExtensions(logger, certificate));
        }

        return true;
    }

    private static string DecodeExtensions(ILogger logger, X509Certificate2 certificate)
    {
        // Try to decode the X.509 extensions.
        try
        {
            StringBuilder extensionData = new();
            foreach (X509Extension x509Extension in certificate.Extensions)
            {
                AsnEncodedData asnEncodedData = new(x509Extension.Oid, x509Extension.RawData);

                // Add the name in brackets to match the previous output from X509Certificate.ToString()
                extensionData.AppendLine($"[{x509Extension.Oid?.FriendlyName}]");

                // Add each line of the data, indented by two spaces to match the output from X509Certificate.ToString()
                foreach (string dataLine in asnEncodedData.Format(multiLine: true).Split(Environment.NewLine))
                {
                    extensionData.AppendLine($"  {dataLine}");
                }
            }

            return extensionData.ToString().Trim();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to parse X.509 extensions from certificate.");
        }

        return string.Empty;
    }

    /// <summary>
    /// Get the string data from a certificate file.
    /// If the string is pem format with plain text values, it will return as is.
    /// Otherwise, the base64 encoded result will be returned.
    /// </summary>
    /// <param name="data">Certificate data from file</param>
    /// <returns>string result of certificate</returns>
    internal static string GetRawCertificateString(byte[] data)
    {
        string value = Encoding.UTF8.GetString(data);
        if (value.Contains(BeginCertificate, StringComparison.OrdinalIgnoreCase))
        {
            return value;
        }

        return Convert.ToBase64String(data);
    }
}
