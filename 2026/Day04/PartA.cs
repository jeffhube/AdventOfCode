#!/usr/bin/dotnet run

int count = 0;
while (Console.ReadLine() is string line)
{
    count += RepeatingLength(line);
}
Console.WriteLine(count);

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
