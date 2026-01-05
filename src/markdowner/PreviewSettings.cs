using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Markdowner;

public sealed class PreviewSettings : CommandSettings
{
    private static readonly string[] ValidFontSizes = ["prose-sm", "prose-base", "prose-lg", "prose-xl", "prose-2xl"];
    private static readonly string[] ValidBreakpoints = ["sm", "md", "lg", "xl", "2xl"];
    private static readonly string[] ValidColorSchemes = ["slate", "gray", "zinc", "neutral", "stone"];

    [Description("Path to the markdown file to preview")]
    [CommandArgument(0, "<markdown-file>")]
    public required string MarkdownFile { get; init; }

    [Description("Logging level (Debug, Information, Warning, Error, Critical, None)")]
    [CommandOption("-l|--log-level")]
    [DefaultValue(LogLevel.None)]
    public LogLevel LogLevel { get; init; } = LogLevel.None;

    [Description("Font size using Tailwind prose sizes (prose-sm, prose-base, prose-lg, prose-xl, prose-2xl)")]
    [CommandOption("-f|--font-size")]
    [DefaultValue("prose-xl")]
    public string FontSize { get; init; } = "prose-xl";

    [Description("Max-width breakpoint (sm, md, lg, xl, 2xl)")]
    [CommandOption("-b|--breakpoint")]
    [DefaultValue("lg")]
    public string Breakpoint { get; init; } = "lg";

    [Description("Color scheme (slate, gray, zinc, neutral, stone)")]
    [CommandOption("-c|--color")]
    [DefaultValue("stone")]
    public string ColorScheme { get; init; } = "stone";

    public override ValidationResult Validate()
    {
        var fullPath = Path.GetFullPath(MarkdownFile);
        if (!File.Exists(fullPath))
        {
            return ValidationResult.Error($"File not found: {fullPath}");
        }

        if (!ValidFontSizes.Contains(FontSize))
        {
            return ValidationResult.Error(
                $"Invalid font size '{FontSize}'. Valid options: {string.Join(", ", ValidFontSizes)}");
        }

        if (!ValidBreakpoints.Contains(Breakpoint))
        {
            return ValidationResult.Error(
                $"Invalid breakpoint '{Breakpoint}'. Valid options: {string.Join(", ", ValidBreakpoints)}");
        }

        if (!ValidColorSchemes.Contains(ColorScheme))
        {
            return ValidationResult.Error(
                $"Invalid color scheme '{ColorScheme}'. Valid options: {string.Join(", ", ValidColorSchemes)}");
        }

        return ValidationResult.Success();
    }
}
