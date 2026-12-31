using NUnit.Framework;

public class SolutionTests
{
    [TestCase("0", "25", 4)]
    [TestCase("0", "10", 3)]
    [TestCase("6", "25", 2)]
    [TestCase("10", "100", 4)]
    [TestCase("100", "1000", 12)]
    [TestCase("100000", "12345678900000000", 718650)]
    public void MatchesCodewarsSample(string x, string y, long expected)
    {
        Assert.That(UpsideDownNumbers.UpsideDown(x, y), Is.EqualTo(expected));
    }

    [TestCase("0", "1", 2)]
    [TestCase("2", "7", 0)]
    [TestCase("8", "11", 2)]
    [TestCase("69", "96", 3)]
    [TestCase("97", "100", 0)]
    [TestCase("160", "179", 0)]
    [TestCase("180", "181", 1)]
    [TestCase("1900", "1960", 0)]
    [TestCase("1960", "1961", 1)]
    [TestCase("1961", "1962", 1)]
    [TestCase("1962", "1999", 0)]
    public void CountsOnlyNumbersWithinBothBounds(string x, string y, long expected)
    {
        Assert.That(UpsideDownNumbers.UpsideDown(x, y), Is.EqualTo(expected));
    }

    [Test]
    public void CountsTheEntireRange()
    {
        var maximum = new string('9', 42);

        Assert.That(UpsideDownNumbers.UpsideDown("0", maximum), Is.EqualTo(762_939_453_124_999L));
    }

    [Test]
    public void DistinguishesAdjacentNumbersWithFortyTwoDigits()
    {
        var powerOfTen = "1" + new string('0', 41);
        var firstValid = "1" + new string('0', 40) + "1";

        Assert.That(UpsideDownNumbers.UpsideDown(powerOfTen, firstValid), Is.EqualTo(1));
    }

    [Test]
    public void SupportsTheInstanceMethodFromTheStarterCode()
    {
        Assert.That(new UpsideDownNumbers().upsideDown("0", "25"), Is.EqualTo(4));
    }
}
