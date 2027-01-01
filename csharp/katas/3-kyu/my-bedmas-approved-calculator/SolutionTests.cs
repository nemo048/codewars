using NUnit.Framework;

public class SolutionTests
{
    [TestCase("1 + 2", 3)]
    [TestCase("2*2", 4)]
    public void MatchesCodewarsSample(string expression, double expected)
    {
        Assert.That(Kata.Calculate(expression), Is.EqualTo(expected).Within(1e-9));
    }

    [TestCase("3+4*2", 11)]
    [TestCase("3 +                             4*   2", 11)]
    [TestCase("\t(3 + 4)\n* 2 ", 14)]
    [TestCase("20 - 6 - 4 + 1", 11)]
    [TestCase("24 / 3 * 2 / 4", 4)]
    [TestCase("2 * (3 + (8 - 2) / 4)^2", 40.5)]
    [TestCase("4^2 * 4^3", 1024)]
    [TestCase("2^3^2", 512)]
    [TestCase("(2^3)^2", 64)]
    [TestCase("9^0.5", 3)]
    [TestCase("12.75", 12.75)]
    [TestCase("0.1 + .2", 0.3)]
    [TestCase("1 / 3", 1.0 / 3)]
    [TestCase("0 * 8 + 7^0", 1)]
    public void EvaluatesExpression(string expression, double expected)
    {
        Assert.That(Kata.Calculate(expression), Is.EqualTo(expected).Within(1e-9));
    }

    [TestCase("-2^2", -4)]
    [TestCase("(-2)^2", 4)]
    [TestCase("2^-3", 0.125)]
    [TestCase("2^-2^2", 0.0625)]
    [TestCase("3 * -(2 + 5)", -21)]
    [TestCase("1 - -2", 3)]
    [TestCase("--4 / +2", 2)]
    public void HandlesUnarySigns(string expression, double expected)
    {
        Assert.That(Kata.Calculate(expression), Is.EqualTo(expected).Within(1e-9));
    }

    [Test, SetCulture("ru-RU")]
    public void UsesDecimalPointRegardlessOfCulture()
    {
        Assert.That(Kata.Calculate("1.5 + 2.5e-1"), Is.EqualTo(1.75));
    }

    [Test]
    public void HandlesDeeplyNestedParentheses()
    {
        const int depth = 10_000;
        var expression = new string('(', depth) + "2+3" + new string(')', depth);

        Assert.That(Kata.Calculate(expression), Is.EqualTo(5));
    }
}
