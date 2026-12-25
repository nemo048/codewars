using NUnit.Framework;

public class SolutionTests
{
    [TestCase("", "")]
    [TestCase("1()", "1()")]
    [TestCase("123()", "123()")]
    [TestCase("a()", "a()")]
    [TestCase("abc()", "abc()")]
    [TestCase("call()", "call()")]
    [TestCase("%^&*(", "")]
    [TestCase("x9x92xb29xub29bx120()!(", "")]
    [TestCase("invoke  (       a    ,   b   )", "invoke(a,b)")]
    [TestCase("invoke(a, b)", "invoke(a,b)")]
    [TestCase("call({})", "call((){})")]
    [TestCase("f({a->})", "f((a){})")]
    [TestCase("f({a->a})", "f((a){a;})")]
    [TestCase("call(\n){}", "call((){})")]
    [TestCase("invoke  (       a    ,   b   ) { } ", "invoke(a,b,(){})")]
    [TestCase("f(x){a->}", "f(x,(a){})")]
    [TestCase("f(a,b){a->a}", "f(a,b,(a){a;})")]
    [TestCase("run{a}", "run((){a;})")]
    [TestCase("{}()", "(){}()")]
    [TestCase("{a->a}(233)", "(a){a;}(233)")]
    public void MatchesCodewarsSample(string input, string expected)
    {
        Assert.That(Transpiler.transpile(input), Is.EqualTo(expected));
    }

    [TestCase("fun()", "fun()")]
    [TestCase("fun(a)", "fun(a)")]
    [TestCase("fun(a, b)", "fun(a,b)")]
    [TestCase("fun {}", "fun((){})")]
    [TestCase("fun(a, {})", "fun(a,(){})")]
    [TestCase("fun(a) {}", "fun(a,(){})")]
    [TestCase("fun {a -> a}", "fun((a){a;})")]
    [TestCase("{a -> a}(1)", "(a){a;}(1)")]
    [TestCase("fun { a, b -> a b }", "fun((a,b){a;b;})")]
    [TestCase("{a, b -> a b} (1, 2)", "(a,b){a;b;}(1,2)")]
    [TestCase("f { a }", "f((){a;})")]
    [TestCase("f { a -> }", "f((a){})")]
    [TestCase("{}{}", "(){}((){})")]
    public void MatchesDescription(string input, string expected)
    {
        Assert.That(Transpiler.transpile(input), Is.EqualTo(expected));
    }

    [TestCase("f({}, {a}, 007) {b -> b}", "f((){},(){a;},007,(b){b;})")]
    [TestCase("\n_9(00,\nA_2){0, _ ->\n1 x2 _\n}", "_9(00,A_2,(0,_){1;x2;_;})")]
    [TestCase("f {a1 a 1}", "f((){a1;a;1;})")]
    [TestCase("{x -> x} {y -> y}", "(x){x;}((y){y;})")]
    public void PreservesTokensAndArgumentOrder(string input, string expected)
    {
        Assert.That(Transpiler.transpile(input), Is.EqualTo(expected));
    }

    [TestCase(" \n ")]
    [TestCase("f")]
    [TestCase("{}")]
    [TestCase("1a()")]
    [TestCase("f(1_2)")]
    [TestCase("f {1a}")]
    [TestCase("f(a b)")]
    [TestCase("f(,a)")]
    [TestCase("f(a,)")]
    [TestCase("f(a,,b)")]
    [TestCase("f(a")]
    [TestCase("f {a")]
    [TestCase("f {-> a}")]
    [TestCase("f {a, b}")]
    [TestCase("f {a, -> b}")]
    [TestCase("f {a b -> c}")]
    [TestCase("f {x - > x}")]
    [TestCase("f {x -> y -> z}")]
    [TestCase("f {x -> a, b}")]
    [TestCase("f {x -> x;}")]
    [TestCase("f(g())")]
    [TestCase("f {{}}")]
    [TestCase("f()()")]
    [TestCase("f() {} {}")]
    [TestCase("f() extra")]
    public void RejectsInvalidSyntax(string input)
    {
        Assert.That(Transpiler.transpile(input), Is.Empty);
    }
}
