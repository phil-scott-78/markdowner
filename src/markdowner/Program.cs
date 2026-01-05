using Markdowner;
using Spectre.Console.Cli;

var app = new CommandApp<PreviewCommand>();

app.Configure(config =>
{
    config.SetApplicationName("markdowner");
});

return await app.RunAsync(args);
