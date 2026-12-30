using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSampleWithAllClues()
    {
        int[] clues =
        [
            3, 2, 2, 3, 2, 1,
            1, 2, 3, 3, 2, 2,
            5, 1, 2, 2, 4, 3,
            3, 2, 1, 2, 2, 4
        ];
        int[][] expected =
        [
            [2, 1, 4, 3, 5, 6],
            [1, 6, 3, 2, 4, 5],
            [4, 3, 6, 5, 1, 2],
            [6, 5, 2, 1, 3, 4],
            [5, 4, 1, 6, 2, 3],
            [3, 2, 5, 4, 6, 1]
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleFromDescription()
    {
        int[] clues =
        [
            0, 0, 0, 2, 2, 0,
            0, 0, 0, 6, 3, 0,
            0, 4, 0, 0, 0, 0,
            4, 4, 0, 3, 0, 0
        ];
        int[][] expected =
        [
            [5, 6, 1, 4, 3, 2],
            [4, 1, 3, 2, 6, 5],
            [2, 3, 6, 1, 5, 4],
            [6, 5, 4, 3, 2, 1],
            [1, 2, 5, 6, 4, 3],
            [3, 4, 2, 5, 1, 6]
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleWithOneRightClue()
    {
        int[] clues =
        [
            0, 3, 0, 5, 3, 4,
            0, 0, 0, 0, 0, 1,
            0, 3, 0, 3, 2, 3,
            3, 2, 0, 3, 1, 0
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(ThirdSampleSolution()));
    }

    [Test]
    public void FindsTheSameSolutionWhenCluesRequireBacktracking()
    {
        int[] clues =
        [
            0, 3, 0, 5, 0, 4,
            3, 3, 0, 3, 2, 1,
            1, 3, 2, 3, 2, 0,
            0, 2, 0, 3, 1, 2
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(ThirdSampleSolution()));
    }

    private static int[][] ThirdSampleSolution()
    {
        return
        [
            [5, 2, 6, 1, 4, 3],
            [6, 4, 3, 2, 5, 1],
            [3, 1, 5, 4, 6, 2],
            [2, 6, 1, 5, 3, 4],
            [4, 3, 2, 6, 1, 5],
            [1, 5, 4, 3, 2, 6]
        ];
    }

    [Test]
    public void SolvesWithOnlyRightAndBottomClues()
    {
        int[] clues =
        [
            0, 0, 0, 0, 0, 0,
            1, 2, 3, 4, 5, 6,
            6, 5, 4, 3, 2, 1,
            0, 0, 0, 0, 0, 0
        ];
        int[][] expected =
        [
            [5, 4, 3, 2, 1, 6],
            [4, 3, 2, 1, 6, 5],
            [3, 2, 1, 6, 5, 4],
            [2, 1, 6, 5, 4, 3],
            [1, 6, 5, 4, 3, 2],
            [6, 5, 4, 3, 2, 1]
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(expected));
    }
}
