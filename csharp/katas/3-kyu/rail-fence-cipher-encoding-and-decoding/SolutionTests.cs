using NUnit.Framework;

public class SolutionTests
{
    [TestCase("WEAREDISCOVEREDFLEEATONCE", 3, "WECRLTEERDSOEEFEAOCAIVDEN")]
    [TestCase("Hello, World!", 3, "Hoo!el,Wrdl l")]
    [TestCase("Hello, World!", 4, "H !e,Wdloollr")]
    [TestCase("", 3, "")]
    public void MatchesCodewarsSampleEncode(string text, int rails, string expected)
    {
        Assert.That(RailFenceCipher.Encode(text, rails), Is.EqualTo(expected));
    }

    [TestCase("WECRLTEERDSOEEFEAOCAIVDEN", 3, "WEAREDISCOVEREDFLEEATONCE")]
    [TestCase("H !e,Wdloollr", 4, "Hello, World!")]
    [TestCase("", 3, "")]
    public void MatchesCodewarsSampleDecode(string encoded, int rails, string expected)
    {
        Assert.That(RailFenceCipher.Decode(encoded, rails), Is.EqualTo(expected));
    }

    [TestCase("A", 2, "A")]
    [TestCase("ABC", 3, "ABC")]
    [TestCase("ABC", int.MaxValue, "ABC")]
    [TestCase("ABCDE", 2, "ACEBD")]
    [TestCase("ABCDEFGH", 4, "AGBFHCED")]
    [TestCase("ABCDEFGHIJKLMNOP", 5, "AIBHJPCGKODFLNEM")]
    [TestCase("Привет!", 3, "Первти!")]
    public void HandlesBoundaryCasesInBothDirections(string text, int rails, string encoded)
    {
        Assert.That(RailFenceCipher.Encode(text, rails), Is.EqualTo(encoded));
        Assert.That(RailFenceCipher.Decode(encoded, rails), Is.EqualTo(text));
    }
}
