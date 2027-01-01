using NUnit.Framework;

public class SolutionTests
{
    [TestCase("", "", "")]
    [TestCase("<", "", "")]
    [TestCase(">", "", "")]
    [TestCase("+", "", "")]
    [TestCase(".", "", "")]
    [TestCase(";", "", "\0")]
    [TestCase(">,>,>,>,>,>,>,>,<<<<<<<;>;>;>;>;>;>;>;<<<<<<<", "*", "*")]
    public void MatchesCodewarsSample(string code, string input, string expected)
    {
        Assert.That(Boolfuck.interpret(code, input), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleHelloWorld()
    {
        const string code =
            ";;;+;+;;+;+;+;+;+;+;;+;;+;;;+;;+;+;;+;;;+;;+;+;;+;+;;;;+;+;;+;;;+;;+;+;+;;;;;;;+;+;;+;;;" +
            "+;+;;;+;+;;;;+;+;;+;;+;+;;+;;;+;;;+;;+;+;;+;;;+;+;;+;;+;+;+;;;;+;+;;;+;+;+;";

        Assert.That(Boolfuck.interpret(code, ""), Is.EqualTo("Hello, world!\n"));
    }

    [Test]
    public void MatchesCodewarsSampleCopyUntilByte255()
    {
        const string code =
            ">,>,>,>,>,>,>,>,<<<<<<<[>]+<[+<]>>>>>>>>>[+]+<<<<<<<<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]+<[+" +
            "<]>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+]<<<<<<<<;>;>;>;>;>;>;>;<<<<<<<,>,>,>,>,>,>,>,<<" +
            "<<<<<[>]+<[+<]>>>>>>>>>[+]+<<<<<<<<+[>+]<[<]>>>>>>>>>]<[+<]";

        Assert.That(Boolfuck.interpret(code, "Codewars\u00ff"), Is.EqualTo("Codewars"));
    }

    [Test]
    public void MatchesCodewarsSampleCopyUntilEndOfInput()
    {
        const string code =
            ">,>,>,>,>,>,>,>,>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]+<[+<]>;>;>;>;>;>;>;>;>+<<<<<<<" +
            "<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]+<[+<]>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+]+<<<<<<<<+[" +
            ">+]<[<]>>>>>>>>>]<[+<]>,>,>,>,>,>,>,>,>+<<<<<<<<+[>+]<[<]>>>>>>>>>]<[+<]";

        Assert.That(Boolfuck.interpret(code, "Codewars"), Is.EqualTo("Codewars"));
    }

    [Test]
    public void MatchesCodewarsSampleMultiplication()
    {
        const string code =
            ">,>,>,>,>,>,>,>,>>,>,>,>,>,>,>,>,<<<<<<<<+<<<<<<<<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]+<[+<]>" +
            ">>>>>>>>>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]+<[+<]>>>>>>>>>+<<<<<<<<+[>+]<[" +
            "<]>>>>>>>>>[+]>[>]+<[+<]>>>>>>>>>[+]>[>]+<[+<]>>>>>>>>>[+]<<<<<<<<<<<<<<<<<<+<<<<<<<<+[>" +
            "+]<[<]>>>>>>>>>]<[+<]>>>>>>>>>>>>>>>>>>>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+<<<<<<<<[>]" +
            "+<[+<]>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>[+]<<<<<<<<<<<<<<<<<<<<<<<<<<[>]+<[+<]>>>>>>>>" +
            ">[+]>>>>>>>>>>>>>>>>>>+<<<<<<<<+[>+]<[<]>>>>>>>>>]<[+<]<<<<<<<<<<<<<<<<<<+<<<<<<<<+[>+]<" +
            "[<]>>>>>>>>>[+]+<<<<<<<<+[>+]<[<]>>>>>>>>>]<[+<]>>>>>>>>>>>>>>>>>>>;>;>;>;>;>;>;>;<<<<<<" +
            "<<";

        Assert.That(Boolfuck.interpret(code, "\u0008\u0009"), Is.EqualTo("\u0048"));
    }

    [TestCase(",;,;,;", "a", "\u0001")]
    [TestCase(",,,,,,,,;", "\u0080", "\u0001")]
    [TestCase(",,,,,,,,;,;", "\u00ff", "\u0001")]
    [TestCase("+,;", "", "\0")]
    [TestCase(",;,;,;,;,;,;,;,;,;,;", "\u00ff\u0002", "\u00ff\u0002")]
    public void ReadsLowBitsFirstAndClearsCellAtEndOfInput(string code, string input, string expected)
    {
        Assert.That(Boolfuck.interpret(code, input), Is.EqualTo(expected));
    }

    [TestCase("+;+;;;;;+;", "A")]
    [TestCase("+;;;;;;;;;", "\u00ff\u0001")]
    [TestCase(";;;;;;;;;", "\0\0")]
    [TestCase("ignore - . + text ; + ;", "\u0001")]
    [TestCase("<+;>;<<;>;", "\u0009")]
    [TestCase("[+[;]+;]+;", "\u0001")]
    [TestCase("+>+<[;>]", "\u0003")]
    public void ExecutesWithoutInput(string code, string expected)
    {
        Assert.That(Boolfuck.interpret(code), Is.EqualTo(expected));
    }

    [Test]
    public void KeepsDistantCellsIndependent()
    {
        var left = new string('<', 100_000);
        var right = new string('>', 100_000);
        var code = left + "+" + right + ";" + right + ";" + left + left + ";";

        Assert.That(Boolfuck.interpret(code), Is.EqualTo("\u0004"));
    }

    [Test]
    public void SkipsDeeplyNestedLoops()
    {
        var code = new string('[', 50_000) + "+;" + new string(']', 50_000) + ";";

        Assert.That(Boolfuck.interpret(code), Is.EqualTo("\0"));
    }
}
