namespace MoodCover.App.Render.Transformations;

public static class NonlinearTransformations
{
    public static (double, double) Sinusoidal(double x, double y)
    {
        return (Math.Sin(x), Math.Sin(y));
    }

    public static (double, double) Popcorn(double x, double y, double c, double f)
    {
        double newX = x + c * Math.Sin(Math.Tan(3 * y));
        double newY = y + f * Math.Sin(Math.Tan(3 * x));

        return (newX, newY);
    }

    public static (double, double) Horseshoe(double x, double y)
    {
        double r = Math.Sqrt(x * x + y * y);
        if (r == 0)
        {
            return (0, 0);
        }

        double newX = (1 / r) * (x - y) * (x + y);
        double newY = (1 / r) * (2 * x * y);

        return (newX, newY);
    }

    public static (double, double) Swirl(double x, double y)
    {
        double r = Math.Sqrt(x * x + y * y);
        if (r == 0)
        {
            return (0, 0);
        }
        double newX = x * Math.Sin(r * r) - y * Math.Cos(r * r);
        double newY = x * Math.Cos(r * r) + y * Math.Sin(r * r);

        return (newX, newY);
    }
    
    public static (double, double) Spherical(double x, double y)
    {
        double radiusSquared = x * x + y * y;

        if (radiusSquared == 0)
        {
            return (0, 0);
        }
        return (x / radiusSquared, y / radiusSquared);
    }
}