using System.Text.Json;
using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;


if (args.Length == 1 && args[0] == "--help")
{
    Console.WriteLine("Launch commands in README.MD");
    return 0;
}
try
{
    var (cli, configPath) = CliParser.Parse(args);
    var json = configPath is null ? new ConfigArguments() : JsonConfigLoader.Load(configPath);

    var (config, output, threads) = ConfigResolver.Resolve(cli, json);

    var renderer = new RenderService(config);
    Console.WriteLine($"Rendering {config.Width}x{config.Height}, with {config.IterationCount} iterations...");
    using var image = renderer.RenderImage();
    PngSaverService.Save(image, output);
    Console.WriteLine($"Saved png to {output}, take a look!");

    return 0;
}
catch (Exception ex) when (ex is ArgumentException or FormatException or JsonException
        or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}