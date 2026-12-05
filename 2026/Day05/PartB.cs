#!/usr/bin/dotnet run

string line = Console.ReadLine()!;

List<Func<int, int>> buttons = line.Split(' ')
    .Select(x => GetButtonFunc(x.Trim('[', ']')))
    .ToList();

HashSet<int> values = [0];
while (Expand(values))
    ;
Console.WriteLine(values.Sum());

bool Expand(HashSet<int> numbers)
{
    bool added = false;
    foreach (int number in numbers.ToArray())
    {
        foreach (Func<int, int> func in buttons)
        {
            int result = func(number);
            if (result < 10000)
            {
                added |= numbers.Add(result);
            }
        }
    }
    return added;
}

Func<int, int> GetButtonFunc(string button)
{
    if (button.Length == 1 && char.IsAsciiDigit(button[0]))
    {
        int value = button[0] - '0';
        return x => x * 10 + value;
    }
    else if (button[0] == '*')
    {
        int value = button[1] - '0';
        return x => x * value;
    }
    else if (button[0] == '/')
    {
        int value = button[1] - '0';
        return x => x / value;
    }
    else if (button[1..3] == "->")
    {
        char value1 = button[0];
        char value2 = button[3];
        return x => int.Parse(x.ToString().Replace(value1, value2));
    }
    if (button == "oct")
    {
        return x => int.Parse(Convert.ToString(x, 8));
    }
    else if (button == "bksp")
    {
        return x => x / 10;
    }
    else
    {
        throw new ArgumentOutOfRangeException(nameof(button));
    }
}
