using System;
using System.Collections.Generic;
using System.Numerics;

public static class Kata
{
    public static int Tower(BigInteger b, BigInteger h, int m)
    {
        if (h.IsZero || b.IsOne)
        {
            return 1 % m;
        }

        var moduli = new Stack<int>();
        while (h > 1 && m > 1)
        {
            moduli.Push(m);
            m = Totient(m);
            h--;
        }

        var remainder = (int)(b % m);
        while (moduli.TryPop(out var modulus))
        {
            var exponent = remainder + ExponentOffset(b, h, m);
            remainder = (int)BigInteger.ModPow(b, exponent, modulus);
            m = modulus;
            h++;
        }

        return remainder;
    }

    private static long ExponentOffset(BigInteger b, BigInteger height, int period)
    {
        var threshold = period;
        while (height > 0 && threshold > 1)
        {
            threshold = MinimumExponent(b, threshold);
            height--;
        }

        if (threshold > 1)
        {
            return 0;
        }

        return period;
    }

    private static int MinimumExponent(BigInteger b, int threshold)
    {
        var power = BigInteger.One;
        var exponent = 0;
        while (power < threshold)
        {
            power *= b;
            exponent++;
        }

        return exponent;
    }

    private static int Totient(int value)
    {
        var result = value;
        while (value > 1)
        {
            var prime = SmallestPrimeFactor(value);
            result -= result / prime;
            value = RemoveFactor(value, prime);
        }

        return result;
    }

    private static int SmallestPrimeFactor(int value)
    {
        var limit = (int)Math.Sqrt(value);
        var factor = 2;
        while (factor <= limit && value % factor != 0)
        {
            factor++;
        }

        if (factor > limit)
        {
            return value;
        }

        return factor;
    }

    private static int RemoveFactor(int value, int factor)
    {
        while (value % factor == 0)
        {
            value /= factor;
        }

        return value;
    }
}
