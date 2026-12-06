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
    private readonly ColorPalette _colorPalette;
    private readonly Func<double, double, double, double, (double, double)>[]
        _nonlinearTransforms;

    private readonly double[,] _transformationColors;
    private readonly (double Cos, double Sin)[] _symmetryRotations;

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
        _affineTransforms = renderConfig.AffineParams.Select(parameters => new AffineTransformService(parameters)).ToArray();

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
        if (renderConfig.Gamma <= 0)
        {
            throw new ArgumentException("Gamma must be > 0");
        }
        if (renderConfig.SymmetryLevel <= 0)
        {
            throw new ArgumentException("SymmetryLevel must be > 0");
        }

        _symmetryRotations = new (double Cos, double Sin)[renderConfig.SymmetryLevel - 1];

        for (int i = 0; i < _symmetryRotations.Length; i++)
        {
            double angle = 2 * Math.PI * (i + 1) / renderConfig.SymmetryLevel;
            _symmetryRotations[i] = (Math.Cos(angle), Math.Sin(angle));
        }

        _weightedSelector = new WeightedSelector(renderConfig.Functions);

        _nonlinearTransforms = renderConfig.Functions.Select(function => ResolveTransformation(function.Name)).ToArray();
        _colorPalette = ColorPalette.Get(_renderConfig.Palette);
        _pixels = new PixelModel[_renderConfig.Width, _renderConfig.Height];
        _transformationColors = new double[_affineTransforms.Length, _nonlinearTransforms.Length];
    }

    private void GeneratePoints(Random random, PixelModel[,] pixels, int iterations)
    {
        const int warmupIters = 20;
        double x = random.NextDouble() * 2 - 1;
        double y = random.NextDouble() * 2 - 1;
        double color = random.NextDouble();

        for (int i = 0; i < iterations + warmupIters; i++)
        {
            int affineIdx = random.Next(_affineTransforms.Length);
            var affineTransform = _affineTransforms[affineIdx];
            int nonlinearIdx = _weightedSelector.SelectTransformationIndex(random);
            var nonlinearTransform = _nonlinearTransforms[nonlinearIdx];
            (x, y, color) = ChaosGame.GetNextPoint(x, y, affineTransform, nonlinearTransform,
                _transformationColors[affineIdx, nonlinearIdx], color);

            if (i >= warmupIters)
            {
                RegisterCords(pixels, x, y, color);

                foreach (var (cos, sin) in _symmetryRotations)
                {
                    double rotatedX = x * cos - y * sin;
                    double rotatedY = x * sin + y * cos;
                    RegisterCords(pixels, rotatedX, rotatedY, color);
                }
            }
        }
    }

    private void GeneratePixels(int threadCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threadCount);

        int partCount = Math.Min(threadCount, _renderConfig.IterationCount);
        int iterationsPerPart = _renderConfig.IterationCount / partCount;
        int intersLeft = _renderConfig.IterationCount % partCount;

        var randoms = new Random[partCount];
        randoms[0] = new Random(_renderConfig.Seed);

        for (int i = 0; i < _affineTransforms.Length; i++)
        {
            for (int j = 0; j < _nonlinearTransforms.Length; j++)
            {
                _transformationColors[i, j] = randoms[0].NextDouble();
            }
        }

        var seedGenerator = new Random(_renderConfig.Seed);
        for (int part = 1; part < partCount; part++)
        {
            randoms[part] = new Random(seedGenerator.Next());
        }

        var buffers = new PixelModel[partCount][,];

        Parallel.For(0, partCount, part =>
        {
            int iterations = iterationsPerPart + (part == partCount - 1 ? intersLeft : 0);
            var buffer = new PixelModel[_renderConfig.Width, _renderConfig.Height];

            GeneratePoints(randoms[part], buffer, iterations);
            buffers[part] = buffer;
        });

        var pixels = buffers[0];

        for (int part = 1; part < partCount; part++)
        {
            var buffer = buffers[part];

            for (int x = 0; x < _renderConfig.Width; x++)
            {
                for (int y = 0; y < _renderConfig.Height; y++)
                {
                    var pixel = buffer[x, y];
                    pixels[x, y].Hits += pixel.Hits;
                    pixels[x, y].SumR += pixel.SumR;
                    pixels[x, y].SumG += pixel.SumG;
                    pixels[x, y].SumB += pixel.SumB;
                }
            }
        }

        _pixels = pixels;
    }

    public Image<Rgb24> RenderImage(int threadCount = 1)
    {
        GeneratePixels(threadCount);
        return ImageGenerator.GenerateImage(_pixels, _renderConfig.Gamma);
    }

    /// <summary>
    /// Для масштабирования double координат преобразований в int пиксели
    /// было решено использовать окно просмотра [-3;3)
    /// выбранная координата будет преобразовываться в индекс пикселя по формуле ниже
    /// </summary>
    private void RegisterCords(PixelModel[,] pixels, double x, double y, double color)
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
            var (r, g, b) = _colorPalette.GetColor(color);
            pixels[pixelX, pixelY].SumR += r;
            pixels[pixelX, pixelY].SumG += g;
            pixels[pixelX, pixelY].SumB += b;
            pixels[pixelX, pixelY].Hits++;
        }
    }

    private static Func<double, double, double, double, (double, double)> ResolveTransformation(string name)
    {
        return name switch
        {
            "sinusoidal" => (x, y, c, f) => NonlinearTransformations.Sinusoidal(x, y),
            "horseshoe" => (x, y, c, f) => NonlinearTransformations.Horseshoe(x, y),
            "swirl" => (x, y, c, f) => NonlinearTransformations.Swirl(x, y),
            "spherical" => (x, y, c, f) => NonlinearTransformations.Spherical(x, y),
            "popcorn" => NonlinearTransformations.Popcorn,
            _ => throw new ArgumentException($"Unknown transformation: {name}", nameof(name))
        };
    }
}