#!/usr/bin/dotnet run

using System.Text.RegularExpressions;

long accumulator = 2026;

Regex regex = new("acc = ([^ ]+) ([+-]) ([^ ]+)( if acc ([<>]) (-?\\d+))?");

while (Console.ReadLine() is string line)
{
    if (regex.Match(line) is not { Success: true } match)
    {
        throw new ArgumentOutOfRangeException(line);
    }

    if (match.Groups[5].Success)
    {
        char compareOp = match.Groups[5].Value[0];
        long compareTo = long.Parse(match.Groups[6].Value);
        if (!(compareOp == '<' ? (accumulator < compareTo) : accumulator > compareTo))
        {
            continue;
        }
    }

    long first = match.Groups[1].Value == "acc" ? accumulator : long.Parse(match.Groups[1].Value);
    char op = match.Groups[2].Value[0];
    long second = match.Groups[3].Value == "acc" ? accumulator : long.Parse(match.Groups[3].Value);
    accumulator = op == '+' ? first + second : first - second;
}

Console.WriteLine(accumulator);
