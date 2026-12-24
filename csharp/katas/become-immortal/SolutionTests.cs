using System;
using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(8, 5, 1, 100, 5)]
    [TestCase(8, 8, 0, 100007, 224)]
    [TestCase(25, 31, 0, 100007, 11925)]
    [TestCase(5, 45, 3, 1000007, 4323)]
    [TestCase(31, 39, 7, 2345, 1586)]
    [TestCase(545, 435, 342, 1000007, 808451)]
    [TestCase(28_827_050_410L, 35_165_045_587L, 7_109_602, 13_719_506, 5_456_283)]
    public void MatchesCodewarsSample(long n, long m, long loss, long modulus, long expected)
    {
        Assert.That(Immortal.ElderAge(n, m, loss, modulus), Is.EqualTo(expected));
    }

    [TestCase(0, 7, 0, 100)]
    [TestCase(1, 1, 0, 100)]
    [TestCase(9, 8, 15, 100)]
    [TestCase(8, 5, 1, 1)]
    [TestCase(long.MaxValue, long.MaxValue, long.MaxValue, 100)]
    public void ReturnsZero(long n, long m, long loss, long modulus)
    {
        Assert.That(Immortal.ElderAge(n, m, loss, modulus), Is.Zero);
    }

    [Test]
    public void HandlesMaximumDimensionsAndModulus()
    {
        var result = Immortal.ElderAge(long.MaxValue, long.MaxValue, 0, uint.MaxValue);

        Assert.That(result, Is.EqualTo(805_306_368L));
    }

    [Test]
    public void MatchesDirectSum([Range(1, 17)] int width, [Range(1, 17)] int height)
    {
        const int modulus = 100;
        foreach (var loss in new[] { 0, 1, 7, 8, 15, 16, 30 })
        {
            var donations = from x in Enumerable.Range(0, width)
                            from y in Enumerable.Range(0, height)
                            select Math.Max(0, (x ^ y) - loss);

            Assert.That(Immortal.ElderAge(width, height, loss, modulus),
                Is.EqualTo(donations.Sum() % modulus), $"loss = {loss}");
        }
    }
}
