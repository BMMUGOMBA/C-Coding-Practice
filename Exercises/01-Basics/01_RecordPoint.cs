// 1. Define a Record for an Immutable Point
// Task: Model a 2D point that cannot be changed after it is created.
//   - X and Y coordinates
//   - Value equality: two points with the same coordinates are equal
//   - A way to get a moved copy, and the distance to another point

namespace Practice.E01_RecordPoint;

public sealed record Point(double X, double Y)
{
    public Point Move(double dx, double dy) => this with {X =X + dx, Y = Y + dy};
    public double DistanceTo(Point other) => Math.Sqrt(Math.Pow(X-other.X,2) + Math.Pow(Y-other.Y,2));
}

public static class Demo
{
    public static void Run()
    {
        var a = new Point(0,0);
        var b = a.Move(3,4);
        Check.Equal(new Point(0,0),a, "original unchanged");
        Check.Equal(5.0,a.DistanceTo(b),"distance");
    }
}