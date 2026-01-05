# markdowner

A live-reloading markdown preview server with Tailwind CSS styling.

## Installation

```bash
dotnet tool install -g markdowner
```

## Usage

```bash
markdowner <markdown-file> [OPTIONS]
```

### Options

| Option | Default | Description |
|--------|---------|-------------|
| `-f, --font-size` | `prose-xl` | Font size (prose-sm, prose-base, prose-lg, prose-xl, prose-2xl) |
| `-b, --breakpoint` | `lg` | Max-width breakpoint (sm, md, lg, xl, 2xl) |
| `-c, --color` | `stone` | Color scheme (slate, gray, zinc, neutral, stone) |
| `-l, --log-level` | `None` | Logging level (Debug, Information, Warning, Error, Critical, None) |

### Examples

```bash
# Basic usage
markdowner README.md

# Custom styling
markdowner README.md -f prose-2xl -b xl -c slate
```

The server starts on a random port, opens your browser automatically, and live-reloads when the markdown file changes.
