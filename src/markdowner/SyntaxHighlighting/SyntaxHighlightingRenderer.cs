using System.Web;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;

namespace Markdowner.SyntaxHighlighting;

/// <summary>
/// Custom Markdig renderer for code blocks that applies TextMate syntax highlighting.
/// </summary>
public class SyntaxHighlightingRenderer : HtmlObjectRenderer<CodeBlock>
{
    private readonly TextMateHighlighter _highlighter;
    private readonly LanguageResolver _languageResolver = new();

    public SyntaxHighlightingRenderer(TextMateHighlighter highlighter)
    {
        _highlighter = highlighter;
    }

    protected override void Write(HtmlRenderer renderer, CodeBlock codeBlock)
    {
        // Extract language from fenced code block info string
        string? language = null;
        if (codeBlock is FencedCodeBlock fencedBlock)
        {
            language = fencedBlock.Info;
        }

        // Get the raw code content
        var code = ExtractCode(codeBlock);

        // Resolve to scope name
        var scopeName = _languageResolver.Resolve(language);

        // Render opening tags
        renderer.Write("<pre class=\"overflow-x-auto bg-slate-800 p-4 rounded-2xl\">");
        renderer.Write("<code class=\"text-sm\">");

        if (scopeName != null)
        {
            // Tokenize and render with highlighting
            var highlightedHtml = _highlighter.Highlight(code, scopeName);
            renderer.Write(highlightedHtml);
        }
        else
        {
            // Fallback: render as plain escaped text
            renderer.Write(HttpUtility.HtmlEncode(code));
        }

        renderer.Write("</code></pre>");
    }

    private static string ExtractCode(CodeBlock codeBlock)
    {
        var lines = codeBlock.Lines;
        var slices = new List<string>();

        foreach (var line in lines)
        {
            slices.Add(line.ToString() ?? string.Empty);
        }

        return string.Join("\n", slices);
    }
}
