#!/usr/bin/dotnet run

int rowCount = 0;
int columnCount = 0;
HashSet<Coord> coords = [];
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

        int dx = second.Column - first.Column;
        int dy = second.Row - first.Row;

        if (dx <= 0 || dy < 0)
        {
            continue;
        }

        if (
            coords.Contains(new(second.Row + dx, second.Column - dy))
            && coords.Contains(new(first.Row + dx, first.Column - dy))
        )
        {
            count++;
        }
    }
}
Console.WriteLine(count);

record Coord(int Row, int Column);
