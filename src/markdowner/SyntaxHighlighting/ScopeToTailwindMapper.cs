namespace Markdowner.SyntaxHighlighting;

/// <summary>
/// Maps TextMate token scopes to Tailwind CSS classes.
/// </summary>
public class ScopeToTailwindMapper
{
    // One Dark inspired color scheme (6 colors + gray)
    // Gray=comments, Green=strings, Red=keywords, Yellow=functions, Blue=variables, Purple=constants, Cyan=types
    private static readonly (string Prefix, string Classes)[] ScopeMappings =
    [
        // Gray - Comments
        ("comment", "text-slate-300/50"),

        // Green - Strings
        ("string", "text-emerald-300"),

        // Purple - Constants & numbers
        ("constant", "text-purple-300"),

        // Red - Keywords & control flow
        // ("keyword", "text-red-400"),
        // ("storage", "text-red-400"),

        // Yellow - Functions & attributes
        ("entity.name.function", "text-amber-300"),
        ("entity.other.attribute-name", "text-amber-300"),

        // Red - Tags (HTML/XML)
        // ("entity.name.tag", "text-red-400"),

        // Cyan - Types & classes
        ("entity.name.type", "text-sky-300"),
        ("entity.name.class", "text-sky-300"),
        ("entity.name", "text-sky-300"),
        ("support", "text-sky-300"),

        // Blue - Variables
        ("variable", "text-sky-300"),

        // Invalid
        ("invalid", "text-red-400 bg-red-900"),

        // Markup (formatting only)
        ("markup.heading", "font-bold"),
        ("markup.bold", "font-bold"),
        ("markup.italic", "italic"),
        ("markup.underline", "underline"),
    ];

    /// <summary>
    /// Maps a list of TextMate scopes to Tailwind CSS classes.
    /// </summary>
    /// <param name="scopes">The scopes from innermost to outermost.</param>
    /// <returns>The Tailwind CSS classes to apply, or empty string if no mapping found.</returns>
    public static string MapScopes(IList<string> scopes)
    {
        // Iterate scopes from most specific (last) to least specific (first)
        for (var i = scopes.Count - 1; i >= 0; i--)
        {
            var scope = scopes[i];

            foreach (var (prefix, classes) in ScopeMappings)
            {
                if (scope.StartsWith(prefix, StringComparison.Ordinal))
                {
                    return classes;
                }
            }
        }

        return string.Empty;
    }
}
