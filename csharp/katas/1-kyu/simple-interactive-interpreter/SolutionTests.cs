using System;
using System.Linq;
using InterpreterKata;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("1 + 1", 2)]
    [TestCase("2 - 1", 1)]
    [TestCase("2 * 3", 6)]
    [TestCase("8 / 4", 2)]
    [TestCase("7 % 4", 3)]
    public void MatchesCodewarsSampleArithmetic(string expression, double expected)
    {
        Assert.That(new Interpreter().input(expression), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleVariables()
    {
        var interpreter = new Interpreter();

        Assert.That(interpreter.input("x = 1"), Is.EqualTo(1));
        Assert.That(interpreter.input("x"), Is.EqualTo(1));
        Assert.That(interpreter.input("x + 3"), Is.EqualTo(4));
        Assert.That(() => interpreter.input("y"), Throws.Exception);
        Assert.That(interpreter.input("x"), Is.EqualTo(1));
    }

    [Test]
    public void MatchesCodewarsSampleFunctions()
    {
        var interpreter = new Interpreter();

        Assert.That(interpreter.input("fn avg x y => (x + y) / 2"), Is.Null);
        Assert.That(interpreter.input("avg 4 2"), Is.EqualTo(3));
        Assert.That(() => interpreter.input("avg 7"), Throws.Exception);
        Assert.That(() => interpreter.input("avg 7 2 4"), Throws.Exception);
        Assert.That(interpreter.input("avg 3 2"), Is.EqualTo(2.5));
    }

    [Test]
    public void MatchesCodewarsSampleConflicts()
    {
        var interpreter = new Interpreter();

        Assert.That(interpreter.input("fn x x => 0"), Is.Null);
        Assert.That(interpreter.input("fn avg => 0"), Is.Null);
        Assert.That(() => interpreter.input("avg = 5"), Throws.Exception);
        Assert.That(interpreter.input("avg"), Is.Zero);
    }

    [TestCase("")]
    [TestCase("  \t\n ")]
    public void ReturnsNullForBlankInput(string input)
    {
        Assert.That(new Interpreter().input(input), Is.Null);
    }

    [TestCase("5 / 2", 2.5)]
    [TestCase("  .5 + 2. * 1.25  ", 3)]
    [TestCase("2 + 3*4 - 15%4", 11)]
    [TestCase("18 / 3 * 2 % 5", 2)]
    [TestCase("1-2-3", -4)]
    [TestCase("((2+3)*(4-1))/2", 7.5)]
    [TestCase("(0-7)%4", -3)]
    public void EvaluatesArithmeticInOrder(string expression, double expected)
    {
        Assert.That(new Interpreter().input(expression), Is.EqualTo(expected));
    }

    [Test]
    public void ChainsAndNestsAssignments()
    {
        var interpreter = new Interpreter();

        Assert.That(interpreter.input("x = y = 7"), Is.EqualTo(7));
        Assert.That(interpreter.input("x + 6"), Is.EqualTo(13));
        Assert.That(interpreter.input("y"), Is.EqualTo(7));
        Assert.That(interpreter.input("x = 13 + (y = 3)"), Is.EqualTo(16));
        Assert.That(interpreter.input("x - y"), Is.EqualTo(13));
        Assert.That(interpreter.input("y + (y = 5) + y"), Is.EqualTo(13));
    }

    [Test]
    public void EvaluatesVariableAndGroupedArgumentsAcrossInputs()
    {
        var interpreter = new Interpreter();
        interpreter.input("fn avg x y => (x + y) / 2");
        interpreter.input("a = 2");
        interpreter.input("b = 4");

        Assert.That(interpreter.input("avg a b"), Is.EqualTo(3));
        Assert.That(interpreter.input("a = b = 4"), Is.EqualTo(4));
        Assert.That(interpreter.input("avg a (b + 3)"), Is.EqualTo(5.5));
        Assert.That(() => interpreter.input("avg a"), Throws.Exception);
        Assert.That(interpreter.input("a + b"), Is.EqualTo(8));
    }

    [Test]
    public void ResolvesNestedCallsFromTheirArgumentCounts()
    {
        var interpreter = new Interpreter();
        interpreter.input("fn echo x => x");
        interpreter.input("fn add x y => x + y");
        interpreter.input("fn sub a b => a - b");
        interpreter.input("fn twice x=>add x x");

        Assert.That(interpreter.input("add echo 4 echo 3"), Is.EqualTo(7));
        Assert.That(interpreter.input("sub add 5 4 sub 7 2"), Is.EqualTo(4));
        Assert.That(interpreter.input("twice (1 + 2) + twice 4"), Is.EqualTo(14));
        Assert.That(interpreter.input("twice 2 + 3"), Is.EqualTo(7));
    }

    [Test]
    public void KeepsParametersLocalAndRejectsUndeclaredNamesAtDefinition()
    {
        var interpreter = new Interpreter();
        interpreter.input("x = 20");
        interpreter.input("fn bump x => x = x + 1");

        Assert.That(interpreter.input("bump 3"), Is.EqualTo(4));
        Assert.That(interpreter.input("x"), Is.EqualTo(20));
        Assert.That(() => interpreter.input("fn avg => (x + y) / 2"), Throws.Exception);
        Assert.That(() => interpreter.input("fn add x y => x + z"), Throws.Exception);
        Assert.That(() => interpreter.input("fn alter => x = 1"), Throws.Exception);
        Assert.That(() => interpreter.input("fn x => 1"), Throws.Exception);
    }

    [Test]
    public void ReplacesOnlyValidDefinitions()
    {
        var interpreter = new Interpreter();
        interpreter.input("fn inc x => x + 1");
        interpreter.input("fn next x => inc x");
        interpreter.input("a = 0");

        Assert.That(interpreter.input("a = inc a"), Is.EqualTo(1));
        Assert.That(interpreter.input("fn inc x => x + 2"), Is.Null);
        Assert.That(interpreter.input("a = inc a"), Is.EqualTo(3));
        Assert.That(() => interpreter.input("fn inc x => missing"), Throws.Exception);
        Assert.That(interpreter.input("next a"), Is.EqualTo(5));
    }

    [Test]
    public void RejectsIncompatibleCallsAfterRedefinition()
    {
        var interpreter = new Interpreter();
        interpreter.input("fn scale x => x * 2");
        interpreter.input("fn cost x => scale x + 1");
        interpreter.input("fn scale x y => x * y");

        Assert.That(() => interpreter.input("cost 2"), Throws.TypeOf<InvalidOperationException>());
        Assert.That(interpreter.input("scale 2 3"), Is.EqualTo(6));
    }

    [Test]
    public void DetectsCyclesIntroducedByRedefinition()
    {
        var interpreter = new Interpreter();
        interpreter.input("fn a => 1");
        interpreter.input("fn b => a");
        interpreter.input("fn a => b");

        Assert.That(() => interpreter.input("a"), Throws.TypeOf<InvalidOperationException>());
        interpreter.input("fn a => 2");
        Assert.That(interpreter.input("b"), Is.EqualTo(2));
    }

    [Test]
    public void PreservesStateAfterAnErrorAndSeparatesInstances()
    {
        var interpreter = new Interpreter();
        interpreter.input("_a1 = 2");
        interpreter.input("_A1 = 4");
        interpreter.input("fn avg a b => (a + b) / 2");

        Assert.That(() => interpreter.input("(_a1 = 9) + missing"), Throws.Exception);
        Assert.That(interpreter.input("avg _a1 _A1"), Is.EqualTo(3));
        Assert.That(() => new Interpreter().input("_a1"), Throws.Exception);
        Assert.That(() => new Interpreter().input("avg 1 2"), Throws.Exception);
    }

    [TestCase("1 2")]
    [TestCase("1 +")]
    [TestCase("()")]
    [TestCase("1 + (2 * 3")]
    [TestCase("1 + 2)")]
    [TestCase("2 $ + 3")]
    [TestCase("1.2.3")]
    [TestCase("2 = 1")]
    [TestCase("1 + x = 3")]
    [TestCase("x =")]
    [TestCase("fn = 1")]
    [TestCase("fn a x x => x")]
    [TestCase("fn a 5 => 5")]
    [TestCase("fn => 0")]
    [TestCase("fn a x =>")]
    [TestCase("fn a x => x +")]
    [TestCase("fn a x x")]
    [TestCase("avg(1) 2")]
    [TestCase("avg 1(2)")]
    public void RejectsMalformedInput(string input)
    {
        var interpreter = new Interpreter();
        interpreter.input("fn avg x y => (x + y) / 2");

        Assert.That(() => interpreter.input(input), Throws.Exception);
    }

    [Test]
    public void HandlesDeepGroupsAndCallsWithoutRecursion()
    {
        const int depth = 10000;
        var interpreter = new Interpreter();
        interpreter.input("fn inc x => x + 1");
        var calls = string.Concat(Enumerable.Repeat("inc ", depth));
        var grouped = new string('(', depth) + "0" + new string(')', depth);

        Assert.That(interpreter.input(calls + grouped), Is.EqualTo(depth));
    }
}
