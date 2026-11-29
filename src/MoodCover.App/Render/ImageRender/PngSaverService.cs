using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MoodCover.App.Render.ImageRender;

public class PngSaverService
{
    public static void Save(Image<Rgb24> image, string outputPath)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (string.IsNullOrWhiteSpace(outputPath) || !string.Equals(Path.GetExtension(outputPath), ".png"))
        {
            throw new ArgumentException("Output path must end with .png", nameof(outputPath));
        }
        image.SaveAsPng(outputPath);
    }
}