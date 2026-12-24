using System;
using System.Numerics;

public static class Immortal
{
    public static bool Debug = false;

    public static long ElderAge(long n, long m, long k, long newp)
    {
        var xorOffset = 0L;
        var total = Int128.Zero;

        while (n > 0 && m > 0)
        {
            var width = Math.Max(n, m);
            var height = Math.Min(n, m);
            var side = 1L << BitOperations.Log2((ulong)width);
            var topRows = Math.Min(height, side);

            total += topRows * SumRange(xorOffset - k, side, newp);
            xorOffset ^= side;
            total += (height - topRows) * SumRange(xorOffset - k, side, newp);

            n = width - side;
            m = height;
        }

        return (long)(total % newp);
    }

    private static Int128 SumRange(long start, long length, long modulus)
    {
        var first = Math.Max(1, start);
        var last = start + (length - 1);
        if (last < first)
        {
            return 0;
        }

        var count = last - first + 1;

        return ((Int128)first + last) * count / 2 % modulus;
    }
}
