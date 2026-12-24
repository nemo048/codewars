using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CompilerKata;

public abstract record Ast(string Operation)
{
    public string op() => Operation;
}

public sealed record BinOp(string Operation, Ast Left, Ast Right) : Ast(Operation)
{
    public Ast a() => Left;
    public Ast b() => Right;
}

public sealed record UnOp(string Operation, int Value) : Ast(Operation)
{
    public int n() => Value;
}

public class SolutionTests
{
    private const string Sample = "[ x y z ] ( 2*3*x + 5*y - 3*z ) / (1 + 3 + 2*2)";

    [Test]
    public void Pass1BuildsCodewarsSampleTree()
    {
        var first = new BinOp("*", new BinOp("*", Number(2), Number(3)), Argument(0));
        var second = new BinOp("*", Number(5), Argument(1));
        var third = new BinOp("*", Number(3), Argument(2));
        var numerator = new BinOp("-", new BinOp("+", first, second), third);
        var denominator = new BinOp("+",
            new BinOp("+", Number(1), Number(3)),
            new BinOp("*", Number(2), Number(2)));

        Assert.That(new Compiler().pass1(Sample), Is.EqualTo(new BinOp("/", numerator, denominator)));
    }

    [Test]
    public void Pass2FoldsCodewarsSampleConstants()
    {
        var compiler = new Compiler();
        var first = new BinOp("*", Number(6), Argument(0));
        var second = new BinOp("*", Number(5), Argument(1));
        var third = new BinOp("*", Number(3), Argument(2));
        var numerator = new BinOp("-", new BinOp("+", first, second), third);

        Assert.That(compiler.pass2(compiler.pass1(Sample)), Is.EqualTo(new BinOp("/", numerator, Number(8))));
    }

    [TestCase(0, 0, 3)]
    [TestCase(8, 0, 8)]
    [TestCase(8, 16, 2)]
    public void RunsCodewarsSample(int y, int z, int expected)
    {
        Assert.That(Run(Sample, 4, y, z), Is.EqualTo(expected));
    }

    [Test]
    public void Pass1PreservesParenthesesAndParameterOrder()
    {
        var sum = new BinOp("+", Argument(0), Argument(1));
        var tree = new Compiler().pass1("[ first second ] (first + second) / 2");

        Assert.That(tree, Is.EqualTo(new BinOp("/", sum, Number(2))));
    }

    [Test]
    public void Pass2LeavesOriginalTreeIntact()
    {
        var compiler = new Compiler();
        var tree = compiler.pass1("[ x ] x + 2*5");
        var folded = compiler.pass2(tree);

        Assert.That(folded, Is.EqualTo(new BinOp("+", Argument(0), Number(10))));
        Assert.That(tree, Is.EqualTo(new BinOp("+", Argument(0), new BinOp("*", Number(2), Number(5)))));
    }

    [Test]
    public void ConstantProgramCompilesToOneLoad()
    {
        var compiler = new Compiler();
        var tree = compiler.pass1("[] (3 - 10) / 2");

        Assert.That(compiler.pass3(compiler.pass2(tree)), Is.EqualTo(new[] { "IM -3" }));
    }

    [TestCase("[ a b ] a*a + b*b", 3, 4, 25)]
    [TestCase("[ first second ] (first + second) / 2", -6, 1, -2)]
    [TestCase("[x y] y", 17, -8, -8)]
    [TestCase("[x y] x-y-2", 12, 4, 6)]
    [TestCase("[x y] x/y*2", 21, 4, 10)]
    [TestCase("[x y] x/(y/2)", 20, 8, 5)]
    [TestCase("[x y] (x-y)/(x+y)", 9, -6, 5)]
    [TestCase("[x y] x - (y - (x - 11))", 12, 5, 8)]
    public void ExecutesExpression(string program, int x, int y, int expected)
    {
        Assert.That(Run(program, x, y), Is.EqualTo(expected));
    }

    [Test]
    public void HandlesDeeplyNestedOperations()
    {
        const int depth = 10000;
        var suffix = string.Concat(Enumerable.Repeat("+1)", depth));
        var program = "[x]" + new string('(', depth) + "x" + suffix;

        Assert.That(Run(program, 3), Is.EqualTo(depth + 3));
    }

    private static UnOp Number(int value) => new("imm", value);
    private static UnOp Argument(int index) => new("arg", index);

    private static int Run(string program, params int[] arguments)
    {
        var compiler = new Compiler();
        var tree = compiler.pass1(program);
        var code = compiler.pass3(compiler.pass2(tree));
        var stack = new Stack<int>();
        var r0 = 0;
        var r1 = 0;

        foreach (var instruction in code)
        {
            Execute(instruction);
        }

        Assert.That(stack, Is.Empty);

        return r0;

        void Execute(string instruction)
        {
            switch (instruction[..2])
            {
                case "IM": r0 = int.Parse(instruction[3..]); break;
                case "AR": r0 = arguments[int.Parse(instruction[3..])]; break;
                case "SW": (r0, r1) = (r1, r0); break;
                case "PU": stack.Push(r0); break;
                case "PO": r0 = stack.Pop(); break;
                case "AD": r0 += r1; break;
                case "SU": r0 -= r1; break;
                case "MU": r0 *= r1; break;
                case "DI": r0 /= r1; break;
                default: throw new InvalidOperationException(instruction);
            }
        }
    }
}
