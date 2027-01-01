using System;
using System.Numerics;
using NUnit.Framework;

namespace Solution;

public class SolutionTests
{
    [TestCase(1)]
    [TestCase(1, 0, 0)]
    [TestCase(0, 0, 0, 0)]
    [TestCase(1, 1, 2)]
    [TestCase(1, 3, 4, 2)]
    [TestCase(1, 3, 4, 5)]
    [TestCase(4, 4, 3, 6)]
    [TestCase(1, 7, 6, 21)]
    [TestCase(6, 12, 30, 21)]
    [TestCase(4, 2, 2, 2, 0)]
    [TestCase(0, 937640, 767456, 981242)]
    [TestCase(6, 123232, 694022, 140249)]
    [TestCase(6, 499942, 898102, 846073)]
    public void MatchesCodewarsSample(int expected, params int[] array)
    {
        Assert.That(Calculator.LastDigit(array), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleForSingleNumbers([Range(0, 99)] int value)
    {
        Assert.That(Calculator.LastDigit([value]), Is.EqualTo(value % 10));
    }

    [Test]
    public void MatchesCodewarsSampleForSmallPowers([Range(0, 99)] int value, [Range(0, 9)] int exponent)
    {
        var expected = (int)(BigInteger.Pow(value, exponent) % 10);

        Assert.That(Calculator.LastDigit([value, exponent]), Is.EqualTo(expected));
    }

    [TestCase(1, 2, 0, 4)]
    [TestCase(3, 3, 0, 0)]
    [TestCase(4, 2, 2, 1)]
    [TestCase(6, 2, 2, 5)]
    [TestCase(3, int.MaxValue, int.MaxValue, int.MaxValue)]
    public void HandlesBoundaryCases(int expected, params int[] array)
    {
        Assert.That(Calculator.LastDigit(array), Is.EqualTo(expected));
    }

    [Test]
    public void HandlesTallTower()
    {
        var array = new int[100_000];
        Array.Fill(array, 2);

        Assert.That(Calculator.LastDigit(array), Is.EqualTo(6));
    }
}
