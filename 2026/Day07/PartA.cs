#!/usr/bin/dotnet run

#:project ../../Common/Common.csproj

using System.Text.RegularExpressions;
using Common;

Regex positionAbsolute = new("([A-Z]+) is at (\\d+),(\\d+)");
Regex positionRelative = new("([A-Z]+) is ([+-]\\d+),([+-]\\d+) from ([A-Z]+)");
Regex positionBetween = new("([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");

List<Entry> entries = [];
while (Console.ReadLine() is string line)
{
    entries.Add(ParseEntry(line));
}

Dictionary<string, Vector2I> coords = Kahn(entries);
Vector2I shovel = coords["SHOVEL"];
Console.WriteLine($"{shovel.X},{shovel.Y}");

Dictionary<string, Vector2I> Kahn(List<Entry> entries)
{
    Dictionary<Entry, int> dependencyCounts = [];
    Dictionary<string, List<Entry>> dependencies = [];
    Queue<Entry> queue = [];

    foreach (Entry entry in entries)
    {
        if (entry is AbsoluteEntry)
        {
            queue.Enqueue(entry);
        }
        else
        {
            List<string> deps = entry switch
            {
                RelativeEntry relativeEntry => [relativeEntry.Reference],
                BetweenEntry betweenEntry => [betweenEntry.Reference1, betweenEntry.Reference2],
                _ => throw new NotImplementedException(),
            };

            dependencyCounts[entry] = deps.Count;

            foreach (string dep in deps)
            {
                if (!dependencies.TryGetValue(dep, out List<Entry>? temp))
                {
                    temp = [];
                    dependencies[dep] = temp;
                }
                temp.Add(entry);
            }
        }
    }

    Dictionary<string, Vector2I> coords = [];
    while (queue.TryDequeue(out Entry entry))
    {
        Vector2I coord = entry switch
        {
            AbsoluteEntry absoluteEntry => absoluteEntry.Coord,
            RelativeEntry relativeEntry => coords[relativeEntry.Reference!] + relativeEntry.Coord,
            BetweenEntry betweenEntry => (
                coords[betweenEntry.Reference1] + coords[betweenEntry.Reference2]
            ) / 2,
            _ => throw new NotImplementedException(),
        };

        string identifier = entry.Identifier;
        coords[identifier] = coord;

        if (dependencies.TryGetValue(identifier, out List<Entry>? deps))
        {
            foreach (Entry dep in deps)
            {
                int newDependencyCount = dependencyCounts[dep] - 1;
                if (newDependencyCount == 0)
                {
                    queue.Enqueue(dep);
                    dependencyCounts.Remove(dep);
                }
                else
                {
                    dependencyCounts[dep] = newDependencyCount;
                }
            }
        }
    }
    return coords;
}

Entry ParseEntry(string line)
{
    return line switch
    {
        string _ when positionAbsolute.Match(line) is { Success: true } match => new AbsoluteEntry(
            match.Groups[1].Value,
            new Vector2I(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value))
        ),
        string _ when positionRelative.Match(line) is { Success: true } match => new RelativeEntry(
            match.Groups[1].Value,
            new Vector2I(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)),
            match.Groups[4].Value
        ),
        string _ when positionBetween.Match(line) is { Success: true } match => new BetweenEntry(
            match.Groups[1].Value,
            match.Groups[2].Value,
            match.Groups[3].Value
        ),
        _ => throw new NotImplementedException(),
    };
}

record class AbsoluteEntry(string Identifier, Vector2I Coord);

record class RelativeEntry(string Identifier, Vector2I Coord, string Reference);

record class BetweenEntry(string Identifier, string Reference1, string Reference2);

readonly union Entry(AbsoluteEntry, RelativeEntry, BetweenEntry)
{
    public readonly string Identifier =>
        this switch
        {
            AbsoluteEntry entry => entry.Identifier,
            RelativeEntry entry => entry.Identifier,
            BetweenEntry entry => entry.Identifier,
        };
}
