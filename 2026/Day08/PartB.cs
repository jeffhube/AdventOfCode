#!/usr/bin/dotnet run

string seed = Console.ReadLine()!.Split(": ")[1];
long passwordStart = 100000000000000 + int.Parse(Console.ReadLine()!.Split(": ")[1]);
int passwordLength = int.Parse(Console.ReadLine()!.Split(": ")[1]);

for (long i = passwordStart - 1; i < passwordStart + passwordLength - 1; i++)
{
    Console.Write(CharAt(i));
}
Console.WriteLine();

char CharAt(long index)
{
    if (index < seed.Length)
    {
        return seed[(int)index];
    }

    long indexInChunk = index - seed.Length;
    int chunkNumber = -1;
    while (indexInChunk > chunkNumber)
    {
        indexInChunk -= ++chunkNumber;
    }

    return CharAt(2 * chunkNumber - indexInChunk);
}
