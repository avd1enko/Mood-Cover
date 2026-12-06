using MoodCover.App.LaunchSettings;
using MoodCover.App.Render.ImageRender;

namespace MoodCover.Tests.Mandatory.Mr3;

/// <summary>
/// Обязательные юнит-тесты MR3: многопоточный рендер «в памяти» — без гонок
/// и с воспроизводимым результатом для фиксированного числа потоков.
///
/// Проверка benchmark-отчёта через настоящий CLI лежит в
/// <c>MoodCover.IntegrationTests.Mandatory.Mr3.CliBenchmarkTest</c>.
/// </summary>
public class MultithreadingTest
{
    [Theory(DisplayName = "Рендер на 2 и 4 потоках даёт ненулевой буфер пикселей")]
    [InlineData(2)]
    [InlineData(4)]
    public void MultithreadedRenderProducesNonEmptyBuffer(int threads)
    {
        
        var config = new RenderConfig( 
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams: [new(0.5, 0, -0.5, 0, 0.5, -0.5),
                new(0.5, 0, 0.5, 0, 0.5, 0.5)],
            Functions: [new("sinusoidal", 1)],
            Seed: 369);
        using var image = new RenderService(config).RenderImage(threads);
        for (int i = 0; i < image.Height; i++)
        {
            for (int j = 0; j < image.Width; j++)
            {
                if (image[j, i].R != 0 || image[j, i].G != 0 || image[j, i].B != 0)
                {
                    return;
                }
            }
        }
        Assert.Fail($"Рендер на {threads} потоках дал пустой буфер");
    }

    [Fact(DisplayName = "Одинаковый конфиг + seed + число потоков дают одинаковый результат")]
    public void ResultIsReproducibleForFixedThreadCount()
    {
        var config = new RenderConfig( 
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams: [new(0.5, 0, -0.5, 0, 0.5, -0.5),
                new(0.5, 0, 0.5, 0, 0.5, 0.5)],
            Functions: [new("sinusoidal", 1)],
            Seed: 369);
        using var image1 = new RenderService(config).RenderImage(3);
        using var image2 = new RenderService(config).RenderImage(3);
        for (int i = 0; i < image1.Height; i++)
        {
            for (int j = 0; j < image1.Width; j++)
            {
                if (image1[j, i].R != image2[j, i].R || image1[j, i].G != image2[j, i].G || image1[j, i].B != image2[j, i].B)
                {
                    Assert.Fail($"Избражения не совпали в пикселе x:{j}, y:{i}");
                }
            }
        }
    }

    [Fact(DisplayName = "При многопоточном рендере нет исключений конкурентного доступа")]
    public void NoConcurrentAccessExceptions()
    {
        var config = new RenderConfig(
            Width: 32,
            Height: 32,
            IterationCount: 2000,
            AffineParams:
            [
                new(0.5, 0, -0.5, 0, 0.5, -0.5),
                new(0.5, 0, 0.5, 0, 0.5, 0.5)
            ],
            Functions: [new("sinusoidal", 1)],
            Seed: 369);

        var renderer = new RenderService(config);
        for (int i = 0; i < 10; i++)
        {
            using var image = renderer.RenderImage(4);
        }
    }
}