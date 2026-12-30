using System;
using System.Text;

public class InfiniteDigitalString
{
    public static long findPosition(string str)
    {
        var best = CountDigitsBefore(long.Parse("1" + str)) + 1;

        for (var split = 0; split < str.Length; split++)
        {
            var position = FindAtBoundary(str[..split], str[split..]);
            best = Math.Min(best, position);
        }

        return best;
    }

    private static long FindAtBoundary(string previousEnd, string remaining)
    {
        if (remaining[0] == '0')
        {
            return long.MaxValue;
        }

        var modulus = 1L;
        var suffix = 0L;

        foreach (var digit in previousEnd)
        {
            modulus *= 10;
            suffix = suffix * 10 + (digit - '0');
        }

        var nextSuffix = (suffix + 1) % modulus;
        var prefix = 0L;
        var best = long.MaxValue;

        foreach (var digit in remaining)
        {
            prefix = prefix * 10 + (digit - '0');
            var number = prefix * modulus + nextSuffix;
            best = Math.Min(best, MatchPosition(number, remaining, previousEnd.Length));
        }

        return best;
    }

    private static long MatchPosition(long number, string remaining, int offset)
    {
        var text = new StringBuilder();
        var current = number;

        while (text.Length < remaining.Length)
        {
            text.Append(current++);
        }

        if (!text.ToString().StartsWith(remaining, StringComparison.Ordinal))
        {
            return long.MaxValue;
        }

        return CountDigitsBefore(number) - offset;
    }

    private static long CountDigitsBefore(long number)
    {
        var count = 0L;

        for (var power = 1L; power < number; power *= 10)
        {
            count += number - power;
        }

        return count;
    }
}
