using MoodCover.App.Render.Models;

namespace MoodCover.App.LaunchSettings;

public class CliParser
{

    public static (ConfigArguments Arguments, string? ConfigPath) Parse(string[] args)
    {
        int? width = null;
        int? height = null;
        int? iterations = null;
        int? seed = null;
        int? threads = null;
        string? output = null;
        string? preset = null;
        string? palette = null;
        string? configPath = null;
        double? gamma = null;
        int? symmetryLevel = null;
        int? batchCount = null;
        IReadOnlyList<TransformationParams>? functions = null;
        IReadOnlyList<AffineParams>? affineParams = null;

        if (args.Length % 2 != 0)
        {
            throw new ArgumentException("Arguments must be provided in pairs");
        }

        for (int i = 0; i < args.Length; i += 2)
        {
            string option = args[i];
            string value = args[i + 1];

            if (value.StartsWith("--"))
            {
                throw new ArgumentException($"Missing value for {option}");
            }

            switch (option)
            {
                case "--width":
                    width = ParseInt(option, value);
                    break;
                case "--height":
                    height = ParseInt(option, value);
                    break;
                case "--iterations":
                    iterations = ParseInt(option, value);
                    break;
                case "--seed":
                    seed = ParseInt(option, value);
                    break;
                case "--threads":
                    threads = ParseInt(option, value);
                    break;
                case "--output":
                    output = value;
                    break;
                case "--preset":
                    preset = value;
                    break;
                case "--palette":
                    palette = value;
                    break;
                case "--config":
                    configPath = value;
                    break;
                case "--functions":
                    functions = CliValueParser.ParseFunctions(value);
                    break;
                case "--affine-params":
                    affineParams = CliValueParser.ParseAffineParams(value);
                    break;
                case "--gamma":
                    if (!double.TryParse(value, out double parsedGamma))
                    {
                        throw new ArgumentException("Need a number for gamma");
                    }
                    gamma = parsedGamma;
                    break;
                case "--symmetry":
                    symmetryLevel = ParseInt(option, value);
                    break;
                case "--batch":
                    batchCount = ParseInt(option, value);
                    break;
                default:
                    throw new ArgumentException($"Unknown option: {option}");
            }
        }

        var arguments = new ConfigArguments
        {
            Width = width,
            Height = height,
            Iterations = iterations,
            Seed = seed,
            Threads = threads,
            Output = output,
            Preset = preset,
            Palette = palette,
            Functions = functions,
            AffineParams = affineParams,
            Gamma = gamma,
            SymmetryLevel = symmetryLevel,
            BatchCount = batchCount
        };

        return (arguments, configPath);
    }

    private static int ParseInt(string option, string value)
    {
        if (!int.TryParse(value, out int result))
        {
            throw new ArgumentException($"Expected an integer for {option}: {value}");
        }

        return result;
    }

    public static (ConfigArguments Arguments, string? ConfigPath, IReadOnlyList<int> ThreadCounts) ParseBenchmark(string[] args)
    {
        if (args.Length % 2 != 0)
        {
            throw new ArgumentException("Arguments must be provided in pairs");
        }

        IReadOnlyList<int> threadCounts = [1, 2, 4, 8];
        var renderArgs = new List<string>();

        for (int i = 0; i < args.Length; i += 2)
        {
            string option = args[i];
            string value = args[i + 1];

            if (option == "--threads")
            {
                threadCounts = CliValueParser.ParseThreadCounts(value);
            }
            else
            {
                renderArgs.Add(option);
                renderArgs.Add(value);
            }
        }

        var (arguments, configPath) = Parse(renderArgs.ToArray());
        return (arguments, configPath, threadCounts);
    }
}