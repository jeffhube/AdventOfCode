#!/usr/bin/dotnet run

Dictionary<int, List<int>> connections = GetConnections();
int size = (int)MathF.Sqrt(connections.Count);
int center = connections
    .Where(x => x.Value.Count == 2)
    .Take(3)
    .Select(x => Visit(x.Key, size - 1))
    .Aggregate((a, b) => a.Intersect(b).ToList())
    .Single();
Console.WriteLine(center);

Dictionary<int, List<int>> GetConnections()
{
    Dictionary<int, List<int>> connections = [];
    while (Console.ReadLine() is string line)
    {
        string[] pieces = line.Split('-');
        int start = int.Parse(pieces[0]);
        foreach (string end in pieces[1].Split(','))
        {
            AddConnection(start, int.Parse(end));
        }
    }
    return connections;

    void AddConnection(int start, int end)
    {
        AddConnectionHelper(start, end);
        AddConnectionHelper(end, start);
    }

    void AddConnectionHelper(int start, int end)
    {
        if (!connections.TryGetValue(start, out List<int>? list))
        {
            list = [];
            connections[start] = list;
        }
        list.Add(end);
    }
}

List<int> Visit(int start, int distance)
{
    HashSet<int> visited = [start];
    List<int> current = [start];
    for (int i = 0; i < distance; i++)
    {
        List<int> next = [];
        foreach (int id in current)
        {
            foreach (int connected in connections[id])
            {
                if (visited.Add(connected))
                {
                    next.Add(connected);
                }
            }
        }
        current = next;
    }
    return current;
}
