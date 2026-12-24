#!/usr/bin/dotnet run

List<List<Trace>> traces = [];
while (Console.ReadLine() is string line)
{
    traces.Add(line.Select(CharToTrace).ToList());
}

while (ResolveAll(traces))
    ;

Console.WriteLine(Cost(traces));

static bool ResolveAll(List<List<Trace>> traces)
{
    int width = traces[0].Count;
    int height = traces.Count;
    bool changed = false;
    for (int y = 0; y < height; y++)
    {
        List<Trace> row = traces[y];
        for (int x = 0; x < width; x++)
        {
            Trace existingValue = row[x];
            if (!existingValue.HasFlag(Trace.Unknown))
            {
                continue;
            }

            Trace newValue = Trace.Unknown;
            if (x > 0 && traces[y][x - 1].HasFlag(Trace.ToRight))
            {
                newValue |=
                    Trace.ToLeft
                    | (traces[y][x - 1].HasFlag(Trace.Unknown) ? 0 : Trace.ForcedToLeft);
            }
            if (x < width - 1 && traces[y][x + 1].HasFlag(Trace.ToLeft))
            {
                newValue |=
                    Trace.ToRight
                    | (traces[y][x + 1].HasFlag(Trace.Unknown) ? 0 : Trace.ForcedToRight);
            }
            if (y > 0 && traces[y - 1][x].HasFlag(Trace.ToBottom))
            {
                newValue |=
                    Trace.ToTop | (traces[y - 1][x].HasFlag(Trace.Unknown) ? 0 : Trace.ForcedToTop);
            }
            if (y < height - 1 && traces[y + 1][x].HasFlag(Trace.ToTop))
            {
                newValue |=
                    Trace.ToBottom
                    | (traces[y + 1][x].HasFlag(Trace.Unknown) ? 0 : Trace.ForcedToBottom);
            }
            newValue = Resolve(newValue);

            if (existingValue != newValue)
            {
                changed = true;
                row[x] = newValue;
            }
        }
    }
    return changed;
}

static Trace Resolve(Trace trace)
{
    return Helper((Trace)(((int)(trace & Trace.ForcedAll)) >> 4))
        ?? Helper(trace & ~Trace.ForcedAll & ~Trace.Unknown)
        ?? trace;

    Trace? Helper(Trace trace) =>
        trace switch
        {
            Trace.Vertical => Trace.Vertical,
            Trace.Horizontal => Trace.Horizontal,
            Trace.TopLeft => Trace.TopLeft,
            Trace.TopRight => Trace.TopRight,
            Trace.BottomLeft => Trace.BottomLeft,
            Trace.BottomRight => Trace.BottomRight,
            _ => null,
        };
}

static long Cost(List<List<Trace>> traces)
{
    long cost = 0;
    for (int y = 0; y < traces.Count; y++)
    {
        List<Trace> row = traces[y];
        for (int x = 0; x < row.Count; x++)
        {
            Trace t = row[x];
            if (t.HasFlag(Trace.Unknown))
            {
                continue;
            }

            int baseCost = t switch
            {
                Trace.Vertical => 2,
                Trace.Horizontal => 3,
                Trace.TopLeft => 5,
                Trace.TopRight => 7,
                Trace.BottomLeft => 11,
                Trace.BottomRight => 13,
                Trace.Obstruction => 0,
                _ => throw new NotImplementedException(),
            };

            cost += baseCost * (1 + y + 1000 * x);
        }
    }
    return cost;
}

static Trace CharToTrace(char c) =>
    c switch
    {
        '.' => Trace.Unknown | Trace.ToTop | Trace.ToRight | Trace.ToBottom | Trace.ToLeft,
        '|' => Trace.Vertical | Trace.ToTop | Trace.ToBottom,
        '-' => Trace.Horizontal | Trace.ToLeft | Trace.ToRight,
        'F' => Trace.TopLeft | Trace.ToRight | Trace.ToBottom,
        '7' => Trace.TopRight | Trace.ToLeft | Trace.ToBottom,
        'L' => Trace.BottomLeft | Trace.ToRight | Trace.ToTop,
        'J' => Trace.BottomRight | Trace.ToLeft | Trace.ToTop,
        '#' => Trace.Obstruction,
        _ => throw new NotImplementedException(),
    };

[Flags]
enum Trace : int
{
    Unknown = 1,
    Obstruction = 2,
    ToTop = 4,
    ToRight = 8,
    ToBottom = 16,
    ToLeft = 32,
    ForcedToTop = 64,
    ForcedToRight = 128,
    ForcedToBottom = 256,
    ForcedToLeft = 512,
    Vertical = ToTop | ToBottom,
    Horizontal = ToLeft | ToRight,
    TopLeft = ToRight | ToBottom,
    TopRight = ToLeft | ToBottom,
    BottomLeft = ToRight | ToTop,
    BottomRight = ToLeft | ToTop,
    ForcedAll = ForcedToTop | ForcedToRight | ForcedToBottom | ForcedToLeft,
}
