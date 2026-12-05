#!/usr/bin/dotnet run

List<int> ids = [];
while (Console.ReadLine() is string line)
{
    ids.Add(int.Parse(line));
}

Console.WriteLine(
    ids.GroupBy(x => x)
        .OrderBy(x => x.Count())
        .Take(3)
        .Select(x => x.Key)
        .Aggregate(1, (a, b) => a * b)
);
