using NUnit.Framework;

public class SolutionTests
{
    [TestCase(4, 10, "102564")]
    [TestCase(4, 16, "104")]
    public void MatchesCodewarsSample(int trailingDigit, int numberBase, string expected)
    {
        Assert.That(Kata.CalculateSpecial(trailingDigit, numberBase), Is.EqualTo(expected));
    }

    [TestCase(2, 8, "1042")]
    [TestCase(3, 8, "10262054413")]
    [TestCase(4, 8, "10204")]
    [TestCase(5, 8, "1015")]
    [TestCase(6, 8, "10127114202562304053446")]
    [TestCase(7, 8, "10112362022474404517")]
    [TestCase(2, 10, "105263157894736842")]
    [TestCase(3, 10, "1034482758620689655172413793")]
    [TestCase(5, 10, "102040816326530612244897959183673469387755")]
    [TestCase(6, 10, "1016949152542372881355932203389830508474576271186440677966")]
    [TestCase(7, 10, "1014492753623188405797")]
    [TestCase(8, 10, "1012658227848")]
    [TestCase(9, 10, "10112359550561797752808988764044943820224719")]
    [TestCase(2, 16, "10842")]
    [TestCase(3, 16, "10572620AE4C415C9882B93")]
    [TestCase(5, 16, "1033D91D2A2067B23A5440CF6474A8819EC8E95")]
    [TestCase(6, 16, "102B1DA46")]
    [TestCase(7, 16, "1024E6A17")]
    [TestCase(8, 16, "1020408")]
    [TestCase(9, 16, "101CA4B3055EE19")]
    [TestCase(10, 16, "1019C2D14EE4A")]
    [TestCase(11, 16, "101767DCE434A9B")]
    [TestCase(12, 16, "101571ED3C506B39A22D9218202AE3DA78A0D673445B24304055C7B4F141ACE688B6486080AB8F69E28359CD116C90C")]
    [TestCase(13, 16, "1013C995A47BABE74404F265691EEAF9D")]
    [TestCase(14, 16, "10125E22708092F113840497889C2024BC44E")]
    [TestCase(15, 16, "10112358E75D30336A0AB617909A3E202246B1CEBA6066D4156C2F21347C40448D639D74C0CDA82AD85E4268F880891AC73AE9819B5055B0BC84D1F")]
    public void FindsSmallestNumberForRemainingDigits(int trailingDigit, int numberBase, string expected)
    {
        Assert.That(Kata.CalculateSpecial(trailingDigit, numberBase), Is.EqualTo(expected));
    }
}
