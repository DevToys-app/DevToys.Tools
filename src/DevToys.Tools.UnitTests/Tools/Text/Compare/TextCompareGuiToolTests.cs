using DevToys.Tools.Tools.Text.Compare;

namespace DevToys.Tools.UnitTests.Tools.Text.Compare;

public sealed class TextCompareGuiToolTests : TestBase
{
    private readonly Mock<IClipboard> _clipboard = new();
    private readonly TextCompareGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUIMultiLineTextInput _originalTextBox;
    private readonly IUIMultiLineTextInput _modifiedTextBox;
    private readonly IUIButton _copyAsPatchButton;

    public TextCompareGuiToolTests()
    {
        _clipboard
            .Setup(c => c.SetClipboardTextAsync(It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        _tool = new TextCompareGuiTool(new MockISettingsProvider(), _clipboard.Object);
        _toolView = _tool.View;
        _originalTextBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("text-compare-original-text-input");
        _modifiedTextBox = (IUIMultiLineTextInput)_toolView.GetChildElementById("text-compare-modified-text-input");
        _copyAsPatchButton = (IUIButton)_toolView.GetChildElementById("text-compare-copy-patch-button");
    }

    [Fact]
    public async Task CopyAsPatch_CopiesGitCompatiblePatch()
    {
        _originalTextBox.Text("one\ntwo\nthree\n");
        _modifiedTextBox.Text("one\nTWO\nthree\n");

        await _copyAsPatchButton.OnClickAction!.Invoke();

        string expected = string.Join(
            "\n",
            "diff --git a/original.txt b/original.txt",
            "--- a/original.txt",
            "+++ b/original.txt",
            "@@ -1,3 +1,3 @@",
            " one",
            "-two",
            "+TWO",
            " three",
            string.Empty);

        _clipboard.Verify(c => c.SetClipboardTextAsync(expected), Times.Once);
    }

    [Fact]
    public async Task CopyAsPatch_IdenticalTexts_DoesNotTouchClipboard()
    {
        _originalTextBox.Text("same\n");
        _modifiedTextBox.Text("same\n");

        await _copyAsPatchButton.OnClickAction!.Invoke();

        _clipboard.Verify(c => c.SetClipboardTextAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CopyAsPatch_EmptyInputs_DoesNotTouchClipboard()
    {
        await _copyAsPatchButton.OnClickAction!.Invoke();

        _clipboard.Verify(c => c.SetClipboardTextAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Tool_StillExposesOriginalAndModifiedInputs()
    {
        _originalTextBox.Should().NotBeNull();
        _modifiedTextBox.Should().NotBeNull();
        _copyAsPatchButton.Text.Should().Be("Copy as patch");
    }
}
