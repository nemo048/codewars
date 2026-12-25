using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSample()
    {
        const string track = """
                                            /------------\
            /-------------\                /             |
            |             |               /              S
            |             |              /               |
            |        /----+--------------+------\        |
            \       /     |              |      |        |
             \      |     \              |      |        |
             |      |      \-------------+------+--------+---\
             |      |                    |      |        |   |
             \------+------S-------------+------/        /   |
                    |                    |              /    |
                    \--------------------+-------------/     |
                                         |                   |
            /-------------\              |                   |
            |             |              |             /-----+----\
            |             |              |             |     |     \
            \-------------+--------------+-----S-------+-----/      \
                          |              |             |             \
                          |              |             |             |
                          |              \-------------+-------------/
                          |                            |
                          \----------------------------/
            """;

        Assert.That(Dinglemouse.TrainCrash(track, "Aaaa", 147, "Bbbbbbbbbbb", 288, 1000), Is.EqualTo(516));
    }

    [TestCase(6, 2, -1)]
    [TestCase(6, 3, 3)]
    [TestCase(5, 3, 3)]
    [TestCase(11, 0, 0)]
    [TestCase(10, 0, 0)]
    [TestCase(6, 0, -1)]
    public void ChecksBothTrainsFromTimeZeroThroughLimit(int secondPosition, int limit, int expected)
    {
        const string track = "/---\\\n|   |\n\\---/\n";

        Assert.That(Dinglemouse.TrainCrash(track, "aA", 0, "Bb", secondPosition, limit), Is.EqualTo(expected));
    }

    [Test]
    public void EntersCellVacatedByOtherTrainOnSameTick()
    {
        const string track = "/---\\\n|   |\n\\---/";

        Assert.That(Dinglemouse.TrainCrash(track, "aA", 0, "bB", 2, 100), Is.EqualTo(-1));
    }

    [TestCase("aaA", 2, 3)]
    [TestCase("xxX", 2, -1)]
    [TestCase("aaA", 3, -1)]
    [TestCase("aA", 2, -1)]
    public void WaitsOneTickPerCarriageOnlyOnArrival(string train, int position, int expected)
    {
        const string track = "/--S--\\\n|     |\n\\-----/";

        Assert.That(Dinglemouse.TrainCrash(track, train, position, "xX", 14, 10), Is.EqualTo(expected));
    }

    [TestCase(8, 3)]
    [TestCase(9, -1)]
    public void CounterclockwiseTrainLeavesAfterTwoTicks(int expressPosition, int expected)
    {
        const string track = "/--S--\\\n|     |\n\\-----/";

        Assert.That(Dinglemouse.TrainCrash(track, "Aaa", 4, "Xx", expressPosition, 10), Is.EqualTo(expected));
    }

    [TestCase('+')]
    [TestCase('S')]
    public void CollidesOnPerpendicularTracks(char crossing)
    {
        var track = $"""
            /--\
            |  |
            \--{crossing}--\
               |  |
               \--/
            """;

        Assert.That(Dinglemouse.TrainCrash(track, "aA", 4, "bB", 14, 1), Is.EqualTo(1));
    }

    [TestCase('X', 18, 1)]
    [TestCase('S', 18, 1)]
    [TestCase('X', 16, -1)]
    [TestCase('S', 16, 3)]
    public void ChecksDiagonalCrossingWhileTrainPasses(char crossing, int expressPosition, int expected)
    {
        var track = $"""
            /--\   /--\
            |   \ /   |
            |    {crossing}    |
            |   / \   |
            \--/   \--/
            """;

        Assert.That(Dinglemouse.TrainCrash(track, "aA", 4, "xX", expressPosition, 3), Is.EqualTo(expected));
    }

    [TestCase("aaaaaaaaaaA", 14, 1)]
    [TestCase("aaaaaaaaaaA", 15, 0)]
    [TestCase("aaaaaaaaaA", 14, -1)]
    public void DetectsCollisionWithOwnTail(string train, int position, int expected)
    {
        const string track = """
            /--\
            |  |
            \--+--\
               |  |
               \--/
            """;

        Assert.That(Dinglemouse.TrainCrash(track, train, position, "bB", 1, 1), Is.EqualTo(expected));
    }
}
