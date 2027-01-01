using System;
using System.Collections.Generic;
using System.Linq;

public class Primes
{
    public static IEnumerable<int> Stream()
    {
        return SieveSegments().SelectMany(segment => segment).Prepend(2);
    }

    private static IEnumerable<IEnumerable<int>> SieveSegments()
    {
        var composite = new bool[32_768];
        var width = 2 * composite.Length;
        var divisors = SieveFirstSegment(composite);
        yield return divisors;

        for (var start = 1L + width; start <= int.MaxValue; start += width)
        {
            Array.Clear(composite);
            MarkComposites(start, composite, divisors);
            yield return UnmarkedNumbers(start, composite);
        }
    }

    private static int[] SieveFirstSegment(bool[] composite)
    {
        composite[0] = true;
        var candidates = UnmarkedNumbers(1, composite);
        MarkComposites(1, composite, candidates);

        return UnmarkedNumbers(1, composite).ToArray();
    }

    private static void MarkComposites(long start, bool[] composite, IEnumerable<int> divisors)
    {
        var end = start + 2 * composite.Length;
        foreach (var prime in divisors.TakeWhile(p => (long)p * p < end))
        {
            MarkMultiples(start, prime, composite);
        }
    }

    private static void MarkMultiples(long start, int prime, bool[] composite)
    {
        var first = Math.Max((long)prime * prime, (start + prime - 1) / prime * prime);
        if (first % 2 == 0)
        {
            first += prime;
        }

        for (var index = (first - start) / 2; index < composite.Length; index += prime)
        {
            composite[index] = true;
        }
    }

    private static IEnumerable<int> UnmarkedNumbers(long start, bool[] composite)
    {
        var index = Array.IndexOf(composite, false);
        while (index >= 0)
        {
            yield return (int)(start + 2 * index);
            index = Array.IndexOf(composite, false, index + 1);
        }
    }
}
