using MoodCover.App.LaunchSettings;
using MoodCover.App.Render.Models;
using MoodCover.App.Render.Transformations;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MoodCover.App.Render.ImageRender;

public class RenderService
{
    private readonly RenderConfig _renderConfig;
    private PixelModel[,] _pixels;
    private readonly AffineTransformService[] _affineTransforms;
    private readonly WeightedSelector _weightedSelector;

    private readonly Func<double, double, double, double, (double, double)>[]
        _nonlinearTransforms;

    private readonly double[,] _transformationColors;
    private readonly Random _random;

    public RenderService(RenderConfig renderConfig)
    {
        ArgumentNullException.ThrowIfNull(renderConfig);

        if (renderConfig.Width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(renderConfig.Width), "Width must be > 0");
        }

        if (renderConfig.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(renderConfig.Height), "Height must be > 0");
        }

        if (renderConfig.IterationCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(renderConfig.IterationCount), "IterationCount must be > 0");
        }

        ArgumentNullException.ThrowIfNull(renderConfig.AffineParams);

        if (renderConfig.AffineParams.Count == 0)
        {
            throw new ArgumentException("Must be at least one affine parameter", nameof(renderConfig.AffineParams));
        }
        _renderConfig = renderConfig;
        _pixels = new PixelModel[_renderConfig.Width, _renderConfig.Height];
        _affineTransforms = renderConfig.AffineParams.Select(x => new AffineTransformService(x.A, x.B, x.C, x.D, x.E, x.F)).ToArray();
        
        
        ArgumentNullException.ThrowIfNull(renderConfig.Functions);

        if (renderConfig.Functions.Count == 0)
        {
            throw new ArgumentException("At least one transformation is required", nameof(renderConfig.Functions));
        }

        foreach (var function in renderConfig.Functions)
        {
            if (!double.IsFinite(function.Weight) || function.Weight <= 0)
            {
                throw new ArgumentException("Weight must be finite and positive", nameof(renderConfig.Functions));
            }
        }
        
        _weightedSelector = new WeightedSelector(renderConfig.Functions);

        _nonlinearTransforms = renderConfig.Functions.Select(function => ResolveTransformation(function.Name)).ToArray();
        
        _transformationColors = new double[_affineTransforms.Length, _nonlinearTransforms.Length];
        _random = new Random(renderConfig.Seed);

        for (int i = 0; i < _affineTransforms.Length; i++)
        {
            for (int j = 0; j < _nonlinearTransforms.Length; j++)
            {
                _transformationColors[i, j] = _random.NextDouble();
            }
        }
    }

    private void GeneratePoints()
    {
        const int warmupIters = 20;
        double X = _random.NextDouble() * 2 - 1;
        double Y = _random.NextDouble() * 2 - 1;
        double Color = _random.NextDouble();

        for (int i = 0; i < _renderConfig.IterationCount + warmupIters; i++)
        {
            int affineIdx = _random.Next(_affineTransforms.Length);
            var affineTransform = _affineTransforms[affineIdx];
            int nonlinearIdx = _weightedSelector.SelectTransformationIndex(_random);
            var nonlinearTransform = _nonlinearTransforms[nonlinearIdx];
            (X, Y, Color) = ChaosGame.GetNextPoint(X, Y, affineTransform, nonlinearTransform,
                _transformationColors[affineIdx, nonlinearIdx], Color);

            if (i >= warmupIters)
            {
                RegisterCords(X, Y, Color);
            }
        }
    }
    

    public Image<Rgb24> RenderImage()
    {
        GeneratePoints();
        return ImageGenerator.GenerateImage(_pixels);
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
            return (160 * t, 0, 255);
        }

        double u = (color - 0.5) * 2;
        return (160 + 95 * u, 0, 255 * (1 - u));
    }
    private static Func<double, double, double, double, (double, double)>
        ResolveTransformation(string name)
    {
        return name switch
        {
            "sinusoidal" => (x, y, c, f) => NonlinearTransformations.Sinusoidal(x, y),
            "horseshoe" => (x, y, c, f) => NonlinearTransformations.Horseshoe(x, y),
            "swirl" => (x, y, c, f) => NonlinearTransformations.Swirl(x, y),
            "popcorn" => NonlinearTransformations.Popcorn,
            _ => throw new ArgumentException("Unknown transformation", nameof(name))
        };
    }
}