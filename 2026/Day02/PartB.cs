#!/usr/bin/dotnet run

const int POSITIONS = 6;

string program = Console.ReadLine()!;

Console.WriteLine(DistanceProgram(MaximizeProgram(program)));

string MaximizeProgram(string program) =>
    string.Concat(
        program
            .GroupBy(x => x)
            .OrderByDescending(x => (Position(x.Key) - 1 + POSITIONS) % POSITIONS)
            .Select(x => new string(x.Key, x.Count()))
    );

int DistanceProgram(string program) =>
    program
        .Aggregate(
            new State(0, 0),
            (state, next) =>
            {
                int nextPosition = Position(next);
                return new State(
                    nextPosition,
                    state.Distance + Distance(state.Position, nextPosition)
                );
            }
        )
        .Distance;

int Distance(int current, int next) => (next - current - 1 + POSITIONS) % POSITIONS + 1;

int Position(char c) =>
    c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(c)),
    };

record State(int Position, int Distance);
