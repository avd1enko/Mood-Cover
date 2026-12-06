using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;
using MoodCover.App.Render.Transformations;

namespace MoodCover.Tests.Mandatory.Mr1;

/// <summary>
/// Обязательные юнит-тесты MR1: формулы аффинного преобразования,
/// трансформации и воспроизводимость по seed.
///
/// Вызывают классы рендерера напрямую (в памяти), без запуска приложения.
/// Проверки создания PNG-файла лежат в <c>MoodCover.IntegrationTests.Mandatory.Mr1.CliRenderTest</c>.
/// </summary>
public class RendererTest
{
    [Fact(DisplayName = "Аффинное преобразование считается по формуле на известных числах")]
    public void AffineTransformFollowsFormula()
    {
        // xNew = a * x + b * y + c
        // yNew = d * x + e * y + f
        var parameters = new AffineParams(1, 2, 3, 4, 5, 6);
        double x = 0.5;
        double y = 0.25;
        var affineTransformService = new AffineTransformService(parameters);

        (double xNew, double yNew) = affineTransformService.Transform(x, y);
        double expectedXnew = parameters.A * x + parameters.B * y + parameters.C;
        double expectedYnew = parameters.D * x + parameters.E * y + parameters.F;

        Assert.Equal(expectedXnew, xNew);
        Assert.Equal(expectedYnew, yNew);
    }

    [Fact(DisplayName = "Каждая трансформация переводит фиксированную точку в посчитанное вручную значение")]
    public void EveryVariationMatchesExpectedPoint()
    {
        // Ожидаемые значения считай на бумаге, а не «как получилось у программы».
        double x = 0.5;
        double y = 0.25;

        var (sinusoidalX, sinusoidalY) = NonlinearTransformations.Sinusoidal(x, y);
        Assert.Equal(0.47943, sinusoidalX, precision: 5);
        Assert.Equal(0.24740, sinusoidalY, precision: 5);

        var (popcornX, popcornY) = NonlinearTransformations.Popcorn(x, y, c: 0.2, f: 0.3);
        Assert.Equal(0.66051, popcornX, precision: 5);
        Assert.Equal(0.54981, popcornY, precision: 5);

        var (horseshoeX, horseshoeY) = NonlinearTransformations.Horseshoe(x, y);
        Assert.Equal(0.33541, horseshoeX, precision: 5);
        Assert.Equal(0.44721, horseshoeY, precision: 5);

        var (swirlX, swirlY) = NonlinearTransformations.Swirl(x, y);
        Assert.Equal(-0.08417, swirlX, precision: 5);
        Assert.Equal(0.55264, swirlY, precision: 5);
        
        var (sphericalX, sphericalY) = NonlinearTransformations.Spherical(x, y);
        Assert.Equal(1.6, sphericalX);
        Assert.Equal(0.8, sphericalY);
    }

    [Fact(DisplayName = "Одинаковый конфиг и seed дают одинаковый результат (в памяти)")]
    public void SameSeedProducesSameResult()
    {
        var config = new RenderConfig(
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams:
            [
                new AffineParams(0.5, 0, -0.5, 0, 0.5, -0.5),
                new AffineParams(0.5, 0, 0.5, 0, 0.5, 0.5)
            ],
            Functions: [new TransformationParams("sinusoidal", 1)],
            Seed: 369);

        using var firstImage = new RenderService(config).RenderImage();
        using var secondImage = new RenderService(config).RenderImage();

        for (int y = 0; y < firstImage.Height; y++)
        {
            for (int x = 0; x < firstImage.Width; x++)
            {
                Assert.Equal(firstImage[x, y], secondImage[x, y]);
            }
        }
    }

    [Fact(DisplayName = "Разный seed даёт разный результат")]
    public void DifferentSeedProducesDifferentResult()
    {
        var config1 = new RenderConfig(
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams:
            [
                new AffineParams(0.5, 0, -0.5, 0, 0.5, -0.5),
                new AffineParams(0.5, 0, 0.5, 0, 0.5, 0.5)
            ],
            Functions: [new TransformationParams("sinusoidal", 1)],
            Seed: 369);
        var config2 = new RenderConfig(
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams:
            [
                new AffineParams(0.5, 0, -0.5, 0, 0.5, -0.5),
                new AffineParams(0.5, 0, 0.5, 0, 0.5, 0.5)
            ],
            Functions: [new TransformationParams("sinusoidal", 1)],
            Seed: 1);

        using var firstImage = new RenderService(config1).RenderImage();
        using var secondImage = new RenderService(config2).RenderImage();

        for (int y = 0; y < firstImage.Height; y++)
        {
            for (int x = 0; x < firstImage.Width; x++)
            {
                if (!firstImage[x, y].Equals(secondImage[x, y]))
                {
                    return;
                }
            }
        }

        Assert.Fail("Same image for different seeds");
    }
}