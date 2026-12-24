using System;
using System.Linq;
using NUnit.Framework;

[TestFixture]
public class SolutionTests
{
    [TestCase("DEABC FGHIJ KLMNO PQRST UVWXY", "ABCDE FGHIJ KLMNO PQRST UVWXY")]
    [TestCase("ABHDE FGMIJ KLRNO PQWST UVCXY", "ABCDE FGHIJ KLMNO PQRST UVWXY")]
    [TestCase("AB CD", "BA CD")]
    [TestCase("ABC DEF", "BAC DEF")]
    [TestCase("ABC DEF GHI", "ABC DEF HIG")]
    [TestCase("ABC DEF GHI JKL", "LKJ IHG FED CAB")]
    public void ReachesTarget(string start, string goal)
    {
        VerifySolution(Parse(start), Parse(goal), true);
    }

    [Test]
    public void SolvedBoardNeedsNoMoves()
    {
        var board = Parse("ZYX WVA");

        Assert.That(Loopover.Solve(board, board), Is.Empty);
    }

    [Test]
    public void SingleSwapOnOddBoardIsImpossible()
    {
        VerifySolution(Parse("ABC DEF GHI"), Parse("ABC DEF GIH"), false);
    }

    [Test]
    public void HandlesBothParitiesForEverySize()
    {
        var sizes = from height in Enumerable.Range(2, 8)
                    from width in Enumerable.Range(2, 8)
                    select (height, width);
        var random = new Random(12345);

        foreach (var (height, width) in sizes)
        {
            VerifyShuffles(height, width, random);
        }
    }

    private static void VerifyShuffles(int height, int width, Random random)
    {
        var symbols = Enumerable.Range(0, width * height).Select(i => (char)('!' + i)).ToArray();
        random.Shuffle(symbols);
        var goal = symbols.Chunk(width).ToArray();
        var hasEvenSide = height % 2 == 0 || width % 2 == 0;

        for (var swaps = 1; swaps <= 2 * symbols.Length; swaps++)
        {
            var first = random.Next(symbols.Length);
            var second = (first + random.Next(1, symbols.Length)) % symbols.Length;
            (symbols[first], symbols[second]) = (symbols[second], symbols[first]);
            VerifySolution(symbols.Chunk(width).ToArray(), goal, hasEvenSide || swaps % 2 == 0);
        }
    }

    private static char[][] Parse(string rows)
    {
        return rows.Split(' ').Select(row => row.ToCharArray()).ToArray();
    }

    private static void VerifySolution(char[][] start, char[][] goal, bool solvable)
    {
        var board = start.Select(row => row.ToArray()).ToArray();
        var moves = Loopover.Solve(start, goal);
        Assert.That(start, Is.EqualTo(board));

        if (!solvable)
        {
            Assert.That(moves, Is.Null);

            return;
        }

        Assert.That(moves, Is.Not.Null);
        foreach (var move in moves!)
        {
            Apply(board, move);
        }

        Assert.That(board, Is.EqualTo(goal));
    }

    private static void Apply(char[][] board, string move)
    {
        Assert.That(move.Length, Is.EqualTo(2));
        var index = move[1] - '0';
        var line = move[0] switch
        {
            'L' or 'R' => Enumerable.Range(0, board[0].Length).Select(column => (index, column)),
            'U' or 'D' => Enumerable.Range(0, board.Length).Select(row => (row, index)),
            _ => throw new ArgumentException(move)
        };

        if (move[0] is 'L' or 'U')
        {
            line = line.Reverse();
        }

        var (lastRow, lastColumn) = line.Last();
        var previous = board[lastRow][lastColumn];
        foreach (var (row, column) in line)
        {
            (previous, board[row][column]) = (board[row][column], previous);
        }
    }
}
