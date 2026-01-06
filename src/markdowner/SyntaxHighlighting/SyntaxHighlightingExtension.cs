using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;

namespace Markdowner.SyntaxHighlighting;

/// <summary>
/// Markdig extension that adds TextMate-based syntax highlighting to code blocks.
/// </summary>
public class SyntaxHighlightingExtension : IMarkdownExtension
{
    private readonly TextMateHighlighter _highlighter;

    public SyntaxHighlightingExtension(TextMateHighlighter highlighter)
    {
        _highlighter = highlighter;
    }

    public void Setup(MarkdownPipelineBuilder pipeline)
    {
        // No AST modifications needed
    }

    public void Setup(MarkdownPipeline pipeline, IMarkdownRenderer renderer)
    {
        if (renderer is HtmlRenderer htmlRenderer)
        {
            // Replace the default CodeBlockRenderer
            var originalRenderer = htmlRenderer.ObjectRenderers.FindExact<CodeBlockRenderer>();
            if (originalRenderer != null)
            {
                htmlRenderer.ObjectRenderers.Remove(originalRenderer);
            }

            htmlRenderer.ObjectRenderers.Add(new SyntaxHighlightingRenderer(_highlighter));
        }
    }
}

/// <summary>
/// Extension methods for adding syntax highlighting to the Markdig pipeline.
/// </summary>
public static class SyntaxHighlightingExtensions
{
    /// <summary>
    /// Adds TextMate-based syntax highlighting to code blocks.
    /// </summary>
    /// <param name="pipeline">The Markdig pipeline builder.</param>
    /// <param name="highlighter">The TextMate highlighter instance.</param>
    /// <returns>The pipeline builder for chaining.</returns>
    public static MarkdownPipelineBuilder UseSyntaxHighlighting(
        this MarkdownPipelineBuilder pipeline,
        TextMateHighlighter highlighter)
    {
        pipeline.Extensions.Add(new SyntaxHighlightingExtension(highlighter));
        return pipeline;
    }
}
