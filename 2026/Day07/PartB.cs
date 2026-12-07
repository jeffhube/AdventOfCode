#!/usr/bin/dotnet run

#:project ../../Common/Common.csproj

using System.Text.RegularExpressions;
using Common;

Regex positionAbsolute = new("([A-Z]+) is at (\\d+),(\\d+)");
Regex positionRelative = new("([A-Z]+) is ([+-]\\d+),([+-]\\d+) from ([A-Z]+)");
Regex positionBetween = new("([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");

Dictionary<string, int> identifiers = [];
Dictionary<Vector2I, int> coefficients = [];
List<int> constantsX = [];
List<int> constantsY = [];

while (Console.ReadLine() is string line)
{
    int y = constantsX.Count;
    switch (line)
    {
        case string _ when positionAbsolute.Match(line) is { Success: true } match:
        {
            int ident = GetIdentifier(match.Groups[1].Value);
            coefficients[new(ident, y)] = 1;
            constantsX.Add(int.Parse(match.Groups[2].Value));
            constantsY.Add(int.Parse(match.Groups[3].Value));
            break;
        }
        case string _ when positionRelative.Match(line) is { Success: true } match:
        {
            int ident = GetIdentifier(match.Groups[1].Value);
            int identRelativeTo = GetIdentifier(match.Groups[4].Value);
            coefficients[new(ident, y)] = 1;
            coefficients[new(identRelativeTo, y)] = -1;
            constantsX.Add(int.Parse(match.Groups[2].Value));
            constantsY.Add(int.Parse(match.Groups[3].Value));
            break;
        }
        case string _ when positionBetween.Match(line) is { Success: true } match:
            {
                int ident = GetIdentifier(match.Groups[1].Value);
                int identPoint1 = GetIdentifier(match.Groups[2].Value);
                int identPoint2 = GetIdentifier(match.Groups[3].Value);
                coefficients[new(ident, y)] = 2;
                coefficients[new(identPoint1, y)] = -1;
                coefficients[new(identPoint2, y)] = -1;
                constantsX.Add(0);
                constantsY.Add(0);
            }
            break;
        default:
            throw new NotImplementedException();
    }
}

Fraction[][] matrixX = new Fraction[constantsX.Count][];
Fraction[][] matrixY = new Fraction[constantsX.Count][];
for (int y = 0; y < constantsX.Count; y++)
{
    Fraction[] rowX = matrixX[y] = new Fraction[identifiers.Count + 1];
    Fraction[] rowY = matrixY[y] = new Fraction[identifiers.Count + 1];
    for (int x = 0; x < identifiers.Count; x++)
    {
        rowX[x] = coefficients.GetValueOrDefault(new(x, y), 0);
        rowY[x] = coefficients.GetValueOrDefault(new(x, y), 0);
    }
    rowX[^1] = constantsX[y];
    rowY[^1] = constantsY[y];
}

Fraction[] resultsX = GaussianElimination.Run(matrixX);
Fraction[] resultsY = GaussianElimination.Run(matrixY);
int identifierX = identifiers["X"];
Console.WriteLine($"{resultsX[identifierX].ToInt()},{resultsY[identifierX].ToInt()}");

int GetIdentifier(string identifier)
{
    if (!identifiers.TryGetValue(identifier, out int value))
    {
        value = identifiers[identifier] = identifiers.Count;
    }
    return value;
}
