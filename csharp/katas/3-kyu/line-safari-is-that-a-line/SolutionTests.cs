using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase(true,
        "           ",
        "X---------X",
        "           ",
        "           ")]
    [TestCase(true,
        "     ",
        "  X  ",
        "  |  ",
        "  |  ",
        "  X  ")]
    [TestCase(true,
        "                    ",
        "     +--------+     ",
        "  X--+        +--+  ",
        "                 |  ",
        "                 X  ",
        "                    ")]
    [TestCase(true,
        "                     ",
        "    +-------------+  ",
        "    |             |  ",
        " X--+      X------+  ",
        "                     ")]
    [TestCase(true,
        "                      ",
        "   +-------+          ",
        "   |      +++---+     ",
        "X--+      +-+   X     ")]
    [TestCase(false, "X-----|----X")]
    [TestCase(false,
        " X  ",
        " |  ",
        " +  ",
        " X  ")]
    [TestCase(false,
        "   |--------+    ",
        "X---        ---+ ",
        "               | ",
        "               X ")]
    [TestCase(false,
        "              ",
        "   +------    ",
        "   |          ",
        "X--+      X   ",
        "              ")]
    [TestCase(false,
        "      +------+",
        "      |      |",
        "X-----+------+",
        "      |       ",
        "      X       ")]
    public void MatchesCodewarsSample(bool expected, params string[] rows)
    {
        Assert.That(Dinglemouse.Line(MakeGrid(rows)), Is.EqualTo(expected));
    }

    [TestCase("XX")]
    [TestCase("X", "X")]
    [TestCase("X+", " X")]
    [TestCase("X-+", " X+")]
    public void AcceptsShortLines(params string[] rows)
    {
        Assert.That(Dinglemouse.Line(MakeGrid(rows)), Is.True);
    }

    [TestCase("X+", "++", "X ")]
    [TestCase("X ", "++", "X+")]
    public void AcceptsLineWithOnlyOneUnambiguousDirection(params string[] rows)
    {
        Assert.That(Dinglemouse.Line(MakeGrid(rows)), Is.True);
    }

    [TestCase("X X")]
    [TestCase("X ", " X")]
    [TestCase("X+X")]
    [TestCase("X|X")]
    [TestCase("X-X  -")]
    [TestCase("XX", "++")]
    [TestCase("X-X", "   ", "+-+", "+-+")]
    public void RejectsBrokenAmbiguousOrIncompleteLines(params string[] rows)
    {
        Assert.That(Dinglemouse.Line(MakeGrid(rows)), Is.False);
    }

    private static char[][] MakeGrid(string[] rows)
    {
        return rows.Select(row => row.ToCharArray()).ToArray();
    }
}
