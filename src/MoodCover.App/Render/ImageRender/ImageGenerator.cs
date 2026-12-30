using MoodCover.App.Render.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MoodCover.App.Render.ImageRender;

public static class ImageGenerator
{
    public static Image<Rgb24> GenerateImage(PixelModel[,] pixels, double gamma = 1.0)
    {
        int width = pixels.GetLength(0);
        int height = pixels.GetLength(1);
        int maxHits = 0;

        foreach (var pixel in pixels)
        {
            maxHits = Math.Max(maxHits, pixel.Hits);
        }

        var image = new Image<Rgb24>(width, height);
        for (int pixelX = 0; pixelX < width; pixelX++)
        {
            for (int pixelY = 0; pixelY < height; pixelY++)
            {
                var pixel = pixels[pixelX, pixelY];

                if (pixel.Hits == 0)
                {
                    continue;
                }

                double brightness =
                    Math.Log(1.0 + pixel.Hits) / Math.Log(1.0 + maxHits);
                brightness = Math.Pow(brightness, 1.0 / gamma);
                double r = pixel.SumR / pixel.Hits * brightness;
                double g = pixel.SumG / pixel.Hits * brightness;
                double b = pixel.SumB / pixel.Hits * brightness;
                image[pixelX, pixelY] = new Rgb24((byte)Math.Clamp(Math.Round(r), 0, 255),
                    (byte)Math.Clamp(Math.Round(g), 0, 255),
                    (byte)Math.Clamp(Math.Round(b), 0, 255));
            }
        }

        return image;
    }
}