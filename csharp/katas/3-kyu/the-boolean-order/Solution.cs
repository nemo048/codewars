using System;
using System.Numerics;

public class BooleanOrder(string operands, string operators)
{
    private readonly record struct Counts(BigInteger True, BigInteger False)
    {
        public BigInteger Total => True + False;
    }

    public BigInteger Solve()
    {
        var counts = new Counts[operands.Length, operands.Length];
        for (var start = operands.Length - 1; start >= 0; start--)
        {
            FillRow(counts, start);
        }

        return counts[0, operands.Length - 1].True;
    }

    private void FillRow(Counts[,] counts, int start)
    {
        counts[start, start] = operands[start] switch
        {
            't' => new Counts(1, 0),
            'f' => new Counts(0, 1),
            _ => throw new ArgumentException(nameof(operands))
        };

        for (var end = start + 1; end < operands.Length; end++)
        {
            counts[start, end] = CountWays(counts, start, end);
        }
    }

    private Counts CountWays(Counts[,] counts, int start, int end)
    {
        var trueWays = BigInteger.Zero;
        var falseWays = BigInteger.Zero;
        for (var split = start; split < end; split++)
        {
            var left = counts[start, split];
            var right = counts[split + 1, end];
            var ways = Combine(left, operators[split], right);
            trueWays += ways.True;
            falseWays += ways.False;
        }

        return new Counts(trueWays, falseWays);
    }

    private static Counts Combine(Counts left, char operation, Counts right)
    {
        var total = left.Total * right.Total;
        var trueWays = operation switch
        {
            '&' => left.True * right.True,
            '|' => total - left.False * right.False,
            '^' => left.True * right.False + left.False * right.True,
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };

        return new Counts(trueWays, total - trueWays);
    }
}
