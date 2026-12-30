using SixLabors.ImageSharp.PixelFormats;

namespace MoodCover.App.Render.ImageRender;

internal record ColorPalette(Rgb24 Start, Rgb24 End)
{
    public static ColorPalette Get(string name)
    {
        return name switch
        {
            "warm" => new ColorPalette(new(180, 40, 20), new(255, 210, 90)),
            "cold" => new ColorPalette(new(30, 60, 180), new(100, 230, 255)),
            "neon" => new ColorPalette(new(255, 0, 180), new(80, 255, 0)),
            "pastel" => new ColorPalette(new(170, 180, 240), new(255, 205, 220)),
            "mono" => new ColorPalette(new(50, 50, 50), new(255, 255, 255)),
            _ => throw new ArgumentException($"Unknown palette: {name}")
        };
    }

    public (double R, double G, double B) GetColor(double color)
    {
        return (
            Start.R + (End.R - Start.R) * color,
            Start.G + (End.G - Start.G) * color,
            Start.B + (End.B - Start.B) * color);
    }
}