using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public class Kata
{
    public static long PisanoPeriod(long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        var period = 1UL;
        foreach (var group in PrimeFactors((ulong)n).GroupBy(factor => factor))
        {
            var component = PrimePowerPeriod(group.Key, group.Count());
            period = checked(period / Gcd(period, component) * component);
        }

        return checked((long)period);
    }

    private static ulong PrimePowerPeriod(ulong prime, int exponent)
    {
        var modulus = prime;
        var period = prime switch
        {
            2 => 3UL,
            5 => 20UL,
            _ when prime % 5 is 1 or 4 => prime - 1,
            _ => 2 * (prime + 1)
        };

        for (var i = 1; i < exponent; i++)
        {
            modulus *= prime;
            period = checked(period * prime);
        }

        foreach (var factor in PrimeFactors(period).Distinct())
        {
            period = RemoveRedundantFactor(period, factor, modulus);
        }

        return period;
    }

    private static ulong RemoveRedundantFactor(ulong period, ulong factor, ulong modulus)
    {
        while (period % factor == 0 && IsPeriod(period / factor, modulus))
        {
            period /= factor;
        }

        return period;
    }

    private static bool IsPeriod(ulong index, ulong modulus)
    {
        var pair = (UInt128.Zero, UInt128.One);
        for (var bit = BitOperations.Log2(index); bit >= 0; bit--)
        {
            var bitIsSet = ((index >> bit) & 1) != 0;
            pair = DoubleIndex(pair, bitIsSet, modulus);
        }

        return pair == (UInt128.Zero, UInt128.One);
    }

    private static (UInt128, UInt128) DoubleIndex((UInt128, UInt128) pair, bool advance, ulong modulus)
    {
        var (current, next) = pair;
        var even = current * (2 * next + modulus - current) % modulus;
        var odd = (current * current + next * next) % modulus;
        if (advance)
        {
            return (odd, (even + odd) % modulus);
        }

        return (even, odd);
    }

    private static List<ulong> PrimeFactors(ulong value)
    {
        var factors = new List<ulong>();
        var pending = new Stack<ulong>();
        if (value > 1)
        {
            pending.Push(value);
        }

        while (pending.TryPop(out var number))
        {
            SplitOrCollect(number, pending, factors);
        }

        return factors;
    }

    private static void SplitOrCollect(ulong number, Stack<ulong> pending, List<ulong> factors)
    {
        var divisor = FindDivisor(number);
        if (divisor == number)
        {
            factors.Add(number);

            return;
        }

        pending.Push(divisor);
        pending.Push(number / divisor);
    }

    private static ulong FindDivisor(ulong number)
    {
        ulong[] bases = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37];
        var smallDivisor = bases.FirstOrDefault(prime => number % prime == 0);
        if (smallDivisor != 0)
        {
            return smallDivisor;
        }

        if (bases.All(basis => PassesMillerRabin(number, basis)))
        {
            return number;
        }

        var divisor = number;
        for (var offset = 1UL; divisor == number; offset++)
        {
            divisor = PollardRho(number, offset);
        }

        return divisor;
    }

    private static bool PassesMillerRabin(ulong number, ulong basis)
    {
        var twos = BitOperations.TrailingZeroCount(number - 1);
        var oddPart = (number - 1) >> twos;
        var residue = (ulong)BigInteger.ModPow(basis, oddPart, number);
        if (residue == 1)
        {
            return true;
        }

        for (var i = 1; i < twos && residue != number - 1; i++)
        {
            residue = (ulong)((UInt128)residue * residue % number);
        }

        return residue == number - 1;
    }

    private static ulong PollardRho(ulong number, ulong offset)
    {
        ulong Step(ulong x) => (ulong)(((UInt128)x * x + offset) % number);

        var slow = 2UL;
        var fast = 2UL;
        var divisor = 1UL;
        while (divisor == 1)
        {
            slow = Step(slow);
            fast = Step(Step(fast));
            var difference = Math.Max(slow, fast) - Math.Min(slow, fast);
            divisor = Gcd(difference, number);
        }

        return divisor;
    }

    private static ulong Gcd(ulong a, ulong b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return a;
    }
}
