using DevToys.Tools.Models;
using DevToys.Tools.Tools.Text.MarkdownPreview;

namespace DevToys.Tools.UnitTests.Tools.Text.MarkdownPreview;

public class MarkdownPreviewGuiToolTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InlineCodeInHeading_WithBraces_ShouldRenderAsCode(bool darkTheme)
    {
        // Arrange
        const string markdown = "## `GET api/things/{id}`";
        MarkdownPreviewTheme theme = darkTheme ? MarkdownPreviewTheme.Dark : MarkdownPreviewTheme.Light;
        var pipeline = MarkdownPreviewGuiTool.BuildPipeline(theme);

        // Act
        string html = Markdig.Markdown.ToHtml(markdown, pipeline);

        // Assert
        html.Should().Contain("<code>GET api/things/{id}</code>");
        html.Should().NotContain("`");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeadingWithBraces_ShouldNotBeTruncated(bool darkTheme)
    {
        // Arrange
        const string markdown = "## GET api/things/{id}";
        MarkdownPreviewTheme theme = darkTheme ? MarkdownPreviewTheme.Dark : MarkdownPreviewTheme.Light;
        var pipeline = MarkdownPreviewGuiTool.BuildPipeline(theme);

        // Act
        string html = Markdig.Markdown.ToHtml(markdown, pipeline);

        // Assert
        html.Should().Contain("GET api/things/{id}</h2>");
    }

    [Fact]
    public void GenericAttributesSyntax_ShouldBeRenderedAsPlainText()
    {
        // Arrange
        const string markdown = "Some text {.class}";
        var pipeline = MarkdownPreviewGuiTool.BuildPipeline(MarkdownPreviewTheme.Light);

        // Act
        string html = Markdig.Markdown.ToHtml(markdown, pipeline);

        // Assert
        html.Should().Contain("<p>Some text {.class}</p>");
        html.Should().NotContain("class=\"class\"");
    }

    [Fact]
    public void CommonMarkdownExtensions_ShouldStillWork()
    {
        // Arrange
        const string markdown = "| a | b |\n|---|---|\n| 1 | 2 |\n\n- [x] done";
        var pipeline = MarkdownPreviewGuiTool.BuildPipeline(MarkdownPreviewTheme.Light);

        // Act
        string html = Markdig.Markdown.ToHtml(markdown, pipeline);

        // Assert
        html.Should().Contain("<table>");
        html.Should().Contain("type=\"checkbox\"");
    }
}
