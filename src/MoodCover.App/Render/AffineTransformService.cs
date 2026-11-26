namespace MoodCover.App.Render;

public class AffineTransformService(double a, double b, double c, double d, double e, double f)
{
    private readonly double _a = a;
    private readonly double _b = b;
    private readonly double _c = c;
    private readonly double _d = d;
    private readonly double _e = e;
    private readonly double _f = f;

    public (double, double) Transform(double x, double y)
    {
        double xNew = _a * x + _b * y + _c;
        double yNew = _d * x + _e * y + _f;

        return (xNew, yNew);
    }
}