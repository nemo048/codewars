using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSampleMedium()
    {
        int[] clues =
        [
            7, 0, 0, 0, 2, 2, 3,
            0, 0, 3, 0, 0, 0, 0,
            3, 0, 3, 0, 0, 5, 0,
            0, 0, 0, 0, 5, 0, 4
        ];
        int[][] expected =
        [
            [1, 5, 6, 7, 4, 3, 2],
            [2, 7, 4, 5, 3, 1, 6],
            [3, 4, 5, 6, 7, 2, 1],
            [4, 6, 3, 1, 2, 7, 5],
            [5, 3, 1, 2, 6, 4, 7],
            [6, 2, 7, 3, 1, 5, 4],
            [7, 1, 2, 4, 5, 6, 3]
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleVeryHard()
    {
        int[] clues =
        [
            0, 2, 3, 0, 2, 0, 0,
            5, 0, 4, 5, 0, 4, 0,
            0, 4, 2, 0, 0, 0, 6,
            5, 2, 2, 2, 2, 4, 1
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(VeryHardSolution()));
    }

    [Test]
    public void FindsTheSameSolutionWhenCluesRequireBacktracking()
    {
        int[] clues =
        [
            0, 0, 3, 0, 2, 0, 0,
            5, 0, 4, 5, 3, 4, 0,
            0, 0, 0, 3, 0, 0, 6,
            0, 0, 0, 2, 0, 4, 0
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(VeryHardSolution()));
    }

    private static int[][] VeryHardSolution()
    {
        return
        [
            [7, 6, 2, 1, 5, 4, 3],
            [1, 3, 5, 4, 2, 7, 6],
            [6, 5, 4, 7, 3, 2, 1],
            [5, 1, 7, 6, 4, 3, 2],
            [4, 2, 1, 3, 7, 6, 5],
            [3, 7, 6, 2, 1, 5, 4],
            [2, 4, 3, 5, 6, 1, 7]
        ];
    }

    [Test]
    public void SolvesWithOnlyRightAndBottomClues()
    {
        int[] clues =
        [
            0, 0, 0, 0, 0, 0, 0,
            1, 2, 3, 4, 5, 6, 7,
            7, 6, 5, 4, 3, 2, 1,
            0, 0, 0, 0, 0, 0, 0
        ];
        int[][] expected =
        [
            [6, 5, 4, 3, 2, 1, 7],
            [5, 4, 3, 2, 1, 7, 6],
            [4, 3, 2, 1, 7, 6, 5],
            [3, 2, 1, 7, 6, 5, 4],
            [2, 1, 7, 6, 5, 4, 3],
            [1, 7, 6, 5, 4, 3, 2],
            [7, 6, 5, 4, 3, 2, 1]
        ];

        Assert.That(Skyscrapers.SolvePuzzle(clues), Is.EqualTo(expected));
    }
}
