using System.Numerics;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(729, 0, 1, 0)]
    [TestCase(729, 0, 2, 1)]
    [TestCase(1, 897, 8_934_279, 1)]
    [TestCase(2, 2, 1_000, 4)]
    [TestCase(2, 3, 100_000, 16)]
    [TestCase(2, 4, 100_000_000, 65_536)]
    [TestCase(4, 2, 10_000_000, 256)]
    [TestCase(4, 3, 10, 6)]
    [TestCase(7, 1, 5, 2)]
    [TestCase(2, 5, 65_519, 68)]
    [TestCase(2, 4, 131_072, 65_536)]
    [TestCase(28, 3, 25, 21)]
    [TestCase(3, 3, 25, 12)]
    [TestCase(13, 3, 31, 11)]
    [TestCase(13, 2, 31, 11)]
    [TestCase(13, 2, 30, 13)]
    [TestCase(3, 4, 1_001, 482)]
    [TestCase(2, 6, 1_001, 471)]
    [TestCase(2, 4, 1_000, 536)]
    public void MatchesCodewarsSample(int b, int h, int m, int expected)
    {
        Assert.That(Kata.Tower(b, h, m), Is.EqualTo(expected));
    }

    [TestCase(2, 2, 4, 0)]
    [TestCase(2, 2, 8, 4)]
    [TestCase(2, 3, 8, 0)]
    [TestCase(6, 2, 12, 0)]
    public void HandlesSharedFactors(int b, int h, int m, int expected)
    {
        Assert.That(Kata.Tower(b, h, m), Is.EqualTo(expected));
    }

    [Test]
    public void HandlesValuesBeyondUnsignedLongRange()
    {
        var maximum = BigInteger.Pow(10, 20) - 1;

        Assert.That(Kata.Tower(maximum, 1, 9_999_999), Is.EqualTo(999_999));
        Assert.That(Kata.Tower(maximum, maximum, 97), Is.EqualTo(18));
        Assert.That(Kata.Tower(2, maximum, 1_000), Is.EqualTo(736));
    }

    [TestCase(2, 5)]
    [TestCase(3, 4)]
    [TestCase(4, 3)]
    [TestCase(5, 3)]
    [TestCase(12, 3)]
    public void MatchesDirectModularPower(int b, int h)
    {
        var exponent = BigInteger.One;
        for (var level = 1; level < h; level++)
        {
            exponent = BigInteger.Pow(b, (int)exponent);
        }

        for (var m = 1; m <= 500; m++)
        {
            var expected = (int)BigInteger.ModPow(b, exponent, m);
            Assert.That(Kata.Tower(b, h, m), Is.EqualTo(expected), $"m = {m}");
        }
    }
}
