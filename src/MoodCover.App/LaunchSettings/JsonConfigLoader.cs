using System.Text.Json;

namespace MoodCover.App.LaunchSettings;

public static class JsonConfigLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static ConfigArguments Load(string path)
    {
        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<ConfigArguments>(json, Options)
               ?? throw new JsonException("not .json format file");
    }
}