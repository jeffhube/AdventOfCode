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
    int width = lines[0].Length;
    int start = 0;
    int result = 0;
    for (int x = 1; x < width; x++)
    {
        if (lines.All(line => line[x] == '#'))
        {
            result += CalculatePuzzle(lines, start, x + 1);
            start = x;
        }
    }
    return result;
}

static int CalculatePuzzle(List<string> lines, int startX, int endX)
{
    Vector2I start = FindChar(lines, startX, endX, '@');
    Vector2I end = FindChar(lines, startX, endX, 'S');
    return AStar.PathCost(start, end, (_, _) => 1, Vector2I.ManhattanDistance, GetNeighbors)!.Value;

    IEnumerable<Vector2I> GetNeighbors(Vector2I coord)
    {
        foreach (
            Vector2I direction in (Vector2I[])
                [new Vector2I(1, 0), new Vector2I(-1, 0), new Vector2I(0, 1), new Vector2I(0, -1)]
        )
        {
            Vector2I neighbor = coord + direction;
            if (lines[neighbor.Y][neighbor.X] is '.' or 'S')
            {
                yield return neighbor;
            }
        }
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
