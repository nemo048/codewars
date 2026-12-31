using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace LinearSystems;

public class LinearSystem
{
    public string Solve(string input)
    {
        var matrix = input.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseRow)
            .ToArray();
        var variableCount = matrix[0].Length - 1;
        var pivots = new Dictionary<int, BigInteger[]>();

        for (var column = 0; column < variableCount && pivots.Count < matrix.Length; column++)
        {
            ReduceColumn(matrix, column, pivots);
        }

        if (matrix.Skip(pivots.Count).Any(row => !row[^1].IsZero))
        {
            return "SOL=NONE";
        }

        return FormatSolution(variableCount, pivots);
    }

    private static BigInteger[] ParseRow(string line)
    {
        var values = line.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseFraction)
            .ToArray();
        var commonDenominator = values.Select(value => value.Denominator)
            .Aggregate(BigInteger.One, LeastCommonMultiple);

        return values.Select(value => value.Numerator * (commonDenominator / value.Denominator))
            .ToArray();
    }

    private static (BigInteger Numerator, BigInteger Denominator) ParseFraction(string text)
    {
        var parts = text.Split('/');
        var numerator = BigInteger.Parse(parts[0]);
        if (parts.Length == 1)
        {
            return (numerator, BigInteger.One);
        }

        return (numerator, BigInteger.Parse(parts[1]));
    }

    private static BigInteger LeastCommonMultiple(BigInteger a, BigInteger b)
    {
        return a / BigInteger.GreatestCommonDivisor(a, b) * BigInteger.Abs(b);
    }

    private static void ReduceColumn(BigInteger[][] matrix, int column, Dictionary<int, BigInteger[]> pivots)
    {
        var next = pivots.Count;
        var index = Array.FindIndex(matrix, next, row => !row[column].IsZero);
        if (index < 0)
        {
            return;
        }

        (matrix[next], matrix[index]) = (matrix[index], matrix[next]);
        var pivot = matrix[next];
        pivots.Add(column, pivot);

        foreach (var row in matrix)
        {
            Eliminate(row, pivot, column);
        }
    }

    private static void Eliminate(BigInteger[] row, BigInteger[] pivot, int column)
    {
        var factor = row[column];
        if (row == pivot || factor.IsZero)
        {
            return;
        }

        for (var i = 0; i < row.Length; i++)
        {
            row[i] = pivot[column] * row[i] - factor * pivot[i];
        }

        var divisor = row.Aggregate(BigInteger.GreatestCommonDivisor);
        if (divisor <= 1)
        {
            return;
        }

        for (var i = 0; i < row.Length; i++)
        {
            row[i] /= divisor;
        }
    }

    private static string FormatSolution(int variableCount, Dictionary<int, BigInteger[]> pivots)
    {
        var point = Enumerable.Repeat("0", variableCount).ToArray();
        foreach (var (column, row) in pivots)
        {
            point[column] = FormatFraction(row[^1], row[column]);
        }

        var terms = new List<string> { $"SOL=({string.Join("; ", point)})" };
        foreach (var free in Enumerable.Range(0, variableCount).Except(pivots.Keys))
        {
            var direction = FormatDirection(variableCount, pivots, free);
            terms.Add($"q{terms.Count} * {direction}");
        }

        return string.Join(" + ", terms);
    }

    private static string FormatDirection(int variableCount, Dictionary<int, BigInteger[]> pivots, int free)
    {
        var vector = Enumerable.Repeat("0", variableCount).ToArray();
        vector[free] = "1";
        foreach (var (column, row) in pivots)
        {
            vector[column] = FormatFraction(-row[free], row[column]);
        }

        return $"({string.Join("; ", vector)})";
    }

    private static string FormatFraction(BigInteger numerator, BigInteger denominator)
    {
        var divisor = denominator.Sign * BigInteger.GreatestCommonDivisor(numerator, denominator);
        numerator /= divisor;
        denominator /= divisor;
        if (denominator.IsOne)
        {
            return numerator.ToString();
        }

        return $"{numerator}/{denominator}";
    }
}
