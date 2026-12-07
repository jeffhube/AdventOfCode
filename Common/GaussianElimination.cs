namespace Common;

public static class GaussianElimination
{
    public static Fraction[] Run(Fraction[][] matrix)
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
                List<Term> terms =
                [
                    .. Enumerable
                        .Range(variable + 1, row.Length - variable - 1)
                        .Select(i => new Term(i, row[i - 1]))
                        .Where(x => x.Coefficient != 0)
                        .SelectMany(x =>
                            equationsByVariable[x.Variable]
                                .Select(y => new Term(
                                    y.Variable,
                                    -x.Coefficient * y.Coefficient / variableCoeffecient
                                ))
                        )
                        .Prepend(new Term(0, row[^1] / variableCoeffecient))
                        .GroupBy(x => x.Variable)
                        .Select(x => new Term(
                            x.Key,
                            x.Select(x => x.Coefficient).Aggregate((a, b) => a + b)
                        ))
                        .Where(x => x.Coefficient != 0),
                ];
                if (terms.Count == 0)
                {
                    terms = [new Term(0, 0)];
                }
                equationsByVariable[variable] = terms;
            }
        }

        return equationsByVariable
            .OrderBy(x => x.Key)
            .Select(x =>
                x.Value.Count == 1 && x.Value[0].Variable == 0
                    ? x.Value[0].Coefficient
                    : new Fraction()
            )
            .ToArray();
    }

    static void RowEchelonForm(Fraction[][] matrix)
    {
        int variableColumns = matrix[0].Length - 1;
        int currentRow = 0;
        for (int currentColumn = 0; currentColumn < variableColumns; currentColumn++)
        {
            if (matrix[currentRow][currentColumn] == 0)
            {
                int firstNonZeroIndex = Array.FindIndex(matrix, currentRow + 1, x =>
                    x[currentColumn] != 0
                );
                if (firstNonZeroIndex > 0)
                {
                    // swap rows
                    (matrix[currentRow], matrix[firstNonZeroIndex]) = (
                        matrix[firstNonZeroIndex],
                        matrix[currentRow]
                    );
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

    record struct Term(int Variable, Fraction Coefficient);
}
