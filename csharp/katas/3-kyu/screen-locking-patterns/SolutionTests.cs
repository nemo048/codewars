using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase('A', 0, 0)]
    [TestCase('A', 10, 0)]
    [TestCase('B', 1, 1)]
    [TestCase('C', 2, 5)]
    [TestCase('D', 3, 37)]
    [TestCase('E', 4, 256)]
    [TestCase('E', 8, 23_280)]
    public void MatchesCodewarsSample(char firstDot, int length, int expected)
    {
        Assert.That(Kata.CountPatternsFrom(firstDot, length), Is.EqualTo(expected));
    }

    [TestCase('G', 2, 5)]
    [TestCase('F', 2, 7)]
    [TestCase('E', 2, 8)]
    [TestCase('A', 3, 31)]
    [TestCase('I', 9, 13_792)]
    [TestCase('H', 9, 15_564)]
    [TestCase('E', 9, 23_280)]
    public void CountsPatternsFromCornersEdgesAndCenter(char firstDot, int length, int expected)
    {
        Assert.That(Kata.CountPatternsFrom(firstDot, length), Is.EqualTo(expected));
    }

    [TestCase('A', -1)]
    [TestCase('J', 1)]
    public void ReturnsZeroForImpossiblePatterns(char firstDot, int length)
    {
        Assert.That(Kata.CountPatternsFrom(firstDot, length), Is.Zero);
    }

    [Test]
    public void CountsAllPatternsOfLengthsFourThroughNine()
    {
        var total = 0;
        for (var length = 4; length <= 9; length++)
        {
            total += "ABCDEFGHI".Sum(dot => Kata.CountPatternsFrom(dot, length));
        }

        Assert.That(total, Is.EqualTo(389_112));
    }
}
