namespace Common;

public readonly record struct Vector2I(int X, int Y)
{
    public readonly Vector2I Transform(Matrix22I matrix) =>
        new(matrix.XX * X + matrix.XY * Y, matrix.YX * X + matrix.YY * Y);

    public static Vector2I operator +(Vector2I left, Vector2I right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static Vector2I operator -(Vector2I left, Vector2I right) =>
        new(left.X - right.X, left.Y - right.Y);

    public static Vector2I operator /(Vector2I left, int right) =>
        new(left.X / right, left.Y / right);
};
