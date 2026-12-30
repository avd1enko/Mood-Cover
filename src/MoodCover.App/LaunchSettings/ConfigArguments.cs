using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public class ConfigArguments
{
    public int? Width { get; init; }
    public int? Height { get; init; }
    public int? Iterations { get; init; }
    public int? Seed { get; init; }
    public int? Threads { get; init; }
    public string? Output { get; init; }
    public string? Preset { get; init; }
    public string? Palette { get; init; }
    public double? Gamma { get; init; }
    public int? SymmetryLevel { get; init; }
    public int? BatchCount { get; init; }
    public IReadOnlyList<TransformationParams>? Functions { get; init; }
    public IReadOnlyList<AffineParams>? AffineParams { get; init; }
}