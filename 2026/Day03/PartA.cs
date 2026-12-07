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
foreach (var coord in coords)
{
    int maxSize = Math.Min(columnCount - coord.Y, rowCount - coord.Y);
    for (int i = 1; i < maxSize; i++)
    {
        if (
            coords.Contains(new(coord.X, coord.Y + i))
            && coords.Contains(new(coord.X + i, coord.Y))
            && coords.Contains(new(coord.X + i, coord.Y + i))
        )
        {
            count++;
        }
    }
}
Console.WriteLine(count);
