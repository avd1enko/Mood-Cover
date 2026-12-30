using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public record RenderConfig(
    int Width,
    int Height,
    int IterationCount,
    IReadOnlyList<AffineParams> AffineParams,
    IReadOnlyList<TransformationParams> Functions,
    int Seed,
    string Palette = "warm",
    double Gamma = 1.0,
    int SymmetryLevel = 1);