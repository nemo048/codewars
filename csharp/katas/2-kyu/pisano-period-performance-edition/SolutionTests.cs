using System;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(5, 20)]
    [TestCase(47, 32)]
    [TestCase(20, 60)]
    [TestCase(101, 50)]
    [TestCase(4253, 8508)]
    [TestCase(19661, 9830)]
    [TestCase(14207, 28416)]
    [TestCase(761, 380)]
    [TestCase(440119, 444496)]
    [TestCase(1672377, 160720)]
    [TestCase(4020378, 483720)]
    [TestCase(14451817, 1804224)]
    [TestCase(1818176898, 1408320)]
    [TestCase(2438389198053L, 10624179384L)]
    public void MatchesCodewarsSample(long n, long expected)
    {
        Assert.That(Kata.PisanoPeriod(n), Is.EqualTo(expected));
    }

    [TestCase(1, 1)]
    [TestCase(1L << 62, 6_917_529_027_641_081_856L)]
    [TestCase(1_490_116_119_384_765_625L, 5_960_464_477_539_062_500L)]
    [TestCase(9_223_371_994_482_243_049L, 6_148_914_665_012_829_028L)]
    [TestCase(1_000_000_016_000_000_063L, 2_000_000_016L)]
    [TestCase(3_825_123_056_546_413_051L, 171_166_050L)]
    [TestCase(7_540_113_804_746_346_429L, 184)]
    [TestCase(9_223_372_036_854_775_433L, 6_148_914_691_236_516_956L)]
    [TestCase(long.MaxValue, 168_775_327_381_163_776L)]
    public void HandlesBoundaryCases(long n, long expected)
    {
        Assert.That(Kata.PisanoPeriod(n), Is.EqualTo(expected));
    }

    [Test]
    public void RejectsPeriodOutsideSignedLongRange()
    {
        Assert.Throws<OverflowException>(() => Kata.PisanoPeriod(9_223_372_036_854_775_783L));
    }

    [Test]
    public void MatchesDirectIterationForSmallModuli()
    {
        for (var n = 2; n <= 2000; n++)
        {
            Assert.That(Kata.PisanoPeriod(n), Is.EqualTo(CountStepsToRestart(n)), $"n = {n}");
        }
    }

    private static int CountStepsToRestart(int modulus)
    {
        var current = 0;
        var next = 1;
        var steps = 0;
        do
        {
            (current, next) = (next, (current + next) % modulus);
            steps++;
        } while (current != 0 || next != 1);

        return steps;
    }
}
