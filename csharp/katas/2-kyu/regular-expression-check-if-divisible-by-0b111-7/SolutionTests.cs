using System;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("", false)]
    [TestCase("0", true)]
    public void MatchesCodewarsSampleEdgeCases(string input, bool expected)
    {
        Assert.That(Regex.IsMatch(input, BinaryRegexp.MultipleOf7()), Is.EqualTo(expected));
    }

    [TestCase(1, 99, TestName = "MatchesCodewarsSampleNumbers")]
    [TestCase(100, ushort.MaxValue)]
    public void MatchesDivisibilityBySeven(int first, int last)
    {
        var regex = new Regex(BinaryRegexp.MultipleOf7());

        for (var number = first; number <= last; number++)
        {
            var binary = Convert.ToString(number, 2);

            Assert.That(regex.IsMatch(binary), Is.EqualTo(number % 7 == 0), binary);
        }
    }

    [TestCase("7")]
    [TestCase("0b111")]
    [TestCase(" 111")]
    [TestCase("111 ")]
    [TestCase("111\n")]
    [TestCase("111\n111")]
    [TestCase("11x1")]
    public void RejectsNonBinaryInput(string input)
    {
        Assert.That(Regex.IsMatch(input, BinaryRegexp.MultipleOf7()), Is.False);
    }

    [Test]
    public void HandlesNumbersBeyondMachineIntegerRange()
    {
        var regex = new Regex(BinaryRegexp.MultipleOf7());
        var multiple = new string('1', 3_000);

        Assert.That(regex.IsMatch(multiple), Is.True);
        Assert.That(regex.IsMatch(multiple + "1"), Is.False);
    }
}
