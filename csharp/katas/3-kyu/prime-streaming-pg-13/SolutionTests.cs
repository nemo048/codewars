using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(0, 2, 3, 5, 7, 11, 13, 17, 19, 23, 29)]
    [TestCase(10, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71)]
    [TestCase(100, 547, 557, 563, 569, 571, 577, 587, 593, 599, 601)]
    [TestCase(1000, 7927, 7933, 7937, 7949, 7951, 7963, 7993, 8009, 8011, 8017)]
    public void MatchesCodewarsSample(int skip, params int[] expected)
    {
        Assert.That(Primes.Stream().Skip(skip).Take(expected.Length), Is.EqualTo(expected));
    }

    [Test]
    public void ContinuesAcrossSegmentBoundary()
    {
        var primes = Primes.Stream().Skip(6_539).Take(6);

        Assert.That(primes, Is.EqualTo(new[] { 65497, 65519, 65521, 65537, 65539, 65543 }));
    }

    [Test]
    public void ExcludesSquareOf257InSecondSegment()
    {
        var primes = Primes.Stream().Skip(6_591).Take(5);

        Assert.That(primes, Is.EqualTo(new[] { 66029, 66037, 66041, 66047, 66067 }));
    }

    [Test]
    public void ContinuesBeyondTheMillionthPrime()
    {
        var primes = Primes.Stream().Skip(999_999).Take(3);

        Assert.That(primes, Is.EqualTo(new[] { 15_485_863, 15_485_867, 15_485_917 }));
    }
}
