using MoodCover.App.Render.Models;
using MoodCover.App.Render.Transformations;

namespace MoodCover.App.Render;

public static class ChaosGame
{
    public static (double, double, double) GetNextPoint(double prevX, double prevY, 
        AffineTransformService affineTransformService, Func<double, double, double, double, (double, double)> nonlinearTransform, double transformationColor, double currentColor)
    {
        (double affineX, double affineY) = affineTransformService.Transform(prevX, prevY);
        (double newX, double newY) =  nonlinearTransform(affineX, affineY, affineTransformService.C, affineTransformService.F);
        double newColor = (transformationColor + currentColor) / 2;
        return (newX, newY, newColor);
    }
}