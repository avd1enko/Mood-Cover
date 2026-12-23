using System.Text.Json;
using MoodCover.App.LaunchSettings;
using MoodCover.App.Render;
using MoodCover.App.Render.ImageRender;
using MoodCover.App.Render.Models;
using System.Diagnostics;
using System.Text;


if (args.Length == 1 && args[0] == "--help")
{
    Console.WriteLine("Launch commands in README.MD");
    return 0;
}
try
{
    if (args.Length > 0 && args[0] == "benchmark")
    {
        RunBenchmark(args[1..]);
        return 0;
    }
    var (cli, configPath) = CliParser.Parse(args);
    var json = configPath is null ? new ConfigArguments() : JsonConfigLoader.Load(configPath);

    var (config, output, threads) = ConfigResolver.Resolve(cli, json);
    PngSaverService.ValidateFormat(output);
    var renderer = new RenderService(config);
    Console.WriteLine($"Rendering {config.Width}x{config.Height}, with {config.IterationCount} iterations...");
    using var image = renderer.RenderImage(threads);
    PngSaverService.Save(image, output);
    Console.WriteLine($"Saved png to {output}, take a look!");

    return 0;
}
catch (Exception ex) when (ex is ArgumentException or FormatException or JsonException
        or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
static void RunBenchmark(string[] benchmarkArgs)
{
    var (cli, configPath, threadCounts) = CliParser.ParseBenchmark(benchmarkArgs);
    var json = configPath is null ? new ConfigArguments() : JsonConfigLoader.Load(configPath);
    var (config, output, threads) = ConfigResolver.Resolve(cli, json);

    var renderer = new RenderService(config);

    string reportPath = cli.Output ?? "benchmark.md";
    string? outputDirectory = Path.GetDirectoryName(reportPath);

    if (!string.IsNullOrEmpty(outputDirectory))
    {
        Directory.CreateDirectory(outputDirectory);
    }

    var report = new StringBuilder();
    report.AppendLine("# MoodCover benchmark");
    report.AppendLine();
    report.AppendLine($"Seed: {config.Seed}");
    report.AppendLine();
    report.AppendLine("```json");
    report.AppendLine(JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
    report.AppendLine("```");
    report.AppendLine();
    report.AppendLine("| Threads | Time ms | Speedup | Png path |");
    report.AppendLine("| --- | --- | --- | --- |");

    double oneThreadTime = 0;

    foreach (int threadCount in threadCounts.Where(count => count != 1).Distinct().Prepend(1))
    {
        var stopwatch = Stopwatch.StartNew();
        using var image = renderer.RenderImage(threadCount);
        stopwatch.Stop();

        double timeMs = stopwatch.Elapsed.TotalMilliseconds;
        if (threadCount == 1)
        {
            oneThreadTime = timeMs;
        }
        string pngPath = Path.ChangeExtension(reportPath, $"threads-{threadCount}.png");
        PngSaverService.Save(image, pngPath);

        double speedup = oneThreadTime / timeMs;
        report.AppendLine(FormattableString.Invariant($"| {threadCount} | {timeMs:F2} | {speedup:F2} | {Path.GetFileName(pngPath)} |"));
        Console.WriteLine($"Потоков: {threadCount}, время: {timeMs:F2} мс");
    }
    File.WriteAllText(reportPath, report.ToString());
}