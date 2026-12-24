using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("____ _W__ ___G P___", true)]
    [TestCase("____ _P__ ____ _W_G", true)]
    [TestCase("____ ____ W__P __PG", false)]
    [TestCase("__GP _P__ W___ ____", true)]
    [TestCase("__W_ ____ ___P ___G", true)]
    [TestCase("__W_ ____ __PP ___G", true)]
    [TestCase("__W_ ____ _PPP ___G", true)]
    [TestCase("___P __PG ___P W___", false)]
    [TestCase("__P_ ____ __P_ __WG", true)]
    [TestCase("____ __PW PG__ ____", true)]
    [TestCase("__P_ ____ WP__ _G__", true)]
    [TestCase("__PG ____ __WP ____", true)]
    [TestCase("___W __P_ __G_ P___", true)]
    [TestCase("__WP _P__ ____ _G__", true)]
    [TestCase("__WP ____ __P_ P_G_", true)]
    [TestCase("__PG ___W __PP ____", true)]
    [TestCase("__P_ ____ __G_ PP_W", true)]
    [TestCase("____ ____ _P_P _GWP", true)]
    [TestCase("___P ____ P__P __GW", true)]
    [TestCase("__WP ____ P__P ___G", true)]
    public void MatchesCodewarsSample(string rooms, bool expected)
    {
        Assert.That(WumpusWorld.Solve(Parse(rooms)), Is.EqualTo(expected));
    }

    [TestCase("_G__ P___ ____ ___W")]
    [TestCase("_W__ G___ ____ ___P")]
    [TestCase("_P__ W___ ____ ___G")]
    public void CannotGuessTheFirstMove(string rooms)
    {
        Assert.That(WumpusWorld.Solve(Parse(rooms)), Is.False);
    }

    [Test]
    public void IgnoresDiagonalHazards()
    {
        Assert.That(WumpusWorld.Solve(Parse("_G__ _P__ ____ ___W")), Is.True);
    }

    [Test]
    public void CanReachGoldThroughTheLocatedWumpus()
    {
        Assert.That(WumpusWorld.Solve(Parse("____ ____ ___P __WG")), Is.True);
    }

    private static char[][] Parse(string rooms)
    {
        return rooms.Split(' ').Select(row => row.ToCharArray()).ToArray();
    }
}
