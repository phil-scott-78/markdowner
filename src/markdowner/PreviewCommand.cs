using System.Diagnostics;
using Markdig;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.FileProviders;
using MonorailCss;
using Spectre.Console.Cli;
using Westwind.AspNetCore.LiveReload;

namespace Markdowner;

public sealed class PreviewCommand : AsyncCommand<PreviewSettings>
{
    private static readonly Dictionary<string, string> BreakpointToMaxWidth = new()
    {
        ["sm"] = "sm:max-w-xl",
        ["md"] = "md:max-w-2xl",
        ["lg"] = "lg:max-w-4xl",
        ["xl"] = "xl:max-w-5xl",
        ["2xl"] = "2xl:max-w-6xl"
    };

    public override async Task<int> ExecuteAsync(CommandContext context, PreviewSettings settings)
    {
        var markdownFile = Path.GetFullPath(settings.MarkdownFile);
        var markdownDirectory = Path.GetDirectoryName(markdownFile)!;
        var fileName = Path.GetFileName(markdownFile);

        var builder = WebApplication.CreateBuilder();

        ConfigureLogging(builder, settings.LogLevel);

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(System.Net.IPAddress.Loopback, 0);
        });

        builder.Services.AddLiveReload(config =>
        {
            config.FolderToMonitor = markdownDirectory;
            config.ClientFileExtensions = ".md";
        });

        var app = builder.Build();

        app.UseLiveReload();

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(markdownDirectory)
        });

        var pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();

        app.MapGet("/", async () =>
        {
            var markdown = await File.ReadAllTextAsync(markdownFile);
            var htmlContent = Markdown.ToHtml(markdown, pipeline);
            var articleClass = BuildArticleClass(settings);

            var html = $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>{fileName}</title>
                    <style>[placeholder]</style>
                </head>
                <body class="bg-{settings.ColorScheme}-100 min-h-screen">
                    <article class="{articleClass}">
                        {htmlContent}
                    </article>
                </body>
                </html>
                """;

            var cssClasses = CssExtractor.ExtractClasses(html);
            var monorail = new CssFramework();
            var style = monorail.Process(cssClasses);
            var htmlWithStyles = html.Replace("[placeholder]", style);

            return Results.Content(htmlWithStyles, "text/html");
        });

        app.Start();

        var serverAddresses = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses;
        var url = serverAddresses.First();

        Console.WriteLine($"Serving {fileName}");
        Console.WriteLine($"Listening on: {url}");
        Console.WriteLine("Press Ctrl+C to stop");

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            Console.WriteLine($"Could not open browser automatically. Please navigate to {url}");
        }

        await app.WaitForShutdownAsync();

        return 0;
    }

    private static void ConfigureLogging(WebApplicationBuilder builder, LogLevel logLevel)
    {
        if (logLevel == LogLevel.None)
        {
            builder.Logging.ClearProviders();
        }
        else
        {
            builder.Logging.SetMinimumLevel(logLevel);
            builder.Logging.AddConsole();
        }
    }

    private static string BuildArticleClass(PreviewSettings settings)
    {
        var fontClass = $"prose xl:{settings.FontSize}";
        var maxWidthClass = BreakpointToMaxWidth[settings.Breakpoint];
        var color = settings.ColorScheme;

        return $"{fontClass} {maxWidthClass} mx-auto py-8 px-4 " +
               $"prose-headings:text-{color}-900 prose-p:text-{color}-700 " +
               $"prose-a:text-blue-600 prose-code:bg-{color}-100 prose-code:px-1 " +
               $"prose-code:py-0.5 prose-code:rounded prose-pre:bg-{color}-900 " +
               $"prose-pre:text-{color}-100";
    }
}
