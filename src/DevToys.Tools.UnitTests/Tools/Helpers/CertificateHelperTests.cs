using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DevToys.Tools.Helpers;
using DevToys.Tools.Tools.EncodersDecoders.Certificate;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class CertificateHelperTests
{
    private static readonly string baseTestDataDirectory = Path.Combine("Tools", "TestData", nameof(CertificateDecoder));

    [Theory]
    [InlineData("PemCertPublic.txt", null, true, "CertDecoded.txt")]
    [InlineData("PemCertWithPrivateKey.txt", null, true, "CertDecoded.txt")]
    [InlineData("PfxNoPassword.pfx", null, true, "CertDecoded.txt")]
    [InlineData("PfxWithPassword.pfx", "test1234", true, "CertDecoded.txt")]
    [InlineData("PemCertPublicWithExtensions.txt", null, true, "CertWithExtensionsDecoded.txt")]
    [InlineData("PemCertWithPrivateKeyWithExtensions.txt", null, true, "CertWithExtensionsDecoded.txt")]
    [InlineData("PfxWithExtensionsNoPassword.pfx", null, true, "CertWithExtensionsDecoded.txt")]
    public void DecodeCertificateSuccessWindows(string input, string password, bool successfullyDecoded, string expectedResult)
    {
        if (OperatingSystem.IsWindows())
        {
            DecodeCertificate(input, password, successfullyDecoded, expectedResult);
        }
    }

    [Theory]
    [InlineData("PemCertPublic.txt", null, true, "CertDecoded.txt")]
    [InlineData("PemCertWithPrivateKey.txt", null, true, "CertDecoded.txt")]
    [InlineData("PfxNoPassword.pfx", null, true, "CertDecoded.txt")]
    [InlineData("PfxWithPassword.pfx", "test1234", true, "CertDecoded.txt")]
    [InlineData("PemCertPublicWithExtensions.txt", null, true, "CertWithExtensionsDecoded-MacOS.txt")]
    [InlineData("PemCertWithPrivateKeyWithExtensions.txt", null, true, "CertWithExtensionsDecoded-MacOS.txt")]
    [InlineData("PfxWithExtensionsNoPassword.pfx", null, true, "CertWithExtensionsDecoded-MacOS.txt")]
    public void DecodeCertificateSuccessMacOS(string input, string password, bool successfullyDecoded, string expectedResult)
    {
        if (OperatingSystem.IsMacOS())
        {
            DecodeCertificate(input, password, successfullyDecoded, expectedResult);
        }
    }

    [Theory]
    [InlineData("PemCertPublic.txt", null, true, "CertDecoded.txt")]
    [InlineData("PemCertWithPrivateKey.txt", null, true, "CertDecoded.txt")]
    [InlineData("PfxNoPassword.pfx", null, true, "CertDecoded.txt")]
    [InlineData("PfxWithPassword.pfx", "test1234", true, "CertDecoded.txt")]
    [InlineData("PemCertPublicWithExtensions.txt", null, true, "CertWithExtensionsDecoded-Linux.txt")]
    [InlineData("PemCertWithPrivateKeyWithExtensions.txt", null, true, "CertWithExtensionsDecoded-Linux.txt")]
    [InlineData("PfxWithExtensionsNoPassword.pfx", null, true, "CertWithExtensionsDecoded-Linux.txt")]
    public void DecodeCertificateSuccessLinux(string input, string password, bool successfullyDecoded, string expectedResult)
    {
        if (OperatingSystem.IsLinux())
        {
            DecodeCertificate(input, password, successfullyDecoded, expectedResult);
        }
    }

    [Fact]
    public void DecodeCertificateErrors()
    {
        // Cannot populate these vars via DataRow because https://learn.microsoft.com/en-us/dotnet/csharp/misc/cs0182?f1url=%3FappId%3Droslyn%26k%3Dk(CS0182)
        DecodeCertificate("PfxWithPassword.pfx", "wrong password!", false, CertificateDecoder.InvalidPasswordError);
        DecodeCertificate("CertificateRequest.txt", null, false, CertificateDecoder.UnsupportedFormatError);
    }

    [Fact]
    public void DecodeCertificateBundleShouldDecodeAllCertificates()
    {
        string firstCertificate = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, "PemCertPublic.txt")).FullName);
        string secondCertificate = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, "PemCertPublicWithExtensions.txt")).FullName);
        string bundle = string.Concat(firstCertificate, Environment.NewLine, secondCertificate);

        CertificateHelper.TryDecodeCertificate(new MockILogger(), firstCertificate, null, out string firstDecoded).Should().BeTrue();
        CertificateHelper.TryDecodeCertificate(new MockILogger(), secondCertificate, null, out string secondDecoded).Should().BeTrue();

        bool result = CertificateHelper.TryDecodeCertificate(new MockILogger(), bundle, null, out string bundleDecoded);
        result.Should().BeTrue();

        string expected = string.Concat(
            firstDecoded,
            Environment.NewLine,
            Environment.NewLine,
            "----------------------------------------------------------------",
            Environment.NewLine,
            Environment.NewLine,
            secondDecoded);

        bundleDecoded.Should().Be(expected);
        Regex.Matches(bundleDecoded, @"\[Subject\]").Count.Should().Be(2);
        bundleDecoded.Should().Contain("27C9D3678BC89528786CEC0642454A3971E4FF23");
        bundleDecoded.Should().Contain("0A2D679783C5DB71139A0EEB3479D4F7D5C76E79");
    }

    [Fact]
    public void DecodeCertificateBundleWithPrivateKeyShouldSkipNonCertificateBlocks()
    {
        string firstPem = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, "PemCertWithPrivateKeyWithExtensions.txt")).FullName);
        string secondPem = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, "PemCertPublic.txt")).FullName);
        string bundle = string.Concat(firstPem, Environment.NewLine, secondPem);

        bool result = CertificateHelper.TryDecodeCertificate(new MockILogger(), bundle, null, out string decoded);
        result.Should().BeTrue();

        decoded.Should().Contain("41D8D90FE633CFF63CED9E4A53889C0133AEF106");
        decoded.Should().Contain("27C9D3678BC89528786CEC0642454A3971E4FF23");
        Regex.Matches(decoded, @"\[Subject\]").Count.Should().Be(2);
    }

    [Fact]
    public void DecodeCertificateBundleWithInvalidCertificateShouldFail()
    {
        string validPem = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, "PemCertPublic.txt")).FullName);
        string bundle = string.Concat(validPem, Environment.NewLine, "-----BEGIN CERTIFICATE-----", Environment.NewLine, "AAAA", Environment.NewLine, "-----END CERTIFICATE-----", Environment.NewLine);

        bool result = CertificateHelper.TryDecodeCertificate(new MockILogger(), bundle, null, out string decoded);
        result.Should().BeFalse();
        decoded.Should().Be(CertificateDecoder.UnsupportedFormatError);
    }

    private static void DecodeCertificate(string inputFile, string password, bool successfullyDecoded, string expectedResultFile)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        string inputFilePath = TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, inputFile)).FullName;

        string input;
        if (inputFilePath.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase))
        {
            byte[] data = File.ReadAllBytes(inputFilePath);
            input = CertificateHelper.GetRawCertificateString(data);
        }
        else
        {
            input = File.ReadAllText(inputFilePath);
        }

        string expectedResult;
        string expectedResultFilePath = TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, expectedResultFile)).FullName;
        if (File.Exists(expectedResultFilePath))
        {
            expectedResult = File.ReadAllText(TestDataProvider.GetFile(Path.Combine(baseTestDataDirectory, expectedResultFile)).FullName);
        }
        else
        {
            expectedResult = expectedResultFile;
        }

        bool result = CertificateHelper.TryDecodeCertificate(new MockILogger(), input, password, out string decoded);
        decoded = CleanDateTimes(decoded);
        expectedResult = CleanDateTimes(expectedResult);

        result.Should().Be(successfullyDecoded);
        expectedResult.Should().Be(decoded);
    }

    /// <summary>
    /// Strips times from decoded certificates to avoid issues with testing in different timezones
    /// </summary>
    internal static string CleanDateTimes(string decoded)
    {
        var decodedCleaned = new StringBuilder();
        foreach (string line in decoded.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.None))
        {
            if (DateTime.TryParse(line, out DateTime dateTime))
            {
                decodedCleaned.AppendLine($"  {dateTime.Date}");
            }
            else
            {
                decodedCleaned.AppendLine(line);
            }
        }

        return decodedCleaned.ToString();
    }
}
