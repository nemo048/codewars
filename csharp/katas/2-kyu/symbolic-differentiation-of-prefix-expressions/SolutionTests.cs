using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("5", "0")]
    [TestCase("x", "1")]
    [TestCase("(+ x x)", "2")]
    [TestCase("(- x x)", "0")]
    [TestCase("(* x 2)", "2")]
    [TestCase("(/ x 2)", "0.5")]
    [TestCase("(^ x 2)", "(* 2 x)")]
    [TestCase("(cos x)", "(* -1 (sin x))")]
    [TestCase("(sin x)", "(cos x)")]
    [TestCase("(tan x)", "(/ 1 (^ (cos x) 2))")]
    [TestCase("(exp x)", "(exp x)")]
    [TestCase("(ln x)", "(/ 1 x)")]
    [TestCase("(+ x (+ x x))", "3")]
    [TestCase("(- (+ x x) x)", "1")]
    [TestCase("(* 2 (+ x 2))", "2")]
    [TestCase("(/ 2 (+ 1 x))", "(/ -2 (^ (+ 1 x) 2))")]
    [TestCase("(cos (+ x 1))", "(* -1 (sin (+ x 1)))")]
    [TestCase("(cos (* 2 x))", "(* 2 (* -1 (sin (* 2 x))))")]
    [TestCase("(sin (+ x 1))", "(cos (+ x 1))")]
    [TestCase("(sin (* 2 x))", "(* 2 (cos (* 2 x)))")]
    [TestCase("(tan (* 2 x))", "(/ 2 (^ (cos (* 2 x)) 2))")]
    [TestCase("(exp (* 2 x))", "(* 2 (exp (* 2 x)))")]
    public void MatchesCodewarsSample(string expression, string expected)
    {
        Assert.That(new PrefixDiff().Diff(expression), Is.EqualTo(expected));
    }

    [TestCase("(sin x)", "(* -1 (sin x))")]
    [TestCase("(exp x)", "(exp x)")]
    [TestCase("(^ x 3)", "(* 3 (* 2 x))")]
    public void MatchesCodewarsSampleForSecondDerivative(string expression, string expected)
    {
        var diff = new PrefixDiff();

        Assert.That(diff.Diff(diff.Diff(expression)), Is.EqualTo(expected));
    }

    [TestCase("(* 1 x)", "1")]
    [TestCase("(^ x 3)", "(* 3 (^ x 2))")]
    [TestCase("(+ (* 1 x) (* 2 (+ x 1)))", "3")]
    [TestCase("(* (+ x 3) 5)", "5")]
    [TestCase("(* 0 (exp x))", "0")]
    [TestCase("(cos 5)", "0")]
    [TestCase("(sin (+ (* 1 x) (* 2 3)))", "(cos (+ x 6))")]
    [TestCase("(* x (cos 0))", "(cos 0)")]
    [TestCase("(* x (sin x))", "(+ (sin x) (* x (cos x)))")]
    [TestCase("(/ x (+ x 1))", "(/ (- (+ x 1) x) (^ (+ x 1) 2))")]
    [TestCase("(ln (sin x))", "(/ (cos x) (sin x))")]
    [TestCase("(^ (sin x) 0)", "0")]
    [TestCase("(^ (sin x) 1)", "(cos x)")]
    [TestCase("(^ x -2)", "(* -2 (^ x -3))")]
    [TestCase("(^ (* 2 x) (+ 1 2))", "(* 2 (* 3 (^ (* 2 x) 2)))")]
    [TestCase("(^ 1 x)", "0")]
    [TestCase("(^ 2 x)", "(* (^ 2 x) (ln 2))")]
    [TestCase("(^ x x)", "(* (^ x x) (+ (ln x) (* x (/ 1 x))))")]
    public void DifferentiatesAndSimplifies(string expression, string expected)
    {
        Assert.That(new PrefixDiff().Diff(expression), Is.EqualTo(expected));
    }

    [Test]
    [SetCulture("ru-RU")]
    public void UsesDecimalPointForInputAndOutput()
    {
        Assert.That(new PrefixDiff().Diff("(/ (* -1.5 x) 2)"), Is.EqualTo("-0.75"));
    }

    [Test]
    public void PreservesDeeplyNestedConstantFactor()
    {
        const int depth = 20000;
        var factor = string.Concat(Enumerable.Repeat("(sin ", depth)) + "1" + new string(')', depth);

        Assert.That(new PrefixDiff().Diff($"(* x {factor})"), Is.EqualTo(factor));
    }
}
