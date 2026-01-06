namespace Markdowner.SyntaxHighlighting;

/// <summary>
/// Resolves code fence language hints to TextMate scope names.
/// </summary>
public class LanguageResolver
{
    private static readonly Dictionary<string, string> LanguageToScope = new(StringComparer.OrdinalIgnoreCase)
    {
        // C-family
        ["c"] = "source.c",
        ["cpp"] = "source.cpp",
        ["c++"] = "source.cpp",
        ["csharp"] = "source.cs",
        ["c#"] = "source.cs",
        ["cs"] = "source.cs",

        // Web languages
        ["javascript"] = "source.js",
        ["js"] = "source.js",
        ["typescript"] = "source.ts",
        ["ts"] = "source.ts",
        ["tsx"] = "source.tsx",
        ["jsx"] = "source.js.jsx",

        // Markup/Style
        ["html"] = "text.html.basic",
        ["css"] = "source.css",
        ["scss"] = "source.css.scss",
        ["less"] = "source.css.less",
        ["xml"] = "text.xml",

        // Data formats
        ["json"] = "source.json",
        ["yaml"] = "source.yaml",
        ["yml"] = "source.yaml",
        ["toml"] = "source.toml",

        // Scripting
        ["python"] = "source.python",
        ["py"] = "source.python",
        ["ruby"] = "source.ruby",
        ["rb"] = "source.ruby",
        ["php"] = "source.php",
        ["lua"] = "source.lua",
        ["perl"] = "source.perl",

        // Systems languages
        ["rust"] = "source.rust",
        ["rs"] = "source.rust",
        ["go"] = "source.go",
        ["golang"] = "source.go",
        ["swift"] = "source.swift",

        // JVM languages
        ["java"] = "source.java",
        ["kotlin"] = "source.kotlin",
        ["kt"] = "source.kotlin",
        ["scala"] = "source.scala",

        // .NET languages
        ["fsharp"] = "source.fsharp",
        ["f#"] = "source.fsharp",
        ["fs"] = "source.fsharp",
        ["vb"] = "source.asp.vb.net",

        // Shell
        ["bash"] = "source.shell",
        ["sh"] = "source.shell",
        ["shell"] = "source.shell",
        ["zsh"] = "source.shell",
        ["powershell"] = "source.powershell",
        ["ps1"] = "source.powershell",

        // SQL
        ["sql"] = "source.sql",

        // Markdown
        ["markdown"] = "text.html.markdown",
        ["md"] = "text.html.markdown",

        // Other
        ["dockerfile"] = "source.dockerfile",
        ["docker"] = "source.dockerfile",
        ["makefile"] = "source.makefile",
        ["make"] = "source.makefile",
    };

    /// <summary>
    /// Resolves a language hint (from a code fence) to a TextMate scope name.
    /// </summary>
    /// <param name="languageHint">The language identifier from the code fence (e.g., "csharp", "js").</param>
    /// <returns>The TextMate scope name, or null if the language is unknown.</returns>
    public string? Resolve(string? languageHint)
    {
        if (string.IsNullOrWhiteSpace(languageHint))
        {
            return null;
        }

        var hint = languageHint.Trim();

        // Direct lookup
        if (LanguageToScope.TryGetValue(hint, out var scope))
        {
            return scope;
        }

        // Check if it's already a scope name (starts with source. or text.)
        if (hint.StartsWith("source.", StringComparison.OrdinalIgnoreCase) ||
            hint.StartsWith("text.", StringComparison.OrdinalIgnoreCase))
        {
            return hint;
        }

        // Unknown language
        return null;
    }
}
