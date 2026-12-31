using System.Linq;

public class UpsideDownNumbers
{
    public double upsideDown(string x, string y)
    {
        return UpsideDown(x, y);
    }

    public static double UpsideDown(string x, string y)
    {
        return CountUpTo(y, inclusive: true) - CountUpTo(x, inclusive: false);
    }

    private static long CountUpTo(string bound, bool inclusive)
    {
        var count = CountShorter(bound.Length);
        var completions = CountCombinations(bound.Length);
        var candidate = bound.ToCharArray();
        var prefixMatches = true;
        var prefixLength = (bound.Length + 1) / 2;

        for (var i = 0; i < prefixLength && prefixMatches; i++)
        {
            var digits = AllowedDigits(i, bound.Length);
            completions /= digits.Length;
            count += digits.Count(digit => digit < bound[i]) * completions;
            prefixMatches = digits.Contains(bound[i]);
            candidate[^(i + 1)] = Rotate(bound[i]);
        }

        if (!prefixMatches)
        {
            return count;
        }

        var comparison = string.CompareOrdinal(new string(candidate), bound);
        if (comparison < 0 || (inclusive && comparison == 0))
        {
            count++;
        }

        return count;
    }

    private static long CountShorter(int length)
    {
        if (length == 1)
        {
            return 0;
        }

        var total = 3L;
        var evenCount = 4L;
        for (var digits = 2; digits + 1 < length; digits += 2)
        {
            total += evenCount + 3 * evenCount;
            evenCount *= 5;
        }

        if (length % 2 == 1)
        {
            total += evenCount;
        }

        return total;
    }

    private static long CountCombinations(int length)
    {
        var count = 1L;
        for (var i = 0; i < (length + 1) / 2; i++)
        {
            count *= AllowedDigits(i, length).Length;
        }

        return count;
    }

    private static string AllowedDigits(int index, int length)
    {
        if (index == length - 1 - index)
        {
            return "018";
        }

        if (index == 0)
        {
            return "1689";
        }

        return "01689";
    }

    private static char Rotate(char digit)
    {
        return digit switch
        {
            '6' => '9',
            '9' => '6',
            _ => digit
        };
    }
}
