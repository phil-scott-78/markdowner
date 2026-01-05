# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build Commands

```bash
dotnet build                              # Build the project
dotnet run -- <file.md>                   # Run with a markdown file
dotnet run -- <file.md> -f prose-2xl -b xl -c slate   # Run with custom styling
dotnet pack                               # Create NuGet package
```

The tool is packaged as a .NET global tool named `markdowner`.

## Architecture

This is a CLI markdown preview tool that runs a local web server with live-reload.

**Core Flow:**
```
Program.cs → CommandApp<PreviewCommand>
                    ↓
PreviewCommand.ExecuteAsync()
    1. Validate CLI args (PreviewSettings)
    2. Start ASP.NET Core Kestrel server (random port)
    3. Configure live-reload for markdown file changes
    4. On request: Markdown → Markdig → HTML → CssExtractor → MonorailCss → Styled response
    5. Auto-open browser, await Ctrl+C shutdown
```

**Key Components (src/markdowner/):**
- `PreviewCommand.cs` - Main command: creates web server, converts markdown to styled HTML
- `PreviewSettings.cs` - CLI argument definitions and validation (file path, font-size, breakpoint, color)
- `CssExtractor.cs` - Regex-based extraction of CSS classes from HTML for MonorailCss processing

**Technology Stack:**
- .NET 10.0, C# 12
- Markdig for markdown parsing (with advanced extensions)
- MonorailCss for Tailwind-style CSS generation
- Spectre.Console.Cli for CLI framework
- Westwind.AspnetCore.LiveReload for file watching

**CLI Options:**
- `-f|--font-size`: prose-sm, prose-base, prose-lg, prose-xl (default), prose-2xl
- `-b|--breakpoint`: sm, md, lg (default), xl, 2xl
- `-c|--color`: slate, gray, zinc, neutral, stone (default)
- `-l|--log-level`: Debug, Information, Warning, Error, Critical, None
