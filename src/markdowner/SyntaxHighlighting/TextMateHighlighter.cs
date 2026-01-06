using System.Collections.Concurrent;
using System.Text;
using System.Web;
using TextMateSharp.Grammars;
using TextMateSharp.Registry;

namespace Markdowner.SyntaxHighlighting;

/// <summary>
/// Provides syntax highlighting using TextMateSharp grammars.
/// </summary>
public class TextMateHighlighter
{
    private readonly Registry _registry;
    private readonly ConcurrentDictionary<string, IGrammar?> _grammarCache = new();
    private readonly ScopeToTailwindMapper _scopeMapper = new();

    public TextMateHighlighter()
    {
        // Use a neutral theme - we use Tailwind classes instead of theme colors
        var registryOptions = new RegistryOptions(ThemeName.LightPlus);
        _registry = new Registry(registryOptions);
    }

    /// <summary>
    /// Highlights code using the specified TextMate scope.
    /// </summary>
    /// <param name="code">The source code to highlight.</param>
    /// <param name="scopeName">The TextMate scope name (e.g., "source.cs").</param>
    /// <returns>HTML with Tailwind-styled spans.</returns>
    public string Highlight(string code, string scopeName)
    {
        var grammar = GetGrammar(scopeName);
        if (grammar == null)
        {
            return HttpUtility.HtmlEncode(code);
        }

        var result = new StringBuilder();
        var lines = code.Split('\n');
        IStateStack? ruleStack = null;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var tokenizeResult = grammar.TokenizeLine(line, ruleStack, TimeSpan.MaxValue);
            ruleStack = tokenizeResult.RuleStack;

            var lastIndex = 0;
            foreach (var token in tokenizeResult.Tokens)
            {
                // Append any text before this token
                if (token.StartIndex > lastIndex)
                {
                    result.Append(HttpUtility.HtmlEncode(
                        line.Substring(lastIndex, token.StartIndex - lastIndex)));
                }

                // Get the text for this token
                var endIndex = Math.Min(token.EndIndex, line.Length);
                var tokenText = line.Substring(token.StartIndex, endIndex - token.StartIndex);

                // Map scopes to Tailwind classes
                var tailwindClasses = ScopeToTailwindMapper.MapScopes(token.Scopes);

                if (!string.IsNullOrEmpty(tailwindClasses))
                {
                    result.Append($"<span class=\"{tailwindClasses}\">");
                    result.Append(HttpUtility.HtmlEncode(tokenText));
                    result.Append("</span>");
                }
                else
                {
                    result.Append(HttpUtility.HtmlEncode(tokenText));
                }

                lastIndex = endIndex;
            }

            // Append any remaining text on the line
            if (lastIndex < line.Length)
            {
                result.Append(HttpUtility.HtmlEncode(line.Substring(lastIndex)));
            }

            // Add newline (except for last line)
            if (i < lines.Length - 1)
            {
                result.Append('\n');
            }
        }

        return result.ToString();
    }

    private IGrammar? GetGrammar(string scopeName)
    {
        return _grammarCache.GetOrAdd(scopeName, scope =>
        {
            try
            {
                return _registry.LoadGrammar(scope);
            }
            catch
            {
                return null;
            }
        });
    }
}
