using MoodCover.App.LaunchSettings;

namespace MoodCover.App.Render;

public class RenderService
{
    private readonly RenderConfig _renderConfig;
    private PixelAccumulator[,] _pixels;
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
        _pixels = new PixelAccumulator[_renderConfig.Width, _renderConfig.Height];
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
        RegisterCords(newX, newY, newColor);
    }

    /// <summary>
    /// Для масштабирования double координат преобразований в int пиксели
    /// было решено использовать окно просмотра [-3;3)
    /// выбранная координата будет преобразовываться в индекс пикселя по формуле ниже
    /// </summary>
    private void RegisterCords(double x, double y, double color)
    {
        const double min = -3;
        const double max = 3;

        if (double.IsFinite(x) && double.IsFinite(y))
        {
            if (x < min || x >= max || y < min || y >= max)
            {
                return;
            }

            int pixelX = (int)((x - min) / (max - min) * _renderConfig.Width);
            int pixelY = (int)((y - min) / (max - min) * _renderConfig.Height);
            var (r, g, b) = GetColor(color);
            _pixels[pixelX, pixelY].SumR += r;
            _pixels[pixelX, pixelY].SumG += g;
            _pixels[pixelX, pixelY].SumB += b;
            _pixels[pixelX, pixelY].Hits++;
        }
    }
    private static (double R, double G, double B) GetColor(double color)
    {
        if (color <= 0.5)
        {
            double t = color * 2;
            return (255 * (1 - t), 255 * t, 0);
        }

        double u = (color - 0.5) * 2;
        return (0, 255 * (1 - u), 255 * u);
    }
}

public record AffineParams(double A, double B, double C, double D, double E, double F);

public struct PixelAccumulator
{
    public double SumR;
    public double SumG;
    public double SumB;
    public int Hits;
}
