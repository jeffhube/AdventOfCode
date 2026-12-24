namespace Common;

public readonly record struct Vector2I(int X, int Y)
{
    public static int ManhattanDistance(Vector2I first, Vector2I second) =>
        Math.Abs(second.X - first.X) + Math.Abs(second.Y - first.Y);

    public readonly Vector2I Transform(Matrix22I matrix) =>
        new(matrix.XX * X + matrix.XY * Y, matrix.YX * X + matrix.YY * Y);

    public static Vector2I operator +(Vector2I left, Vector2I right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static Vector2I operator -(Vector2I left, Vector2I right) =>
        new(left.X - right.X, left.Y - right.Y);

    public static Vector2I operator /(Vector2I left, int right) =>
        new(left.X / right, left.Y / right);
};
