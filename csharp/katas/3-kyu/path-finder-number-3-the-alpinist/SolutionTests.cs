using NUnit.Framework;

public class SolutionTests
{
    [TestCase("000\n000\n000", 0)]
    [TestCase("010\n010\n010", 2)]
    [TestCase("010\n101\n010", 4)]
    [TestCase("0707\n7070\n0707\n7070", 42)]
    [TestCase("700000\n077770\n077770\n077770\n077770\n000007", 14)]
    [TestCase("777000\n007000\n007000\n007000\n007000\n007777", 0)]
    [TestCase("000000\n000000\n000000\n000010\n000109\n001010", 4)]
    public void MatchesCodewarsSample(string maze, int expected)
    {
        Assert.That(Finder.PathFinder(maze), Is.EqualTo(expected));
    }

    [Test]
    public void StartsAtTheTargetOnASingleCell()
    {
        Assert.That(Finder.PathFinder("9"), Is.Zero);
    }

    [Test]
    public void CannotCrossDiagonally()
    {
        Assert.That(Finder.PathFinder("09\n90"), Is.EqualTo(18));
    }

    [Test]
    public void ImprovesAnEarlierRouteToTheTarget()
    {
        Assert.That(Finder.PathFinder("54\n79"), Is.EqualTo(4));
    }

    [TestCase("00000\n99990\n00000\n09999\n00000")]
    [TestCase("09000\n09090\n09090\n09090\n00090")]
    public void CanMoveLeftOrUpToAvoidClimbing(string maze)
    {
        Assert.That(Finder.PathFinder(maze), Is.Zero);
    }
}
