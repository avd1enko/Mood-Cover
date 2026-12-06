using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public class ConfigResolver
{
    public static (RenderConfig Render, string Output, int Threads) Resolve(ConfigArguments cli, ConfigArguments json)
    {
        int threads = cli.Threads ?? json.Threads ?? 1;

        if (threads <= 0)
        {
            throw new ArgumentException("Threads must be > 0");
        }

        string presetName = cli.Preset ?? json.Preset ?? "chill";
        MoodPreset preset = MoodPreset.Get(presetName);

        var render = new RenderConfig(
            Width: cli.Width ?? json.Width ?? preset.Width,
            Height: cli.Height ?? json.Height ?? preset.Height,
            IterationCount: cli.Iterations ?? json.Iterations ?? preset.Iterations,
            Functions: cli.Functions ?? json.Functions ?? preset.Functions,
            AffineParams: cli.AffineParams ?? json.AffineParams ??
            [
                new AffineParams(0.5, 0, 0, 0, 0.5, 0),
                new AffineParams(-0.4, 0.3, 0.2, 0.3, 0.4, -0.1),
                new AffineParams(0.3, -0.5, -0.2, 0.5, 0.3, 0.1)
            ],
            Seed: cli.Seed ?? json.Seed ?? 5,
            Palette: cli.Palette ?? json.Palette ?? preset.Palette ?? "warm",
            Gamma: cli.Gamma ?? json.Gamma ?? 1.0,
            SymmetryLevel: cli.SymmetryLevel ?? json.SymmetryLevel ?? 1);

        string output = cli.Output ?? json.Output ?? "result.png";
        return (render, output, threads);
    }
}