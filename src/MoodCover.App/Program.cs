using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;


if (args.Length == 1 && args[0] == "--help")
{
    Console.WriteLine("mood cover --seed <seed>");
    return 0;
}

int seed = 369;

if (args.Length > 0 && (args.Length != 2 || args[0] != "--seed" || !int.TryParse(args[1], out seed)))
{
    return 1;
}

var config = new RenderConfig(
    Width: 1920,
    Height: 1080,
    IterationCount: 1_000,
    AffineParams:
    [
        new AffineParams(
            0.450333, -0.260000,  0.800000,
            0.260000,  0.450333,  0.000000),

        new AffineParams(
            0.260000,  0.450333,  0.000000,
            -0.450333,  0.260000, -0.800000),

        new AffineParams(
            0.450333,  0.260000,  0.400000,
            -0.260000,  0.450333, -0.692820),

        new AffineParams(
            0.520000,  0.000000,  0.692820,
            0.000000,  0.520000, -0.400000)
    ],
    Functions:
    [
        new TransformationParams("swirl", 3),
        new TransformationParams("popcorn", 1),
        new TransformationParams("sinusoidal", 0.0001),
        new TransformationParams("horseshoe", 0.0001)
    ],
    Seed: seed);

var renderer = new RenderService(config);

using var image = renderer.RenderImage();
PngSaverService.Save(image, "result.png");
return 0;