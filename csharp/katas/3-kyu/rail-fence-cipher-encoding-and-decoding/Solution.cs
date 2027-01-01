using System.Collections.Generic;
using System.Linq;

public class RailFenceCipher
{
    public static string Encode(string s, int n)
    {
        var encoded = new char[s.Length];
        var index = 0;

        foreach (var position in PositionsByRail(s.Length, n))
        {
            encoded[index++] = s[position];
        }

        return new string(encoded);
    }

    public static string Decode(string s, int n)
    {
        var decoded = new char[s.Length];
        var index = 0;

        foreach (var position in PositionsByRail(s.Length, n))
        {
            decoded[position] = s[index++];
        }

        return new string(decoded);
    }

    private static IEnumerable<int> PositionsByRail(int length, int railCount)
    {
        if (railCount >= length)
        {
            return Enumerable.Range(0, length);
        }

        return Enumerable.Range(0, railCount)
            .SelectMany(rail => PositionsOnRail(length, railCount, rail));
    }

    private static IEnumerable<int> PositionsOnRail(int length, int railCount, int rail)
    {
        var step = 2L * (railCount - 1 - rail);
        var nextStep = 2L * rail;

        if (rail == 0 || rail == railCount - 1)
        {
            step = 2L * (railCount - 1);
            nextStep = step;
        }

        long position = rail;
        while (position < length)
        {
            yield return (int)position;
            position += step;
            (step, nextStep) = (nextStep, step);
        }
    }
}
