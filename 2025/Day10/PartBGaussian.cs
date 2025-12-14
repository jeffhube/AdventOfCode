#!/home/jeff/.dotnet/dotnet run

long total = 0;
while (Console.ReadLine() is string line)
{
    string[] pieces = line.Split(' ');
    List<List<int>> buttons = [.. pieces[1..^1].Select(str => str[1..^1].Split(',').Select(int.Parse).ToList())];
    List<int> joltage = [.. pieces[^1][1..^1].Split(',').Select(int.Parse)];

    List<Fraction[]> matrix = [];
    for (int j = 0; j < joltage.Count; j++)
    {
        matrix.Add([.. buttons.Select(button => button.Contains(j) ? (Fraction)1 : 0).Append(joltage[j])]);
    }

    int[] maxPresses = [.. buttons.Select(button => button.Min(x => joltage[x]))];

    if (GaussianElimination([.. matrix], maxPresses) is int result)
    {
        total += result;
    }
    else
    {
        throw new Exception();
    }
}
Console.WriteLine(total);

int? GaussianElimination(Fraction[][] matrix, int[] maxPresses)
{
    RowEchelonForm(matrix);

    Dictionary<int, Fraction[]> pivotRowByVariable = matrix
        .Select(x => new { Row = x, Index = Array.FindIndex(x, 0, x.Length - 1, x => x != 0) })
            .Where(x => x.Index != -1)
        .ToDictionary(x => 1 + x.Index, x => x.Row);
    Dictionary<int, List<Term>> equationsByVariable = [];
    List<int> unknowns = [];

    for (int variable = matrix[0].Length - 1; variable > 0; variable--)
    {
        if (!pivotRowByVariable.ContainsKey(variable))
        {
            equationsByVariable[variable] = [new Term(variable, 1)];
            unknowns.Add(variable);
        }
    }

    for (int variable = matrix[0].Length - 1; variable > 0; variable--)
    {
        if (pivotRowByVariable.TryGetValue(variable, out Fraction[]? row))
        {
            Fraction variableCoeffecient = row[variable - 1];
            List<Term> terms = [.. Enumerable.Range(variable + 1, row.Length - variable - 1)
                .Select(i => new Term(i, row[i - 1]))
                .Where(x => x.Coefficient != 0)
                .SelectMany(x => equationsByVariable[x.Variable].Select(y => new Term(y.Variable, -x.Coefficient * y.Coefficient / variableCoeffecient)))
                .Prepend(new Term(0, row[^1] / variableCoeffecient))
                .GroupBy(x => x.Variable)
                .Select(x => new Term(x.Key, x.Select(x => x.Coefficient).Aggregate((a, b) => a + b)))
                .Where(x => x.Coefficient != 0)];
            if (terms.Count == 0)
            {
                terms = [new Term(0, 0)];
            }
            equationsByVariable[variable] = terms;
        }
    }

    // invalid solution if any variable is not a positive integer
    if (equationsByVariable.Any(x => x.Value is [Term term] && term.Variable == 0 && (term.Coefficient.AsInt() is not int value || value < 0)))
    {
        return null;
    }

    // all variables have been solved, return sum
    if (unknowns.Count == 0)
    {
        return equationsByVariable.Sum(x => x.Value.Single().Coefficient.ToInt());
    }

    // if at least one variable has been solved, recurse
    var solvedVars = equationsByVariable.OrderByDescending(x => x.Key).Where(x => x.Value is [Term term] && term.Variable == 0).ToList();
    if (solvedVars.Count > 0)
    {
        Fraction[][] newMatrix = matrix;
        List<int> newMaxBounds = [.. maxPresses];
        int totalSolvedPresses = 0;
        foreach ((int variable, List<Term> terms) in solvedVars)
        {
            int solvedPresses = terms[0].Coefficient.ToInt();
            totalSolvedPresses += solvedPresses;
            newMatrix = UpdateMatrix(newMatrix, variable - 1, solvedPresses);
            newMaxBounds.RemoveAt(variable - 1);
        }
        return totalSolvedPresses + GaussianElimination(newMatrix, [.. newMaxBounds]);
    }

    // update max presses when variable has upper bound, ex. x2 = 5 - x3 then x3 <= 5
    foreach ((int variable, List<Term> terms) in equationsByVariable)
    {
        if (unknowns.Contains(variable))
        {
            continue;
        }
        List<Term> nonConstantTerms = [.. terms.Where(x => x.Variable != 0)];
        if (nonConstantTerms.All(x => x.Coefficient.Numerator < 0)) // all variable terms must be negative
        {
            Fraction constant = terms.FirstOrDefault(x => x.Variable == 0, new Term(0, 0)).Coefficient;
            foreach (Term term in nonConstantTerms)
            {
                int var = term.Variable;
                Fraction newMaxPressesFraction = -constant / term.Coefficient;
                int newMaxPresses = newMaxPressesFraction.Numerator / newMaxPressesFraction.Denominator;
                maxPresses[var - 1] = Math.Min(maxPresses[var - 1], newMaxPresses);
            }
        }
    }

    var lowestMaxPresses = maxPresses.Select((x, i) => new { Variable = i + 1, Value = x }).MinBy(x => x.Value)!;
    int? lowestPresses = null;
    for (int bruteForcePresses = 0; bruteForcePresses <= lowestMaxPresses.Value; bruteForcePresses++)
    {
        List<int> newMaxPresses = [.. maxPresses];
        newMaxPresses.RemoveAt(lowestMaxPresses.Variable - 1);
        Fraction[][] newMatrix = UpdateMatrix(matrix, lowestMaxPresses.Variable - 1, bruteForcePresses);
        if (GaussianElimination(newMatrix, [.. newMaxPresses]) is int presses)
        {
            int combinedPresses = bruteForcePresses + presses;
            if (lowestPresses == null || combinedPresses < lowestPresses)
            {
                lowestPresses = combinedPresses;
            }
        }
    }
    return lowestPresses;
}

