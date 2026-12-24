using System.Numerics;

public class Faberge
{
    public static BigInteger Height(BigInteger n, BigInteger m)
    {
        const int modulus = 998_244_353;
        var reducedTries = (int)(m % modulus);
        var terms = System.Math.Min((int)n, reducedTries);
        var fallingFactorial = 1L;
        var factorial = 1L;
        var scaledSum = 0L;

        for (var k = 1; k <= terms; k++)
        {
            fallingFactorial = fallingFactorial * (reducedTries - k + 1) % modulus;
            factorial = factorial * k % modulus;
            scaledSum = (scaledSum * k + fallingFactorial) % modulus;
        }

        var inverseFactorial = BigInteger.ModPow(factorial, modulus - 2, modulus);

        return scaledSum * inverseFactorial % modulus;
    }
}
