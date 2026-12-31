using System;
using System.Globalization;
using Evaluation;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("2*3&2", "18")]
    [TestCase("(-(2 + 3)* (1 + 2)) * 4 & 2", "-240")]
    [TestCase("sqrt(-2)*2", "ERROR")]
    [TestCase("2*5/0", "ERROR")]
    [TestCase("-5&3&2*2-1", "-3906251")]
    [TestCase("abs(-(-1+(2*(4--3)))&2)", "169")]
    public void MatchesCodewarsSample(string expression, string expected)
    {
        Assert.That(new Evaluate().eval(expression), Is.EqualTo(expected));
    }

    [TestCase("--- 5* 2", "-10")]
    [TestCase("2 * 3 + 2 & 2 * 4", "22")]
    [TestCase("5 -- 6", "11")]
    [TestCase("((2 + 3) * (1 + 2)) * 4 & 2", "240")]
    [TestCase("((2 + 3) * (1 + 2)) * 4 & -2", "0.9375")]
    [TestCase("abs(-2 * 1e-3)", "0.002")]
    [TestCase("4 & 3 & 2", "262144")]
    [TestCase("-2&2", "-4")]
    [TestCase("(-2)&2", "4")]
    [TestCase("2&-2&2", "0.0625")]
    [TestCase("3*-2&2+-1", "-13")]
    [TestCase("18 / 3 / 2 * 4 - 5 - 2", "5")]
    [TestCase("1e2 + 1E+2 - 1e-1", "199.9")]
    [TestCase(" .25 + 2.5e-1 ", "0.5")]
    public void EvaluatesArithmetic(string expression, string expected)
    {
        Assert.That(new Evaluate().eval(expression), Is.EqualTo(expected));
    }

    [TestCase("sqrt (sin(2 + 3)*cos (1+2)) * 4 & 2", 15.5893529757165)]
    [TestCase("LoG(1000) + ln(EXP(2))", 5)]
    [TestCase("Sin  (0) + COS(0) + tan(0)", 1)]
    [TestCase("atan(1) + acos(0) - asin(1)", Math.PI / 4)]
    [TestCase("sinh(1)", 1.1752011936438014)]
    [TestCase("cosh(1)", 1.5430806348152437)]
    [TestCase("tanh(1)", 0.7615941559557649)]
    public void EvaluatesFunctions(string expression, double expected)
    {
        var result = new Evaluate().eval(expression);

        Assert.That(double.Parse(result, CultureInfo.InvariantCulture), Is.EqualTo(expected).Within(1e-8));
    }

    [TestCase("")]
    [TestCase("  ")]
    [TestCase("(5+2))")]
    [TestCase("(5+2")]
    [TestCase("()")]
    [TestCase("1 +")]
    [TestCase("++5")]
    [TestCase("(+5+1)")]
    [TestCase("1++2")]
    [TestCase("1*/2")]
    [TestCase("2^3")]
    [TestCase("2(3)")]
    [TestCase("(2)3")]
    [TestCase("1 2")]
    [TestCase("1.2.3")]
    [TestCase("1,2")]
    [TestCase("1e-")]
    [TestCase("1e -2")]
    [TestCase("si n(2)")]
    [TestCase("sin 2")]
    [TestCase("sin()")]
    [TestCase("unknown(5)")]
    [TestCase("sqrt(-2)")]
    [TestCase("1 / 0")]
    [TestCase("1/(1/0)")]
    [TestCase("asin(2)")]
    [TestCase("ln(0)")]
    [TestCase("(-1)&0.5")]
    [TestCase("exp(1000)")]
    [TestCase("1e999")]
    public void RejectsInvalidExpressions(string expression)
    {
        Assert.That(new Evaluate().eval(expression), Is.EqualTo("ERROR"));
    }

    [Test]
    [SetCulture("ru-RU")]
    public void UsesDecimalPointRegardlessOfCulture()
    {
        Assert.That(new Evaluate().eval("1.5 / 2"), Is.EqualTo("0.75"));
    }

    [Test]
    public void StartsFreshAfterAnError()
    {
        var evaluator = new Evaluate();

        Assert.That(evaluator.eval("2 + (3 / 0)"), Is.EqualTo("ERROR"));
        Assert.That(evaluator.eval("4 + 5"), Is.EqualTo("9"));
    }

    [Test]
    public void HandlesDeepNesting()
    {
        var expression = new string('(', 10000) + "42" + new string(')', 10000);

        Assert.That(new Evaluate().eval(expression), Is.EqualTo("42"));
    }
}
