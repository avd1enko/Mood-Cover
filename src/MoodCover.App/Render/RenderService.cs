namespace MoodCover.App.Render;

public class RenderService
{
    private readonly AffineTransformService[] _affineTransforms;

    private readonly Func<double, double, double, double, (double, double)>[] _nonlinearTransforms =
    [
        (x, y, c, f) => NonlinearTransformations.Sinusoidal(x, y),
        (x, y, c, f) => NonlinearTransformations.Horseshoe(x, y),
        (x, y, c, f) => NonlinearTransformations.Swirl(x, y),
        (x, y, c, f) => NonlinearTransformations.Popcorn(x, y, c, f)
    ];

    public readonly int Seed;

    public RenderService(IReadOnlyList<AffineParams> affineParams, int seed = 5)
    {
        _affineTransforms = affineParams.Select(x => new AffineTransformService(x.A, x.B, x.C, x.D, x.E, x.F)).ToArray();
        Seed = seed;
    }

    public void Render()
    {
        var random = new Random(Seed);
        int affineIdx = random.Next(_affineTransforms.Length);
        var affineTransform = _affineTransforms[affineIdx];
        int nonlinearIdx = random.Next(_nonlinearTransforms.Length);
        var nonlinearTransform = _nonlinearTransforms[nonlinearIdx];
        double startX = random.NextDouble() * 2 - 1;
        double startY = random.NextDouble() * 2 - 1;
        (double newX, double newY) = ChaosGame.GetNextPoint(startX, startY, affineTransform, nonlinearTransform);
    }
}

public record AffineParams(
    double A,
    double B,
    double C,
    double D,
    double E,
    double F);