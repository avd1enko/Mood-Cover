using MoodCover.App.Render;

namespace MoodCover.App.LaunchSettings;

public record RenderConfig(
    int Width,
    int Height,
    int IterationCount,
    int Seed,
    IReadOnlyList<AffineParams> AffineParams
    );