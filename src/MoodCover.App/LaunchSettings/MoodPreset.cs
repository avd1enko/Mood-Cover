using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public record MoodPreset(
    int Width,
    int Height,
    int Iterations,
    string Palette,
    IReadOnlyList<TransformationParams> Functions)
{
    public static MoodPreset Get(string name)
    {
        return name switch
        {
            "chill" => new(1920, 1080, 2500, "warm",
                [new("swirl", 1.0), new("horseshoe", 0.8), new("sinusoidal", 0.4)]),

            "energy" => new(1920, 1080, 5000, "neon",
                [new("horseshoe", 1.0), new("popcorn", 0.8)]),

            "focus" => new(1920, 1080, 3000, "cold",
                [new("sinusoidal", 1.0), new("swirl", 0.5)]),

            "party" => new(1920, 1080, 7000, "neon",
                [new("popcorn", 1.0), new("swirl", 0.8), new("horseshoe", 0.6)]),

            _ => throw new ArgumentException($"Unknown preset: {name}")
        };
    }
}