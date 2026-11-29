using MoodCover.App.Render.Models;

namespace MoodCover.App.Render.Transformations;

public class AffineTransformService(AffineParams parameters)
{
    public readonly double A = parameters.A;
    public readonly double B = parameters.B;
    public readonly double C = parameters.C;
    public readonly double D = parameters.D;
    public readonly double E = parameters.E;
    public readonly double F = parameters.F;

    public (double, double) Transform(double x, double y)
    {
        double xNew = A * x + B * y + C;
        double yNew = D * x + E * y + F;

        return (xNew, yNew);
    }
}