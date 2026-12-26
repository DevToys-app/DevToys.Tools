using DevToys.Tools.Helpers;

namespace DevToys.Tools.UnitTests.Tools.Helpers;

public class UuidInspectorHelperTests
{
    [Fact]
    internal void InspectVersion1()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 6ba7b810-9dad-11d1-80b4-00c04fd430c8\n"
            + "Version: 1 (Time-based (Gregorian))\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 1998-02-04T22:13:53.1511824Z\n"
            + "Clock Sequence: 180 (0x00B4)\n"
            + "Node: 00:C0:4F:D4:30:C8");
    }

    [Fact]
    internal void InspectVersion2()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "00000001-0002-2000-8005-0000000000ab",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 00000001-0002-2000-8005-0000000000ab\n"
            + "Version: 2 (DCE Security)\n"
            + "Variant: RFC 4122\n"
            + "Local Domain: 1\n"
            + "Local ID: 2\n"
            + "Clock Sequence: 5 (0x0005)\n"
            + "Node: 00:00:00:00:00:AB");
    }

    [Theory]
    [InlineData("550e8400-e29b-31d4-a716-446655440000", "3 (MD5 name-based)")]
    [InlineData("550e8400-e29b-41d4-a716-446655440000", "4 (Random)")]
    [InlineData("550e8400-e29b-51d4-a716-446655440000", "5 (SHA-1 name-based)")]
    [InlineData("550e8400-e29b-81d4-a716-446655440000", "8 (Custom)")]
    [InlineData("00000000-0000-9000-8000-000000000000", "9 (Reserved)")]
    internal void InspectNonTimeBasedVersion(string input, string expectedVersion)
    {
        bool succeeded = UuidInspectorHelper.TryInspect(input, out string report, out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            $"UUID: {input}\n"
            + $"Version: {expectedVersion}\n"
            + "Variant: RFC 4122");
    }

    [Fact]
    internal void InspectVersion6()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "1ec9414c-232a-6b00-b3c8-9f6bdeced846",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 1ec9414c-232a-6b00-b3c8-9f6bdeced846\n"
            + "Version: 6 (Reordered time-based (v1))\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 2022-02-22T19:22:22.0000000Z");
    }

    [Fact]
    internal void InspectVersion7()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "017f22e2-79b0-7cc3-98c4-dc0c0c07398f",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 017f22e2-79b0-7cc3-98c4-dc0c0c07398f\n"
            + "Version: 7 (Unix Epoch time-based)\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 2022-02-22T19:22:22.0000000Z\n"
            + "Unix Timestamp (ms): 1645557742000");
    }

    [Fact]
    internal void InspectVersion7OutOfRangeTimestamp()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "ffffffff-ffff-7fff-8000-000000000000",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: ffffffff-ffff-7fff-8000-000000000000\n"
            + "Version: 7 (Unix Epoch time-based)\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: Out of range\n"
            + "Unix Timestamp (ms): 281474976710655");
    }

    [Fact]
    internal void InspectNilUuid()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "00000000-0000-0000-0000-000000000000",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 00000000-0000-0000-0000-000000000000\n"
            + "Version: 0 (Nil)\n"
            + "Variant: NCS");
    }

    [Fact]
    internal void InspectMaxUuid()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(
            "ffffffff-ffff-ffff-ffff-ffffffffffff",
            out string report,
            out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: ffffffff-ffff-ffff-ffff-ffffffffffff\n"
            + "Version: 15 (Reserved)\n"
            + "Variant: Future");
    }

    [Theory]
    [InlineData("00000000-0000-4000-0000-000000000000", "NCS")]
    [InlineData("00000000-0000-4000-c000-000000000000", "Microsoft")]
    [InlineData("00000000-0000-4000-e000-000000000000", "Future")]
    internal void InspectVariants(string input, string expectedVariant)
    {
        bool succeeded = UuidInspectorHelper.TryInspect(input, out string report, out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            $"UUID: {input}\n"
            + "Version: 4 (Random)\n"
            + $"Variant: {expectedVariant}");
    }

    [Theory]
    [InlineData("550e8400e29b41d4a716446655440000")]
    [InlineData("{550E8400-E29B-41D4-A716-446655440000}")]
    [InlineData("urn:uuid:550e8400-e29b-41d4-a716-446655440000")]
    [InlineData("  URN:UUID:550E8400-E29B-41D4-A716-446655440000  ")]
    [InlineData("  550e8400-e29b-41d4-a716-446655440000  ")]
    internal void InspectAlternativeFormats(string input)
    {
        bool succeeded = UuidInspectorHelper.TryInspect(input, out string report, out string error);

        succeeded.Should().BeTrue();
        error.Should().BeEmpty();
        report.Should().Be(
            "UUID: 550e8400-e29b-41d4-a716-446655440000\n"
            + "Version: 4 (Random)\n"
            + "Variant: RFC 4122");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-uuid")]
    [InlineData("550e8400-e29b-41d4-a716-44665544000")]
    [InlineData("550e8400-e29b-41d4-a716-4466554400000")]
    [InlineData("550e8400-e29b-41d4-a716-44665544000g")]
    [InlineData("550e8400-e29b-41d4-a716446655440000")]
    [InlineData("550e8400-e29b-41d4-a716-44665544000-")]
    [InlineData("{550e8400-e29b-41d4-a716-446655440000")]
    [InlineData("urn:uuid:xyz")]
    internal void RejectInvalidUuid(string input)
    {
        bool succeeded = UuidInspectorHelper.TryInspect(input, out string report, out string error);

        succeeded.Should().BeFalse();
        report.Should().BeEmpty();
        error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    internal void RejectNullUuid()
    {
        bool succeeded = UuidInspectorHelper.TryInspect(null, out string report, out string error);

        succeeded.Should().BeFalse();
        report.Should().BeEmpty();
        error.Should().Be("UUID cannot be empty.");
    }

    [Fact]
    internal void InvalidFormatErrorExplainsExpectedShape()
    {
        bool succeeded = UuidInspectorHelper.TryInspect("1234", out _, out string error);

        succeeded.Should().BeFalse();
        error.Should().Be("Invalid UUID. Expected 32 hexadecimal digits, optionally formatted as 8-4-4-4-12 with hyphens.");
    }

    [Fact]
    internal void InvalidCharacterErrorExplainsHexRequirement()
    {
        bool succeeded = UuidInspectorHelper.TryInspect("zzzzzzzz-zzzz-zzzz-zzzz-zzzzzzzzzzzz", out _, out string error);

        succeeded.Should().BeFalse();
        error.Should().Be("Invalid UUID. It must contain only hexadecimal characters (0-9, a-f).");
    }
}
