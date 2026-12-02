using NUnit.Framework;

public class SolutionTests
{
    [TestCase(2, 4)]
    public void DoublesTheValue(int value, int expected)
    {
        Assert.That(Kata.Double(value), Is.EqualTo(expected));
    }
}
