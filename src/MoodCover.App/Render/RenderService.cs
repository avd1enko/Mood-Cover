using MoodCover.App.LaunchSettings;

namespace MoodCover.App.Render;

public class RenderService
{
    private readonly RenderConfig _renderConfig;
    private int[,] _pixels;
    private readonly AffineTransformService[] _affineTransforms;
    private readonly Func<double, double, double, double, (double, double)>[] _nonlinearTransforms =
    [
        (x, y, c, f) => NonlinearTransformations.Sinusoidal(x, y),
        (x, y, c, f) => NonlinearTransformations.Horseshoe(x, y),
        (x, y, c, f) => NonlinearTransformations.Swirl(x, y),
        (x, y, c, f) => NonlinearTransformations.Popcorn(x, y, c, f)
    ];

    private readonly double[,] _transformationColors;
    private readonly Random _random;
    public readonly int Seed;

    public RenderService(IReadOnlyList<AffineParams> affineParams, RenderConfig renderConfig, int seed = 5)
    {
        _renderConfig = renderConfig;
        _pixels = new int[_renderConfig.Width, _renderConfig.Height];
        _affineTransforms = affineParams.Select(x => new AffineTransformService(x.A, x.B, x.C, x.D, x.E, x.F)).ToArray();
        _transformationColors = new double[_affineTransforms.Length, _nonlinearTransforms.Length];
        Seed = seed;
        _random = new Random(seed);
        
        for (int i = 0; i < _affineTransforms.Length; i++)
        {
            for (int j = 0; j < _nonlinearTransforms.Length; j++)
            {
                _transformationColors[i, j] = _random.NextDouble();
            }
        }
    }

    public void Render()
    {
        int affineIdx = _random.Next(_affineTransforms.Length);
        var affineTransform = _affineTransforms[affineIdx];
        int nonlinearIdx = _random.Next(_nonlinearTransforms.Length);
        var nonlinearTransform = _nonlinearTransforms[nonlinearIdx];
        double startX = _random.NextDouble() * 2 - 1;
        double startY = _random.NextDouble() * 2 - 1;
        double startColor = _random.NextDouble();
        (double newX, double newY, double newColor) = ChaosGame.GetNextPoint(startX, startY, affineTransform, nonlinearTransform, 
            _transformationColors[affineIdx, nonlinearIdx], startColor);
        _pixels[(int)newX, (int)newY] = (int)newColor;
    }
}

public record AffineParams(double A, double B, double C, double D, double E, double F);