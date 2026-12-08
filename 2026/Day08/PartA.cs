#!/usr/bin/dotnet run

using System.Text;

string seed = Console.ReadLine()!.Split(": ")[1];
int passwordStart = int.Parse(Console.ReadLine()!.Split(": ")[1]);
int passwordLength = int.Parse(Console.ReadLine()!.Split(": ")[1]);

StringBuilder sb = new(seed);
int requiredLength = passwordStart + passwordLength;
int chunk = 0;

while (sb.Length < requiredLength)
{
    for (int i = chunk; i >= 0; i--)
    {
        sb.Append(sb[chunk + i]);
    }
    chunk++;
}

Console.WriteLine(sb.ToString().Substring(passwordStart - 1, passwordLength));
