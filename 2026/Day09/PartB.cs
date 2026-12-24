#!/usr/bin/dotnet run

#:project ../../Common/Common.csproj

using Common;

List<List<Trace>> traces = [];
while (Console.ReadLine() is string line)
{
    traces.Add(line.Select(CharToTrace).ToList());
}

FullResolve(traces);

Console.WriteLine(Cost(traces));

static void FullResolve(List<List<Trace>> traces)
{
    bool changed;
    do
    {
        changed = false;

        while (ResolveAll(traces))
        {
            changed = true;
        }

        while (PreventLoops(traces))
        {
            changed = true;
        }
    } while (changed);
}

static bool PreventLoops(List<List<Trace>> traces)
{
    bool changed = false;
    HashSet<Vector2I> visited = [];
    for (int y = 0; y < traces.Count; y++)
    {
        List<Trace> row = traces[y];
        for (int x = 0; x < traces.Count; x++)
        {
            if (
                row[x].HasFlag(Trace.Unknown)
                || row[x].HasFlag(Trace.Obstruction)
                || visited.Contains(new(x, y))
            )
            {
                continue;
            }

            Queue<Vector2I> queue = [];
            List<Vector2I> ends = [];
            queue.Enqueue(new(x, y));
            while (queue.TryDequeue(out Vector2I current))
            {
                Trace t = traces[current.Y][current.X];
                if (visited.Contains(current))
                {
                    continue;
                }

                if (t.HasFlag(Trace.Unknown))
                {
                    ends.Add(current);
                    continue;
                }

                visited.Add(current);

                if (t.HasFlag(Trace.ToTop))
                {
                    queue.Enqueue(new(current.X, current.Y - 1));
                }
                if (t.HasFlag(Trace.ToRight))
                {
                    queue.Enqueue(new(current.X + 1, current.Y));
                }
                if (t.HasFlag(Trace.ToBottom))
                {
                    queue.Enqueue(new(current.X, current.Y + 1));
                }
                if (t.HasFlag(Trace.ToLeft))
                {
                    queue.Enqueue(new(current.X - 1, current.Y));
                }
            }

            if (ends.Count == 0)
            {
                return changed;
            }

            Vector2I firstCoord = ends[0];
            Vector2I secondCoord = ends[1];
            if (Vector2I.ManhattanDistance(firstCoord, secondCoord) == 1)
            {
                if (firstCoord.X + 1 == secondCoord.X)
                {
                    RemoveFlag(firstCoord, Trace.ToRight);
                    RemoveFlag(secondCoord, Trace.ToLeft);
                }
                else if (firstCoord.X - 1 == secondCoord.X)
                {
                    RemoveFlag(firstCoord, Trace.ToLeft);
                    RemoveFlag(secondCoord, Trace.ToRight);
                }
                else if (firstCoord.Y + 1 == secondCoord.Y)
                {
                    RemoveFlag(firstCoord, Trace.ToBottom);
                    RemoveFlag(secondCoord, Trace.ToTop);
                }
                else if (firstCoord.Y - 1 == secondCoord.Y)
                {
                    RemoveFlag(firstCoord, Trace.ToTop);
                    RemoveFlag(secondCoord, Trace.ToBottom);
                }

                void RemoveFlag(Vector2I coord, Trace flag)
                {
                    Trace t = traces[coord.Y][coord.X];
                    if (t.HasFlag(flag))
                    {
                        traces[coord.Y][coord.X] &= ~flag;
                    }
                }
            }
        }
    }
    return changed;
}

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
