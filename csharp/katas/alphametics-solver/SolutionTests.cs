using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    // Sample Tests from https://www.codewars.com/kata/5b5fe164b88263ad3d00250b/train/csharp
    [TestCase("SEND + MORE = MONEY", "9567 + 1085 = 10652")]
    [TestCase("ZEROES + ONES = BINARY", "698392 + 3192 = 701584")]
    [TestCase("COUPLE + COUPLE = QUARTET", "653924 + 653924 = 1307848")]
    [TestCase("DO + YOU + FEEL = LUCKY", "57 + 870 + 9441 = 10368")]
    [TestCase("ELEVEN + NINE + FIVE + FIVE = THIRTY", "797275 + 5057 + 4027 + 4027 = 810386")]
    public void MatchesCodewarsSample(string puzzle, string expected)
    {
        Assert.That(Cryptarithm.Alphametics(puzzle), Is.EqualTo(expected));
    }

    [TestCase("BIG + CAT = LION")]
    [TestCase("JIHGFEDC + IHGFEDCB + HGFEDCBA + GFEDCBAJ + FEDCBAJI + EDCBAJIH + DCBAJIHG = EFIADHADD")]
    public void ReturnsAValidEquation(string puzzle)
    {
        string[] words = puzzle.Split(new[] { " + ", " = " }, System.StringSplitOptions.None);
        string[] sides = Cryptarithm.Alphametics(puzzle).Split(" = ");
        Assert.That(sides, Has.Length.EqualTo(2));

        string[] numbers = sides[0].Split(" + ").Append(sides[1]).ToArray();
        Assert.That(numbers, Has.Length.EqualTo(words.Length));

        var digitsByLetter = new Dictionary<char, char>();
        var usedDigits = new HashSet<char>();

        for (int term = 0; term < words.Length; term++)
        {
            Assert.That(numbers[term], Has.Length.EqualTo(words[term].Length));
            Assert.That(numbers[term][0], Is.Not.EqualTo('0'));

            for (int i = 0; i < words[term].Length; i++)
            {
                char letter = words[term][i];
                char digit = numbers[term][i];
                Assert.That(digit, Is.InRange('0', '9'));

                if (digitsByLetter.TryGetValue(letter, out char assigned))
                {
                    Assert.That(digit, Is.EqualTo(assigned));
                }
                else
                {
                    Assert.That(usedDigits.Add(digit), Is.True);
                    digitsByLetter.Add(letter, digit);
                }
            }
        }

        Assert.That(numbers[..^1].Sum(long.Parse), Is.EqualTo(long.Parse(numbers[^1])));
    }
}
