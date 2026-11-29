using MoodCover.App.LaunchSettings;

namespace MoodCover.Tests.Mandatory.Mr2;

/// <summary>
/// Обязательные юнит-тесты MR2: чтение JSON-конфига, дефолты и приоритет
/// CLI над конфигом. Вызывают логику разбора конфига напрямую.
///
/// Валидация значений через настоящий CLI (ненулевой код возврата) лежит в
/// <c>MoodCover.IntegrationTests.Mandatory.Mr2.CliValidationTest</c>.
/// </summary>
public class ConfigTest
{
    [Fact(DisplayName = "Параметры читаются из JSON-конфига")]
    public void ParametersAreReadFromJson()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, """{"width": 800, "output": "test.png"}""");

            var config = JsonConfigLoader.Load(path);

            Assert.Equal(800, config.Width);
            Assert.Equal("test.png", config.Output);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact(DisplayName = "Невалидный JSON отклоняется")]
    public void InvalidJsonIsRejected()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, """{"width": abc }""");
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => JsonConfigLoader.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact(DisplayName = "Дефолты заполняют пропущенные поля конфига")]
    public void DefaultsFillTheGaps()
    {
        var json = new ConfigArguments { Width = 800 };

        var (config, output, threads) = ConfigResolver.Resolve(new ConfigArguments(), json);

        Assert.Equal(800, config.Width);
        Assert.Equal(1080, config.Height);
        Assert.Equal(5, config.Seed);
    }

    [Fact(DisplayName = "CLI-параметры имеют приоритет над JSON-конфигом")]
    public void CliOverridesJson()
    {
        // JSON threads=2 + CLI --threads 4 => threads = 4
        var json = new ConfigArguments { Threads = 2 };
        var (cli, _) = CliParser.Parse(["--threads", "4"]);

        var (config, output, threads) = ConfigResolver.Resolve(cli, json);

        Assert.Equal(4, threads);
    }
}