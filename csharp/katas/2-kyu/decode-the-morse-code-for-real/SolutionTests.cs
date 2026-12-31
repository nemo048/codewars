using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSample()
    {
        const string bits = "0000000011011010011100000110000001111110100111110011111100000000000111011111111011111011111000000101100011111100000111110011101100000100000";

        var morse = MorseCodeDecoder.decodeBitsAdvanced(bits);

        Assert.That(morse, Is.EqualTo(".... . -.--   .--- ..- -.. ."));
        Assert.That(MorseCodeDecoder.decodeMorse(morse), Is.EqualTo("HEY JUDE"));
    }

    [TestCase("", "")]
    [TestCase("0000000", "")]
    [TestCase("1", ".")]
    [TestCase("00011111111000", ".")]
    [TestCase("111000111", "..")]
    [TestCase("1110111", "--")]
    [TestCase("1001", ". .")]
    [TestCase("100000001", ".   .")]
    public void DecodesShortSignals(string bits, string expected)
    {
        Assert.That(MorseCodeDecoder.decodeBitsAdvanced(bits), Is.EqualTo(expected));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(13)]
    public void PreservesLetterAndWordGapsAtDifferentSpeeds(int unit)
    {
        var bits = "0001010101000101000000011101110111000111010111000"
            .Replace("1", new string('1', unit))
            .Replace("0", new string('0', unit));

        var morse = MorseCodeDecoder.decodeBitsAdvanced(bits);

        Assert.That(morse, Is.EqualTo(".... ..   --- -.-"));
        Assert.That(MorseCodeDecoder.decodeMorse(morse), Is.EqualTo("HI OK"));
    }

    [Test]
    public void DistinguishesDotsFromDashesAtAFractionalRate()
    {
        const string bits = "1001101000011101111001111000001011001";

        Assert.That(MorseCodeDecoder.decodeBitsAdvanced(bits), Is.EqualTo("... --- ..."));
    }

    [Test]
    public void TriesAnotherTimingWhenTwoLettersMergeIntoAnUnknownCode()
    {
        const string bits = "111001110001111111100011000001110001110011111111";

        Assert.That(MorseCodeDecoder.decodeBitsAdvanced(bits), Is.EqualTo("..-. ..-"));
    }

    [TestCase("", "")]
    [TestCase("     ", "")]
    [TestCase("  ... --- ...  ", "SOS")]
    [TestCase("...---...   .---- ..--- ...-- -.-.--", "SOS 123!")]
    [TestCase(".-   -...   -.-.", "A B C")]
    public void TranslatesMorseCode(string morse, string expected)
    {
        Assert.That(MorseCodeDecoder.decodeMorse(morse), Is.EqualTo(expected));
    }
}
