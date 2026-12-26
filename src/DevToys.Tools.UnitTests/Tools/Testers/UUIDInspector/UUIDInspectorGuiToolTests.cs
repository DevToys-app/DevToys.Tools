using DevToys.Tools.Tools.Testers.UUIDInspector;

namespace DevToys.Tools.UnitTests.Tools.Testers.UUIDInspector;

public sealed class UUIDInspectorGuiToolTests : TestBase
{
    private readonly UUIDInspectorGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _inputText;
    private readonly IUIMultiLineTextInput _outputText;
    private readonly IUIInfoBar _infoBar;

    public UUIDInspectorGuiToolTests()
    {
        _tool = new UUIDInspectorGuiTool();
        _toolView = _tool.View;

        _inputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("uuid-inspector-input");
        _outputText = (IUIMultiLineTextInput)_toolView.GetChildElementById("uuid-inspector-output");
        _infoBar = (IUIInfoBar)_toolView.GetChildElementById("uuid-inspector-info-bar");
    }

    [Fact]
    public void InspectUuidShowsReport()
    {
        _inputText.Text("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "UUID: 6ba7b810-9dad-11d1-80b4-00c04fd430c8\n"
            + "Version: 1 (Time-based (Gregorian))\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 1998-02-04T22:13:53.1511824Z\n"
            + "Clock Sequence: 180 (0x00B4)\n"
            + "Node: 00:C0:4F:D4:30:C8");
    }

    [Fact]
    public void InspectUppercaseInputIsNormalized()
    {
        _inputText.Text("{017F22E2-79B0-7CC3-98C4-DC0C0C07398F}");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "UUID: 017f22e2-79b0-7cc3-98c4-dc0c0c07398f\n"
            + "Version: 7 (Unix Epoch time-based)\n"
            + "Variant: RFC 4122\n"
            + "Timestamp: 2022-02-22T19:22:22.0000000Z\n"
            + "Unix Timestamp (ms): 1645557742000");
    }

    [Fact]
    public void InvalidUuidShowsErrorAndClearsOutput()
    {
        _inputText.Text("not-a-uuid");

        _infoBar.IsOpened.Should().BeTrue();
        _outputText.Text.Should().BeEmpty();
    }

    [Fact]
    public void CorrectingInvalidUuidClosesError()
    {
        _inputText.Text("not-a-uuid");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text("550e8400-e29b-41d4-a716-446655440000");

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().Be(
            "UUID: 550e8400-e29b-41d4-a716-446655440000\n"
            + "Version: 4 (Random)\n"
            + "Variant: RFC 4122");
    }

    [Fact]
    public void ClearingInputClearsOutputAndError()
    {
        _inputText.Text("not-a-uuid");
        _infoBar.IsOpened.Should().BeTrue();

        _inputText.Text(string.Empty);

        _infoBar.IsOpened.Should().BeFalse();
        _outputText.Text.Should().BeEmpty();
    }
}
