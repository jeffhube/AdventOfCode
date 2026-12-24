#!/usr/bin/dotnet run

#:project ../../Common/Common.csproj

using Common;

Console.WriteLine(CalculateAllRegions());

static long CalculateAllRegions()
{
    long result = 1;
    List<string> current = [];
    while (Console.ReadLine() is string line)
    {
        if (line == "")
        {
            result *= CalculateRegion(current);
            current = [];
        }
        else
        {
            current.Add(line);
        }
    }
    return result * CalculateRegion(current);
}

static int CalculateRegion(List<string> lines)
{
    List<Vector2I> starts = [];
    List<Vector2I> ends = [];
    int width = lines[0].Length;
    int start = 0;
    for (int x = 1; x < width; x++)
    {
        if (lines.All(line => line[x] == '#'))
        {
            starts.Add(FindChar(lines, start, x + 1, '@'));
            ends.Add(FindChar(lines, start, x + 1, 'S'));
            start = x;
        }
    }

    return AStar
        .PathCost(
            new Coords([.. starts]),
            new Coords([.. ends]),
            (_, _) => 1,
            (current, goal) =>
                current.List.Zip(goal.List).Max(x => Vector2I.ManhattanDistance(x.First, x.Second)),
            GetNeighbors
        )!
        .Value;

    IEnumerable<Coords> GetNeighbors(Coords coords)
    {
        foreach (
            Vector2I direction in (Vector2I[])
                [new Vector2I(1, 0), new Vector2I(-1, 0), new Vector2I(0, 1), new Vector2I(0, -1)]
        )
        {
            yield return new Coords([.. coords.List.Select(x => Move(x, direction))]);
        }
    }

    Vector2I Move(Vector2I current, Vector2I direction)
    {
        Vector2I newCoord = new(current.X + direction.X, current.Y + direction.Y);
        return lines[newCoord.Y][newCoord.X] is '.' or 'S' or '@' ? newCoord : current;
    }
}

static Vector2I FindChar(List<string> lines, int startX, int endX, char c)
{
    for (int y = 0; y < lines.Count; y++)
    {
        if (lines[y].AsSpan()[startX..endX].IndexOf(c) is int x and > 0)
        {
            return new Vector2I(startX + x, y);
        }
    }
    throw new ArgumentOutOfRangeException();
}

record struct Coords(Vector2I[] List)
{
    public readonly bool Equals(Coords other) => List.SequenceEqual(other.List);

    public override readonly int GetHashCode()
    {
        HashCode hashCode = new();
        foreach (Vector2I coord in List)
        {
            hashCode.Add(coord);
        }
        return hashCode.ToHashCode();
    }
}
