using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public static class CliValueParser
{
    public static IReadOnlyList<TransformationParams> ParseFunctions(string value)
    {
        var functions = new List<TransformationParams>();

        foreach (string item in value.Split(','))
        {
            string[] parts = item.Split(':');

            if (parts.Length != 2 || parts[0].Length == 0 || !double.TryParse(parts[1], out double weight))
            {
                throw new ArgumentException($"Expected name:weight for --functions: {item}");
            }

            functions.Add(new TransformationParams(parts[0], weight));
        }

        return functions;
    }

    public static IReadOnlyList<AffineParams> ParseAffineParams(string value)
    {
        var affineParams = new List<AffineParams>();

        foreach (string item in value.Split(';'))
        {
            string[] parts = item.Split(',');

            if (parts.Length != 6)
            {
                throw new ArgumentException("Must have 6 parameters");
            }

            affineParams.Add(new AffineParams(
                double.Parse(parts[0]),
                double.Parse(parts[1]),
                double.Parse(parts[2]),
                double.Parse(parts[3]),
                double.Parse(parts[4]),
                double.Parse(parts[5])));
        }

        return affineParams;
    }

    public static IReadOnlyList<int> ParseThreadCounts(string value)
    {
        var threadCounts = new List<int>();
        foreach (string item in value.Split(','))
        {
            if (!int.TryParse(item, out int count) || count <= 0)
            {
                throw new ArgumentException($"Expected positive integers for --threads: {value}");
            }
            threadCounts.Add(count);
        }
        return threadCounts;
    }
}