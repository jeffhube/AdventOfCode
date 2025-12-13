#!/home/jeff/.dotnet/dotnet run

#:package morelinq@4.4.0

using MoreLinq.Extensions;

List<string> lines = [];
while (Console.ReadLine() is string line)
{
    lines.Add(line);
}

int total = 0;
foreach (string region in lines.Split("").Last())
{
    string[] pieces = region.Split(": ");
    string[] dimensions = pieces[0].Split('x');
    int width = int.Parse(dimensions[0]);
    int height = int.Parse(dimensions[1]);
    int presents = pieces[1].Split(' ').Sum(int.Parse);

    if (presents * 7 > width * height)
    {
        continue;
    }

    if (presents <= width / 3 * (height / 3))
    {
        total++;
        continue;
    }

    throw new NotImplementedException();
}
Console.WriteLine(total);
