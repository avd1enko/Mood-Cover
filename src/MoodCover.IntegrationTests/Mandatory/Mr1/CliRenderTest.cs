using MoodCover.IntegrationTests.Support;
using SixLabors.ImageSharp;

namespace MoodCover.IntegrationTests.Mandatory.Mr1;

/// <summary>
/// Интеграционные тесты MR1: запускают собранный исполняемый файл отдельным
/// процессом и проверяют создание PNG-файла по конфигу.
///
/// Формулы аффинного преобразования и трансформаций проверяются юнит-тестами
/// в <c>MoodCover.Tests.Mandatory.Mr1.RendererTest</c>.
/// </summary>
public class CliRenderTest
{
    [Fact(DisplayName = "PNG создан, не пуст и имеет размер из конфига")]
    public void PngIsCreatedWithConfiguredSize()
    {
        // Запусти приложение с рабочей директорией @TempDir и проверь result.png.
        string tempDir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var result = CliRunner.Run(workingDirectory: tempDir, stdin: null, args: []);

            string outputPath = Path.Combine(tempDir, "result.png");

            Assert.True(File.Exists(outputPath));
            Assert.True(new FileInfo(outputPath).Length > 0);

            using var image = Image.Load(outputPath);

            Assert.Equal(1920, image.Width);
            Assert.Equal(1080, image.Height);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact(DisplayName = "Одинаковые входные параметры дают одинаковый PNG-файл")]
    public void SameInputsProduceSamePng()
    {
        string firstDirectory = Directory.CreateTempSubdirectory().FullName;
        string secondDirectory = Directory.CreateTempSubdirectory().FullName;

        try
        {
            CliRunner.Run(workingDirectory: firstDirectory, stdin: null, args: []);
            CliRunner.Run(workingDirectory: secondDirectory, stdin: null, args: []);

            byte[] first = File.ReadAllBytes(Path.Combine(firstDirectory, "result.png"));
            byte[] second = File.ReadAllBytes(Path.Combine(secondDirectory, "result.png"));

            Assert.Equal(first, second);
        }
        finally
        {
            Directory.Delete(firstDirectory, recursive: true);
            Directory.Delete(secondDirectory, recursive: true);
        }
    }

    [Fact(DisplayName = "Разный seed даёт разный PNG-файл")]
    public void DifferentSeedProducesDifferentPng()
    {
        string tempDir = Directory.CreateTempSubdirectory().FullName;

        try
        {
            string firstDir = Directory.CreateDirectory(Path.Combine(tempDir, "first")).FullName;
            string secondDir = Directory.CreateDirectory(Path.Combine(tempDir, "second")).FullName;

            CliRunner.Run(workingDirectory: firstDir, stdin: null, args: ["--seed", "1"]);
            CliRunner.Run(workingDirectory: secondDir, stdin: null, args: ["--seed", "2"]);

            byte[] firstPng = File.ReadAllBytes(Path.Combine(firstDir, "result.png"));
            byte[] secondPng = File.ReadAllBytes(Path.Combine(secondDir, "result.png"));

            Assert.False(firstPng.SequenceEqual(secondPng));
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}