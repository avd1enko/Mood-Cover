using System.Net;
using System.Text;
using System.Text.Json;
using MoodCover.App.LaunchSettings;

namespace MoodCover.App;

internal sealed class HtmlBenchmarkReport
{
    private readonly StringBuilder _content = new();

    public HtmlBenchmarkReport(RenderConfig config)
    {
        string configJson = JsonSerializer.Serialize(config);

        _content.AppendLine(
            $"""
             <!doctype html>
             <meta charset="utf-8">
             <title>MoodCover benchmark</title>
             <h1>MoodCover benchmark</h1>
             <p>Seed: {config.Seed}</p>
             <p>{WebUtility.HtmlEncode(configJson)}</p>
             <table>
             <tr><th>Threads</th><th>Time ms</th><th>Speedup</th><th>PNG path</th></tr>
             """);
    }

    public void AddRow(int threads, double timeMs, double speedup, string pngName)
    {
        _content.AppendLine($"<tr><td>{threads}</td><td>{timeMs:F2}</td><td>{speedup:F2}</td><td>{WebUtility.HtmlEncode(pngName)}</td></tr>");
    }

    public string Build()
    {
        return _content + "</table>";
    }
}