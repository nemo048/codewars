using LinearSystems;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("1 2 0 0 7\n0 3 4 0 8\n0 0 5 6 9",
        "SOL=(97/15; 4/15; 9/5; 0) + q1 * (-16/5; 8/5; -6/5; 1)")]
    [TestCase("1 5/2 1/2 0 4 1/8\n0 5 2 -5/2 6 2",
        "SOL=(-7/8; 2/5; 0; 0; 0) + q1 * (1/2; -2/5; 1; 0; 0) + q2 * (-5/4; 1/2; 0; 1; 0) + q3 * (-1; -6/5; 0; 0; 1)")]
    [TestCase("1 2 3 4\n6 6 7 8\n9 10 11 12", "SOL=(0; -1; 2)")]
    [TestCase("1 2 3 4", "SOL=(4; 0; 0) + q1 * (-2; 1; 0) + q2 * (-3; 0; 1)")]
    [TestCase("3/2 1/2 3", "SOL=(2; 0) + q1 * (-1/3; 1)")]
    [TestCase("1 2 2\n1 2 2\n2 4 4", "SOL=(2; 0) + q1 * (-2; 1)")]
    [TestCase("0 0 0\n0 0 0", "SOL=(0; 0) + q1 * (1; 0) + q2 * (0; 1)")]
    [TestCase("0 0 0 0\n0 0 0 0", "SOL=(0; 0; 0) + q1 * (1; 0; 0) + q2 * (0; 1; 0) + q3 * (0; 0; 1)")]
    [TestCase("0 0 1 2 1\n1 2 1 3 1\n1 2 2 5 3", "SOL=NONE")]
    [TestCase("0 0 1 2 1\n1 2 1 3 1\n1 2 2 5 2",
        "SOL=(0; 0; 1; 0) + q1 * (-2; 1; 0; 0) + q2 * (-1; 0; -2; 1)")]
    [TestCase("1/20 -10/3 -10/9 -13\n-29 8 -27/4 0\n-26 -14 25 10/7",
        "SOL=(3343180/9270107; 4197595/1324301; 20461200/9270107)")]
    public void MatchesCodewarsSample(string input, string expected)
    {
        Assert.That(new LinearSystem().Solve(input), Is.EqualTo(expected));
    }

    [TestCase("0 1", "SOL=NONE")]
    [TestCase("0 0", "SOL=(0) + q1 * (1)")]
    [TestCase("-6/8 10/12", "SOL=(-10/9)")]
    [TestCase("0 1 3\n2 1 7\n1 1 5", "SOL=(2; 3)")]
    [TestCase("0 0 0\n0 -4 6", "SOL=(0; -3/2) + q1 * (1; 0)")]
    [TestCase("2 1 4\n4 2 9", "SOL=NONE")]
    [TestCase("1 2 3 4\r\n5 6 7 8\r\n9 10 11 12", "SOL=(-2; 3; 0) + q1 * (1; -2; 1)")]
    public void HandlesBoundaryCases(string input, string expected)
    {
        Assert.That(new LinearSystem().Solve(input), Is.EqualTo(expected));
    }

    [TestCase("1 100000000000000000000\n1 100000000000000000001", "SOL=NONE")]
    [TestCase("100000000000000000000 1 1\n100000000000000000001 1 2", "SOL=(1; -99999999999999999999)")]
    [TestCase("1/100000000000000000000 1/3", "SOL=(100000000000000000000/3)")]
    public void PreservesExactValuesBeyondLongRange(string input, string expected)
    {
        Assert.That(new LinearSystem().Solve(input), Is.EqualTo(expected));
    }
}
