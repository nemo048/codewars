using NUnit.Framework;

public class SolutionTests
{
    [TestCase(".", ".")]
    [TestCase("a", "a")]
    [TestCase("a|b", "(a|b)")]
    [TestCase("a*", "a*")]
    [TestCase("(a)", "a")]
    [TestCase("(a)*", "a*")]
    [TestCase("(a|b)*", "(a|b)*")]
    [TestCase("a|b*", "(a|b*)")]
    [TestCase("abcd", "(abcd)")]
    [TestCase("ab|cd", "((ab)|(cd))")]
    [TestCase("ab*", "(ab*)")]
    [TestCase("(ab)*", "(ab)*")]
    [TestCase("ab|a", "((ab)|a)")]
    [TestCase("a(b|a)", "(a(b|a))")]
    [TestCase("ab", "(ab)")]
    [TestCase("a.*", "(a.*)")]
    [TestCase("(a.*)|(bb)", "((a.*)|(bb))")]
    [TestCase("((aa)|ab)*|a", "(((aa)|(ab))*|a)")]
    [TestCase("((a.)|.b)*|a", "(((a.)|(.b))*|a)")]
    public void MatchesCodewarsSample(string input, string expected)
    {
        Assert.That(RegExpParser.parse(input)?.ToString(), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("(")]
    [TestCase(")(")]
    [TestCase("*")]
    [TestCase("a(")]
    [TestCase("a)")]
    [TestCase("()")]
    [TestCase("a()b")]
    [TestCase("a**")]
    [TestCase("(a)**")]
    [TestCase("(*a)")]
    [TestCase("a|*b")]
    [TestCase("a|b|c")]
    [TestCase("(a|b|c)")]
    [TestCase("a||b")]
    [TestCase("|")]
    [TestCase("(|)")]
    [TestCase("||a")]
    [TestCase("a||")]
    [TestCase("|*a")]
    [TestCase("((a)")]
    public void RejectsInvalidExpression(string input)
    {
        Assert.That(RegExpParser.parse(input), Is.Null);
    }

    [TestCase("((Jpqy+TTUi8d)|)", "((Jpqy+TTUi8d)|)")]
    [TestCase("(|(ab))", "(|(ab))")]
    [TestCase("a|", "(a|)")]
    [TestCase("|a", "(|a)")]
    [TestCase("(a|)b", "((a|)b)")]
    [TestCase("a(|b)", "(a(|b))")]
    [TestCase("((ab)|)*", "((ab)|)*")]
    public void MatchesCodewarsRandomStringsAtGroupBoundaries(string input, string expected)
    {
        Assert.That(RegExpParser.parse(input)?.ToString(), Is.EqualTo(expected));
    }

    [TestCase("a|(b|c)", "(a|(b|c))")]
    [TestCase("(a|b)|c", "((a|b)|c)")]
    [TestCase("(a|b)|(c|d)", "((a|b)|(c|d))")]
    [TestCase("(ab)(cd)", "((ab)(cd))")]
    [TestCase("a(bc)*d", "(a(bc)*d)")]
    [TestCase("(a*)*", "a**")]
    [TestCase("a*b*.*", "(a*b*.*)")]
    [TestCase(" +?я", "( +?я)")]
    public void PreservesGroupsAndLiterals(string input, string expected)
    {
        Assert.That(RegExpParser.parse(input)?.ToString(), Is.EqualTo(expected));
    }

    [Test]
    public void HandlesDeeplyNestedGroups()
    {
        const int depth = 50_000;
        var input = new string('(', depth) + "a" + new string(')', depth);

        Assert.That(RegExpParser.parse(input)?.ToString(), Is.EqualTo("a"));
    }
}
