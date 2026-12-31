using System;
using System.Collections.Generic;
using System.Linq;

public class MorseCodeDecoder
{
    public static string decodeBitsAdvanced(string bits)
    {
        var runs = ReadRuns(bits);
        if (runs.Count == 0)
        {
            return string.Empty;
        }

        return RankUnits(runs)
            .Select(unit => string.Concat(runs.Select(run => run.Decode(unit))))
            .First(HasKnownLetters);
    }

    public static string decodeMorse(string morseCode)
    {
        var words = morseCode.Trim().Split("   ", StringSplitOptions.RemoveEmptyEntries);

        return string.Join(" ", words.Select(DecodeWord));
    }

    private static List<Run> ReadRuns(string bits)
    {
        var signal = bits.AsSpan().Trim('0');
        var runs = new List<Run>();

        while (!signal.IsEmpty)
        {
            var bit = signal[0];
            var remaining = signal.TrimStart(bit);
            runs.Add(new Run(bit, signal.Length - remaining.Length));
            signal = remaining;
        }

        return runs;
    }

    private static bool HasKnownLetters(string message)
    {
        var letters = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return letters.All(Preloaded.MORSE_CODE.ContainsKey);
    }

    private static string DecodeWord(string word)
    {
        var letters = word.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return string.Concat(letters.Select(letter => Preloaded.MORSE_CODE[letter]));
    }

    private static IEnumerable<double> RankUnits(IEnumerable<Run> runs)
    {
        var counts = runs.GroupBy(run => run)
            .ToDictionary(group => group.Key, group => group.Count());
        var candidates = counts.Keys.SelectMany(run => run.PossibleUnits())
            .Where(unit => unit >= 1)
            .Distinct();

        return candidates.OrderBy(unit => counts.Sum(pair => pair.Value * pair.Key.SquaredError(unit)))
            .ThenByDescending(unit => unit);
    }

    private readonly record struct Run(char Bit, int Length)
    {
        public IEnumerable<double> PossibleUnits()
        {
            yield return Length;
            yield return Length / 3.0;

            if (Bit == '0')
            {
                yield return Length / 7.0;
            }
        }

        public double SquaredError(double unit)
        {
            var difference = Length - Duration(unit) * unit;

            return difference * difference;
        }

        public string Decode(double unit)
        {
            return (Bit, Duration(unit)) switch
            {
                ('1', 1) => ".",
                ('1', 3) => "-",
                ('0', 1) => "",
                ('0', 3) => " ",
                _ => "   "
            };
        }

        private int Duration(double unit)
        {
            var ambiguousPulse = Bit == '1' && Length == 2 * unit;
            if (Length < 2 * unit || ambiguousPulse)
            {
                return 1;
            }

            if (Bit == '1' || Length <= 5 * unit)
            {
                return 3;
            }

            return 7;
        }
    }
}
