using MoodCover.IntegrationTests.Support;

namespace MoodCover.IntegrationTests.Mandatory.Mr2;

/// <summary>
/// Интеграционные тесты MR2: запускают собранный исполняемый файл и проверяют
/// валидацию аргументов — невалидный ввод даёт ненулевой код возврата и понятное
/// сообщение об ошибке.
///
/// Разбор JSON-конфига, дефолты и приоритет проверяются юнит-тестами в
/// <c>MoodCover.Tests.Mandatory.Mr2.ConfigTest</c>.
/// </summary>
public class CliValidationTest
{
    [Theory(DisplayName = "width/height/iterations/threads <= 0 -> ненулевой код возврата")]
    [InlineData("--width", "0")]
    [InlineData("--height", "-5")]
    [InlineData("--iterations", "0")]
    [InlineData("--threads", "-1")]
    public void NonPositiveNumbersAreRejected(string option, string value)
    {
        var result = CliRunner.Run(args: [option, value]);

        Assert.NotEqual(0, result.ExitCode);
    }

    [Fact(DisplayName = "Пустой список трансформаций -> ненулевой код возврата")]
    public void EmptyFunctionListIsRejected()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, """{"functions": []}""");
            var result = CliRunner.Run(args: ["--config", path]);
            Assert.NotEqual(0, result.ExitCode);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact(DisplayName = "Неизвестная трансформация -> ненулевой код возврата и сообщение")]
    public void UnknownFunctionIsRejected()
    {
        // Например --functions spiral:1.0 -> stderr содержит "spiral".
        var result = CliRunner.Run(args: ["--functions", "spiral:1.0"]);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("spiral", result.Stderr);
    }

    [Fact(DisplayName = "Output без расширения .png -> ненулевой код возврата")]
    public void OutputWithoutPngExtensionIsRejected()
    {
        string tempDir = Directory.CreateTempSubdirectory().FullName;

        try
        {
            var result = CliRunner.Run(workingDirectory: tempDir, stdin: null, args: ["--output", "result.txt"]);
            Assert.NotEqual(0, result.ExitCode);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact(DisplayName = "CLI --threads имеет приоритет над JSON-конфигом")]
    public void CliOverridesJson()
    {
        // JSON threads=2 + CLI --threads 4 => приложение должно использовать 4 потока.
        string tempDir = Directory.CreateTempSubdirectory().FullName;

        try
        {
            File.WriteAllText(Path.Combine(tempDir, "config.json"), """{"threads": 0}""");
            var result = CliRunner.Run(workingDirectory: tempDir, stdin: null, args: ["--config", "config.json", "--threads", "4"]);
            
            Assert.Equal(0, result.ExitCode);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}