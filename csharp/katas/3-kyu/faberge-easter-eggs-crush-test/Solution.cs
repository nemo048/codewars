using System.Numerics;

public class Faberge
{
    public static BigInteger Height(int n, int m)
    {
        if (n <= m / 2)
        {
            return SumBinomialCoefficients(m, n) - 1;
        }

        var maximumHeight = (BigInteger.One << m) - 1;
        if (n >= m)
        {
            return maximumHeight;
        }

        return maximumHeight - SumBinomialCoefficients(m, m - n - 1);
    }

    private static BigInteger SumBinomialCoefficients(int row, int lastIndex)
    {
        var coefficient = BigInteger.One;
        var sum = BigInteger.One;

        for (var k = 1; k <= lastIndex; k++)
        {
            coefficient = coefficient * (row - k + 1) / k;
            sum += coefficient;
        }

        return sum;
    }
}
