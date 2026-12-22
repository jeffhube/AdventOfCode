#!/usr/bin/dotnet run

using System.Text.RegularExpressions;

Regex regex = new("acc = ([^ ]+) ([+-]) ([^ ]+)( if acc ([<>]) (-?\\d+))?");

List<string> lines = [];
while (Console.ReadLine() is string line)
{
    lines.Add(line);
}

SortedSet<Range> ranges = [];
ranges.Add(new(2026, 2026));

foreach (string line in lines.Reverse<string>())
{
    if (regex.Match(line) is not { Success: true } match)
    {
        throw new ArgumentOutOfRangeException(line);
    }

    char op = match.Groups[2].Value[0];
    string first = match.Groups[1].Value;
    string second = match.Groups[3].Value;

    Func<long, long> func;
    if (first == "acc")
    {
        long value = long.Parse(second);
        func = (op == '+') ? x => x - value : x => x + value;
    }
    else
    {
        long value = long.Parse(first);
        func = (op == '+') ? x => x - value : x => value - x;
    }

    if (match.Groups[5].Success)
    {
        char compareOp = match.Groups[5].Value[0];
        long compareTo = long.Parse(match.Groups[6].Value);
        Func<long, bool> comparison = compareOp == '<' ? x => x < compareTo : x => x > compareTo;

        SortedSet<Range> newRanges = [];
        foreach (Range range in ranges)
        {
            long afterStart = range.Start;
            long afterEnd = range.End;
            if (!comparison(afterStart) && !comparison(afterEnd))
            {
                AddRange(afterStart, afterEnd);
            }
            else if (!comparison(afterStart))
            {
                AddRange(afterStart, compareTo);
            }
            else if (!comparison(afterEnd))
            {
                AddRange(afterEnd, compareTo);
            }

            long beforeStart = func(range.Start);
            long beforeEnd = func(range.End);
            if (comparison(beforeStart) && comparison(beforeEnd))
            {
                AddRange(beforeStart, beforeEnd);
            }
            else if (comparison(beforeStart))
            {
                AddRange(beforeStart, compareTo + (compareOp == '<' ? -1 : 1));
            }
            else if (comparison(beforeEnd))
            {
                AddRange(beforeEnd, compareTo + (compareOp == '<' ? -1 : 1));
            }
        }
        ranges = newRanges;

        void AddRange(long a, long b)
        {
            long min = Math.Min(a, b);
            long max = Math.Max(a, b);
            if (newRanges.Count > 0 && min >= newRanges.Min.Start)
            {
                Range range = newRanges.GetViewBetween(newRanges.Min, new Range(min, min)).Max;
                if (range.End >= min - 1)
                {
                    newRanges.Remove(range);
                    newRanges.Add(new Range(range.Start, Math.Max(range.End, max)));
                    return;
                }
            }
            newRanges.Add(new(min, max));
        }
    }
    else
    {
        ranges = [.. ranges.Select(x => Range.From(func(x.Start), func(x.End)))];
    }
}

Console.WriteLine(ranges.Sum(x => x.End - x.Start + 1));

record struct Range(long Start, long End) : IComparable<Range>
{
    public static Range From(long a, long b) => new(Math.Min(a, b), Math.Max(a, b));

    public readonly int CompareTo(Range other) => Start.CompareTo(other.Start);
}
