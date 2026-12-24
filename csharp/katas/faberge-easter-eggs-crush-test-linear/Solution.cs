using System.Numerics;

public class Faberge
{
    private const int Modulus = 998_244_353;

    public static BigInteger Height(BigInteger n, BigInteger m)
    {
        int reducedTries = (int)(m % Modulus);
        int terms = System.Math.Min((int)n, reducedTries);
        long fallingFactorial = 1;
        long factorial = 1;
        long scaledSum = 0;

        for (int k = 1; k <= terms; k++)
        {
            fallingFactorial = fallingFactorial * (reducedTries - k + 1) % Modulus;
            factorial = factorial * k % Modulus;
            scaledSum = (scaledSum * k + fallingFactorial) % Modulus;
        }

        BigInteger inverseFactorial = BigInteger.ModPow(factorial, Modulus - 2, Modulus);
        return scaledSum * inverseFactorial % Modulus;
    }
}
