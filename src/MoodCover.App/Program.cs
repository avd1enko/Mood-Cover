using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;

var (cli, configPath) = CliParser.Parse(args);
var json = configPath is null ? new ConfigArguments() : JsonConfigLoader.Load(configPath);

var (config, output, threads) = ConfigResolver.Resolve(cli, json);

var renderer = new RenderService(config);
using var image = renderer.RenderImage();
PngSaverService.Save(image, output);