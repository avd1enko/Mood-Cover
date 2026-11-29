using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;

var config = new RenderConfig(
    Width: 1920,
    Height: 1080,
    IterationCount: 50_000_000,
    AffineParams:
    [
        new AffineParams(
            0.450333, -0.260000,  0.800000,
            0.260000,  0.450333,  0.000000),

        new AffineParams(
            0.260000, -0.450333,  0.692820,
            0.450333,  0.260000,  0.400000),

        new AffineParams(
            0.000000, -0.520000,  0.400000,
            0.520000,  0.000000,  0.692820),

        new AffineParams(
            -0.260000, -0.450333,  0.000000,
            0.450333, -0.260000,  0.800000),

        new AffineParams(
            -0.450333, -0.260000, -0.400000,
            0.260000, -0.450333,  0.692820),

        new AffineParams(
            -0.520000,  0.000000, -0.692820,
            0.000000, -0.520000,  0.400000),

        new AffineParams(
            -0.450333,  0.260000, -0.800000,
            -0.260000, -0.450333,  0.000000),

        new AffineParams(
            -0.260000,  0.450333, -0.692820,
            -0.450333, -0.260000, -0.400000),

        new AffineParams(
            0.000000,  0.520000, -0.400000,
            -0.520000,  0.000000, -0.692820),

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
        new TransformationParams("sinusoidal", 0),
        new TransformationParams("popcorn", 1)
    ],
    Seed: 369);

var renderer = new RenderService(config);

using var image = renderer.RenderImage();
PngSaverService.Save(image, "result.png");