using System.Text.RegularExpressions;

namespace Markdowner;

internal static partial class CssExtractor
{
    public static string[] ExtractClasses(string html)
    {
        var matches = CssClassRegex().Matches(html);
        return matches.Select(m => m.Groups[1].Value).ToArray();
    }

    [GeneratedRegex("""
                    class="([^"]+)"
                    """)]
    private static partial Regex CssClassRegex();
}
