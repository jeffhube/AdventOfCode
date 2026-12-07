namespace Common;

public readonly struct Fraction : IEquatable<Fraction>
{
    private Fraction(int value)
    {
        Numerator = value;
        Denominator = 1;
    }

    private Fraction(int numerator, int denominator)
    {
        if (denominator < 0)
        {
            denominator = -denominator;
            numerator = -numerator;
        }
        int gcd = Gcd(Math.Abs(numerator), denominator);
        Numerator = numerator / gcd;
        Denominator = denominator / gcd;
    }

    public int Numerator { get; private init; }

    public int Denominator { get; private init; }

    public override readonly string ToString()
    {
        return Denominator == 1 ? Numerator.ToString() : Numerator + "/" + Denominator;
    }

    public readonly bool Equals(Fraction other)
    {
        return Numerator == other.Numerator && Denominator == other.Denominator;
    }

    public override readonly bool Equals(object? obj)
    {
        return obj is Fraction other && Equals(other);
    }

    public override int GetHashCode()
    {
        HashCode c = new();
        c.Add(Numerator);
        c.Add(Denominator);
        return c.ToHashCode();
    }

    public readonly int? AsInt()
    {
        return Denominator == 1 ? Numerator : null;
    }

    public readonly int ToInt()
    {
        if (Denominator != 1)
        {
            throw new InvalidOperationException(Numerator + "/" + Denominator);
        }
        return Numerator;
    }

    public static Fraction operator +(Fraction operand) => operand;

    public static Fraction operator -(Fraction operand) =>
        new(-operand.Numerator, operand.Denominator);

    public static Fraction operator +(Fraction left, Fraction right) =>
        new(
            left.Numerator * right.Denominator + right.Numerator * left.Denominator,
            left.Denominator * right.Denominator
        );

    public static Fraction operator -(Fraction left, Fraction right) => left + -right;

    public static Fraction operator *(Fraction left, Fraction right) =>
        new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    public static Fraction operator /(Fraction left, Fraction right) =>
        right.Numerator == 0
            ? throw new DivideByZeroException()
            : new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    public static bool operator ==(Fraction left, Fraction right) => left.Equals(right);

    public static bool operator !=(Fraction left, Fraction right) => !left.Equals(right);

    public static implicit operator Fraction(int value) => new(value);

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }
}
