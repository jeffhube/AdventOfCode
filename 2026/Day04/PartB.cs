#!/usr/bin/dotnet run

Console.WriteLine(RepeatingLength(Console.In.ReadToEnd().ReplaceLineEndings(string.Empty)));

int RepeatingLength(string line)
{
    int length = 1;
    while (!IsRepeating(line, length))
    {
        length++;
    }
    return length;
}

bool IsRepeating(string line, int length)
{
    for (int i = 0; i < length; i++)
    {
        char initial = line[i];
        for (int j = i + length; j < line.Length; j += length)
        {
            char current = line[j];
            if (initial == '?')
            {
                initial = current;
            }
            else if (initial != current && current != '?')
            {
                return false;
            }
        }
    }
    return true;
}
