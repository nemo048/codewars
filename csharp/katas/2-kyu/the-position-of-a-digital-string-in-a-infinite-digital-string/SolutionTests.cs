using System;
using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("456", 3)]
    [TestCase("454", 79)]
    [TestCase("455", 98)]
    [TestCase("910", 8)]
    [TestCase("9100", 188)]
    [TestCase("99100", 187)]
    [TestCase("00101", 190)]
    [TestCase("001", 190)]
    [TestCase("00", 190)]
    [TestCase("123456789", 0)]
    [TestCase("1234567891", 0)]
    [TestCase("123456798", 1_000_000_071)]
    [TestCase("10", 9)]
    [TestCase("53635", 13_034)]
    [TestCase("040", 1_091)]
    [TestCase("11", 11)]
    [TestCase("99", 168)]
    [TestCase("667", 122)]
    [TestCase("0404", 15_050)]
    [TestCase("949225100", 382_689_688)]
    [TestCase("58257860625", 24_674_951_477L)]
    [TestCase("3999589058124", 6_957_586_376_885L)]
    [TestCase("555899959741198", 1_686_722_738_828_503L)]
    [TestCase("01", 10)]
    [TestCase("091", 170)]
    [TestCase("0910", 2_927)]
    [TestCase("0991", 2_617)]
    [TestCase("09910", 2_617)]
    [TestCase("09991", 35_286)]
    public void MatchesCodewarsSample(string digits, long expected)
    {
        Assert.That(InfiniteDigitalString.findPosition(digits), Is.EqualTo(expected));
    }

    [TestCase("99130", 4_087)]
    [TestCase("9910001001", 2_887)]
    [TestCase("00010001", 38_891)]
    [TestCase("999100010011002", 2_886)]
    [TestCase("000000000000000", 14_888_888_888_888_890L)]
    public void HandlesCarriesAndLeadingZeros(string digits, long expected)
    {
        Assert.That(InfiniteDigitalString.findPosition(digits), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesDirectSearchForEveryThreeDigitString()
    {
        var sequence = string.Concat(Enumerable.Range(1, 1_000));

        for (var value = 0; value < 1_000; value++)
        {
            var digits = value.ToString("D3");
            var expected = sequence.IndexOf(digits, StringComparison.Ordinal);
            Assert.That(InfiniteDigitalString.findPosition(digits), Is.EqualTo(expected), digits);
        }
    }
}
