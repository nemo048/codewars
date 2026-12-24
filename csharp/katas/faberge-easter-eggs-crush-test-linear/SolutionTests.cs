using System.Numerics;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(0, 14, 0)]
    [TestCase(2, 0, 0)]
    [TestCase(2, 14, 105)]
    [TestCase(7, 20, 137979)]
    [TestCase(13, 550, 621773656)]
    [TestCase(531, 550, 424414512)]
    [TestCase(10000, 100000, 132362171)]
    [TestCase(80000, 100000, 805097588)]
    public void MatchesCodewarsSample(int eggs, int tries, int expected)
    {
        Assert.That(Faberge.Height(eggs, tries), Is.EqualTo(new BigInteger(expected)));
    }

    [Test]
    public void MatchesCodewarsSampleWithMaximumTries()
    {
        Assert.That(Faberge.Height(3000, BigInteger.Pow(2, 200)), Is.EqualTo(new BigInteger(141903106)));
    }

    [TestCase(998244353, 0)]
    [TestCase(998244355, 3)]
    public void HandlesTriesNearModulus(int tries, int expected)
    {
        Assert.That(Faberge.Height(5, tries), Is.EqualTo(new BigInteger(expected)));
    }

    [Test]
    public void MatchesBothOutcomesOfEachDrop()
    {
        var heights = new BigInteger[21];
        for (var tries = 1; tries <= 50; tries++)
        {
            CheckNextDrop(heights, tries);
        }
    }

    private static void CheckNextDrop(BigInteger[] heights, int tries)
    {
        for (var eggs = heights.Length - 1; eggs >= 1; eggs--)
        {
            heights[eggs] = heights[eggs - 1] + 1 + heights[eggs];
            Assert.That(Faberge.Height(eggs, tries), Is.EqualTo(heights[eggs] % 998244353),
                $"eggs = {eggs}, tries = {tries}");
        }
    }
}
