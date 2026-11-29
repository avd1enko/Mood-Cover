namespace MoodCover.App.Render.Transformations;

public class AffineTransformService(double a, double b, double c, double d, double e, double f)
{
    public readonly double A = a;
    public readonly double B = b;
    public readonly double C = c;
    public readonly double D = d;
    public readonly double E = e;
    public readonly double F = f;

    public (double, double) Transform(double x, double y)
    {
        double xNew = A * x + B * y + C;
        double yNew = D * x + E * y + F;

        return (xNew, yNew);
    }
}