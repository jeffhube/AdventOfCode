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
foreach (var coord in coords)
{
    int maxSize = Math.Min(columnCount - coord.Column, rowCount - coord.Column);
    for (int i = 1; i < maxSize; i++)
    {
        if (
            coords.Contains(new(coord.Row, coord.Column + i))
            && coords.Contains(new(coord.Row + i, coord.Column))
            && coords.Contains(new(coord.Row + i, coord.Column + i))
        )
        {
            count++;
        }
    }
}
Console.WriteLine(count);

record Coord(int Row, int Column);
