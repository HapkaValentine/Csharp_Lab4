using System;
public class Point
{
    public const double MaxCoordinate = 1000000;

    private double _x;
    private double _y;

    public Point()
        : this(0, 0)
    {
    }

    public Point(double x, double y)
    {
        _x = ValidateCoordinate(x);
        _y = ValidateCoordinate(y);
    }

    public Point(Point other)
    {
        ArgumentNullException.ThrowIfNull(other);

        _x = other._x;
        _y = other._y;
    }

    public double GetX()
    {
        return _x;
    }

    public void SetX(double value)
    {
        _x = ValidateCoordinate(value);
    }

    public double GetY()
    {
        return _y;
    }

    public void SetY(double value)
    {
        _y = ValidateCoordinate(value);
    }

    public double DistanceTo(Point other)
    {
        ArgumentNullException.ThrowIfNull(other);

        double dx = other._x - _x;
        double dy = other._y - _y;

        return Math.Sqrt(dx * dx + dy * dy);
    }

    public override string ToString()
    {
        return $"{{{_x};{_y}}}";
    }

    public static Point operator ++(Point p)
    {
        ArgumentNullException.ThrowIfNull(p);

        return new Point(p._x + 1, p._y);
    }

    public static Point operator --(Point p)
    {
        ArgumentNullException.ThrowIfNull(p);

        return new Point(p._x - 1, p._y);
    }

    public static explicit operator int(Point p)
    {
        ArgumentNullException.ThrowIfNull(p);

        return (int)p._x;
    }

    public static implicit operator double(Point p)
    {
        ArgumentNullException.ThrowIfNull(p);

        return p._y;
    }
    public static double operator +(Point p1, Point p2)
    {
        ArgumentNullException.ThrowIfNull(p1);

        return p1.DistanceTo(p2);
    }

    public static Point operator +(Point p, int d)
    {
        ArgumentNullException.ThrowIfNull(p);

        return new Point(p._x + d, p._y);
    }

    public static Point operator +(int d, Point p)
    {
        ArgumentNullException.ThrowIfNull(p);

        return new Point(p._x + d, p._y);
    }

    private static double ValidateCoordinate(double value)
    {
        if (double.IsNaN(value) || Math.Abs(value) > MaxCoordinate)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Координата должна быть числом от -{MaxCoordinate} до {MaxCoordinate}.");
        }

        return value;
    }
}
