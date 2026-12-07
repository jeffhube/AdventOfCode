#!/usr/bin/dotnet run

#:project ../../Common/Common.csproj

using Common;

int rowCount = 0;
int columnCount = 0;
HashSet<Vector2I> coords = [];
while (Console.ReadLine() is string line)
{
    foreach (var col in line.Select((x, col) => (x, col)).Where(x => x.x == '#').Select(x => x.col))
    {
        coords.Add(new(rowCount, col));
    }
    rowCount++;
    columnCount = line.Length;
}

int count = 0;
foreach (var first in coords)
{
    foreach (var second in coords)
    {
        if (first == second)
        {
            continue;
        }

        int dx = second.Y - first.Y;
        int dy = second.X - first.X;

        if (dx <= 0 || dy < 0)
        {
            continue;
        }

        if (
            coords.Contains(new(second.X + dx, second.Y - dy))
            && coords.Contains(new(first.X + dx, first.Y - dy))
        )
        {
            count++;
        }
    }
}
Console.WriteLine(count);
