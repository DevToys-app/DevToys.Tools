using DevToys.Tools.Helpers;
using DevToys.Tools.Models;
using DevToys.Tools.Tools.Graphic.ImageConverter;

namespace DevToys.Tools.UnitTests.Tools.Graphic;

public sealed class ImageConverterQualityGuiToolTests : TestBase
{
    private const string FormatSettingId = "image-converter-target-format-type-setting";
    private const string QualitySettingId = "image-converter-quality-setting";

    private readonly MockISettingsProvider _settingsProvider = new();
    private readonly ImageConverterGuiTool _tool;
    private readonly UIToolView _toolView;
    private readonly IUISelectDropDownList _formatDropDownList;
    private readonly IUISetting _qualitySetting;
    private readonly IUINumberInput _qualityNumberInput;

    public ImageConverterQualityGuiToolTests()
    {
        _tool = new ImageConverterGuiTool(_settingsProvider, new MockIFileStorage());
        _toolView = _tool.View;

        var formatSetting = (IUISetting)_toolView.GetChildElementById(FormatSettingId);
        _formatDropDownList = (IUISelectDropDownList)formatSetting.InteractiveElement;

        _qualitySetting = (IUISetting)_toolView.GetChildElementById(QualitySettingId);
        _qualityNumberInput = (IUINumberInput)_qualitySetting.InteractiveElement;
    }

    [Fact]
    public void DefaultQualityShouldBe75AndDisabledForLosslessFormat()
    {
        _tool.UserSelectedImageFormat.Should().Be(ImageConverterSupportedFormat.PNG);
        _tool.UserSelectedImageQuality.Should().Be(ImageHelper.DefaultQuality);

        _qualityNumberInput.Min.Should().Be(ImageHelper.MinQuality);
        _qualityNumberInput.Max.Should().Be(ImageHelper.MaxQuality);
        _qualityNumberInput.Value.Should().Be(ImageHelper.DefaultQuality);

        _qualitySetting.IsEnabled.Should().BeFalse();
    }

    [Theory]
    [InlineData("JPEG")]
    [InlineData("WEBP")]
    public void SelectingLossyFormatShouldEnableQuality(string formatName)
    {
        var format = Enum.Parse<ImageConverterSupportedFormat>(formatName);
        SelectFormat(format);

        _tool.UserSelectedImageFormat.Should().Be(format);
        _qualitySetting.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void SelectingLosslessFormatShouldDisableQuality()
    {
        SelectFormat(ImageConverterSupportedFormat.JPEG);
        _qualitySetting.IsEnabled.Should().BeTrue();

        SelectFormat(ImageConverterSupportedFormat.PNG);

        _qualitySetting.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void ChangingQualityShouldBePersisted()
    {
        SelectFormat(ImageConverterSupportedFormat.JPEG);

        _qualityNumberInput.Text("40");

        _tool.UserSelectedImageQuality.Should().Be(40);

        var reopenedTool = new ImageConverterGuiTool(_settingsProvider, new MockIFileStorage());
        reopenedTool.UserSelectedImageQuality.Should().Be(40);
    }

    private void SelectFormat(ImageConverterSupportedFormat format)
    {
        int index = Array.FindIndex(_formatDropDownList.Items, item => item.Value.Equals(format));
        index.Should().BeGreaterThan(-1);
        _formatDropDownList.Select(index);
    }
}
