#!/usr/bin/dotnet run

Dictionary<int, Vector2I> coordsByLight = GetLightCoords();
Vector2I targetPosition1 = new(47, 30);
Vector2I targetPosition2 = new(29, 59);
Vector2I initialPosition1 = coordsByLight[1];
Vector2I initialPosition2 = coordsByLight[2];
Vector2I initialPositionGoal = coordsByLight[2026];
Vector2I initialDiff = initialPosition2 - initialPosition1;
Vector2I targetDiff = targetPosition2 - targetPosition1;

List<Matrix22I> matrices =
[
    new Matrix22I(-1, 0, 0, -1),
    new Matrix22I(-1, 0, 0, 1),
    new Matrix22I(0, -1, -1, 0),
    new Matrix22I(0, -1, 1, 0),
    new Matrix22I(0, 1, -1, 0),
    new Matrix22I(0, 1, 1, 0),
    new Matrix22I(1, 0, 0, -1),
    new Matrix22I(1, 0, 0, 1),
];

Matrix22I matrix = matrices.Single(m => initialDiff.Transform(m) == targetDiff);
Vector2I translation = targetPosition1 - initialPosition1.Transform(matrix);
Vector2I result = initialPositionGoal.Transform(matrix) + translation;
Console.WriteLine($"{result.X},{result.Y}");

Dictionary<int, Vector2I> GetLightCoords()
{
    Dictionary<int, List<int>> connections = GetConnections();
    int size = (int)MathF.Sqrt(connections.Count);
    List<int> corners = connections.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();
    List<int> topEdgePath = GetPaths(corners[0], size - 1).Last(x => corners.Contains(x.Last()));
    int[,] lights = new int[size, size];
    Dictionary<int, Vector2I> coordsByLight = [];

    for (int x = 0; x < size; x++)
    {
        lights[x, 0] = topEdgePath[x];
    }

    HashSet<int> placed = new(topEdgePath);
    for (int y = 1; y < size; y++)
    {
        for (int x = 0; x < size; x++)
        {
            int remainingLight = connections[lights[x, y - 1]].Single(x => !placed.Contains(x));
            lights[x, y] = remainingLight;
            coordsByLight[remainingLight] = new(x, y);
            placed.Add(remainingLight);
        }
    }

    return coordsByLight;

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

    List<List<int>> GetPaths(int start, int distance)
    {
        HashSet<int> visited = [start];
        List<List<int>> currentPaths =
        [
            [start],
        ];
        for (int i = 0; i < distance; i++)
        {
            List<List<int>> nextPaths = [];
            foreach (List<int> path in currentPaths)
            {
                foreach (int connected in connections[path.Last()])
                {
                    if (visited.Add(connected))
                    {
                        nextPaths.Add([.. path, connected]);
                    }
                }
            }
            currentPaths = nextPaths;
        }
        return currentPaths;
    }
}

record Vector2I(int X, int Y)
{
    public Vector2I Transform(Matrix22I matrix) =>
        new(matrix.XX * X + matrix.XY * Y, matrix.YX * X + matrix.YY * Y);

    public static Vector2I operator +(Vector2I left, Vector2I right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static Vector2I operator -(Vector2I left, Vector2I right) =>
        new(left.X - right.X, left.Y - right.Y);
};

record Matrix22I(int XX, int XY, int YX, int YY);
