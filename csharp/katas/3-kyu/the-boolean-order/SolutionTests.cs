using System.Numerics;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("tft", "^&", 2)]
    [TestCase("ttftff", "|&^&&", 16)]
    [TestCase("ttftfftf", "|&^&&||", 339)]
    [TestCase("ttftfftft", "|&^&&||^", 851)]
    [TestCase("ttftfftftf", "|&^&&||^&", 2434)]
    [TestCase("ttftfftftffttfftftftfftft", "|&^&&||^&&^^|&&||^&&||&^", 945_766_470_799L)]
    public void MatchesCodewarsSample(string operands, string operators, long expected)
    {
        var expression = new BooleanOrder(operands, operators);

        Assert.That(expression.Solve(), Is.EqualTo(new BigInteger(expected)));
    }

    [TestCase("t", "", 1)]
    [TestCase("f", "", 0)]
    [TestCase("tt", "^", 0)]
    [TestCase("ft", "^", 1)]
    [TestCase("tff", "|&", 1)]
    [TestCase("ffff", "|||", 0)]
    [TestCase("tttt", "&&&", 5)]
    public void CountsTrueParenthesizations(string operands, string operators, int expected)
    {
        var expression = new BooleanOrder(operands, operators);

        Assert.That(expression.Solve(), Is.EqualTo(new BigInteger(expected)));
    }

    [Test]
    public void CountsMoreWaysThanFitInInt64()
    {
        var expression = new BooleanOrder(new string('t', 37), new string('&', 36));
        var catalan36 = BigInteger.Parse("11959798385860453492");

        Assert.That(expression.Solve(), Is.EqualTo(catalan36));
    }
}