static void RowEchelonForm(Fraction[][] matrix)
{
    int variableColumns = matrix[0].Length - 1;
    int currentRow = 0;
    for (int currentColumn = 0; currentColumn < variableColumns; currentColumn++)
    {
        if (matrix[currentRow][currentColumn] == 0)
        {
            int firstNonZeroIndex = Array.FindIndex(matrix, currentRow + 1, x => x[currentColumn] != 0);
            if (firstNonZeroIndex > 0)
            {
                // swap rows
                (matrix[currentRow], matrix[firstNonZeroIndex]) = (matrix[firstNonZeroIndex], matrix[currentRow]);
            }
            else
            {
                // all zeros
                continue;
            }
        }
        // zero rows below pivot
        foreach (Fraction[] row in matrix.AsSpan()[(currentRow + 1)..])
        {
            if (row[currentColumn] != 0)
            {
                Fraction multiplier = -row[currentColumn] / matrix[currentRow][currentColumn];
                for (int c = 0; c < row.Length; c++)
                {
                    row[c] += multiplier * matrix[currentRow][c];
                }
            }
        }
        if (++currentRow == matrix.Length)
        {
            return;
        }
    }
}

static Fraction[][] UpdateMatrix(Fraction[][] matrix, int column, int value)
{
    List<List<Fraction>> newMatrix = [.. matrix.Select(x => x.ToList())];
    foreach (List<Fraction> row in newMatrix)
    {
        row[^1] -= value * row[column];
        row.RemoveAt(column);
    }
    return [.. newMatrix.Select(x => x.ToArray())];
}

record struct Term(int Variable, Fraction Coefficient);

readonly struct Fraction : IEquatable<Fraction>
{
    private Fraction(int value)
    {
        Numerator = value;
        Denominator = 1;
    }

    private Fraction(int numerator, int denominator)
    {
        if (denominator < 0)
        {
            denominator = -denominator;
            numerator = -numerator;
        }
        int gcd = Gcd(Math.Abs(numerator), denominator);
        Numerator = numerator / gcd;
        Denominator = denominator / gcd;
    }

    public int Numerator { get; private init; }

    public int Denominator { get; private init; }

    public override readonly string ToString()
    {
        return Denominator == 1 ? Numerator.ToString() : Numerator + "/" + Denominator;
    }

    public readonly bool Equals(Fraction other)
    {
        return Numerator == other.Numerator && Denominator == other.Denominator;
    }

    public override readonly bool Equals(object? obj)
    {
        return obj is Fraction other && Equals(other);
    }

    public override int GetHashCode()
    {
        HashCode c = new();
        c.Add(Numerator);
        c.Add(Denominator);
        return c.ToHashCode();
    }

    public readonly int? AsInt()
    {
        return Denominator == 1 ? Numerator : null;
    }

    public readonly int ToInt()
    {
        if (Denominator != 1)
        {
            throw new InvalidOperationException(Numerator + "/" + Denominator);
        }
        return Numerator;
    }

    public static Fraction operator +(Fraction operand) => operand;
    public static Fraction operator -(Fraction operand) => new(-operand.Numerator, operand.Denominator);
    public static Fraction operator +(Fraction left, Fraction right) => new(left.Numerator * right.Denominator + right.Numerator * left.Denominator, left.Denominator * right.Denominator);
    public static Fraction operator -(Fraction left, Fraction right) => left + -right;
    public static Fraction operator *(Fraction left, Fraction right) => new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
    public static Fraction operator /(Fraction left, Fraction right) => right.Numerator == 0 ? throw new DivideByZeroException() : new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
    public static bool operator ==(Fraction left, Fraction right) => left.Equals(right);
    public static bool operator !=(Fraction left, Fraction right) => !left.Equals(right);
    public static implicit operator Fraction(int value) => new(value);

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }
}
