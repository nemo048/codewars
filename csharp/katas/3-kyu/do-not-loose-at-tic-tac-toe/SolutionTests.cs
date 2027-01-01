using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSampleWithOneFreeCell()
    {
        int[][] board = [[0, 2, 1], [1, 2, 2], [2, 1, 1]];

        Assert.That(TTTSolver.TurnMethod(board, 1), Is.EqualTo(new[] { 0, 0 }));
    }

    [Test]
    public void WinsBeforeBlockingAndLeavesBoardUnchanged()
    {
        int[][] board = [[2, 1, 0], [2, 1, 0], [0, 0, 0]];
        var original = Copy(board);

        Assert.That(TTTSolver.TurnMethod(board, 2), Is.EqualTo(new[] { 2, 0 }));
        Assert.That(board, Is.EqualTo(original));
    }

    [Test]
    public void BlocksAnImmediateWin()
    {
        int[][] board = [[2, 2, 0], [0, 1, 0], [0, 0, 1]];

        Assert.That(TTTSolver.TurnMethod(board, 1), Is.EqualTo(new[] { 0, 2 }));
    }

    [Test]
    public void PreventsForkBetweenOppositeCorners()
    {
        int[][] board = [[1, 0, 0], [0, 2, 0], [0, 0, 1]];
        var move = TTTSolver.TurnMethod(board, 2);

        Assert.That(move.Count(coordinate => coordinate == 1), Is.EqualTo(1));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void DrawsAgainstItself(int turn)
    {
        int[][] board = [new int[3], new int[3], new int[3]];
        for (var i = 0; i < 9; i++)
        {
            var move = SolverMove(board, turn);
            board[move[0]][move[1]] = turn;
            Assert.That(HasWon(board, turn), Is.False);
            turn = 3 - turn;
        }
    }

    [TestCase(1, 1)]
    [TestCase(1, 2)]
    [TestCase(2, 1)]
    [TestCase(2, 2)]
    public void NeverLosesAgainstAnySequenceOfOpponentMoves(int player, int starter)
    {
        var games = new Stack<(int[][] Board, int Turn)>();
        games.Push(([new int[3], new int[3], new int[3]], starter));
        while (games.TryPop(out var game))
        {
            Assert.That(HasWon(game.Board, 3 - player), Is.False);
            AddContinuations(games, game, player);
        }
    }

    private static void AddContinuations(
        Stack<(int[][] Board, int Turn)> games, (int[][] Board, int Turn) game, int player)
    {
        var (board, turn) = game;
        if (HasWon(board, player))
        {
            return;
        }

        foreach (var move in Moves(board, turn, player))
        {
            var next = Copy(board);
            next[move[0]][move[1]] = turn;
            games.Push((next, 3 - turn));
        }
    }

    private static IEnumerable<int[]> Moves(int[][] board, int turn, int player)
    {
        var free = from x in Enumerable.Range(0, 3)
                   from y in Enumerable.Range(0, 3)
                   where board[x][y] == 0
                   select new[] { x, y };
        if (turn == player && free.Any())
        {
            return [SolverMove(board, player)];
        }

        return free;
    }

    private static int[] SolverMove(int[][] board, int player)
    {
        var move = TTTSolver.TurnMethod(board, player);
        Assert.That(move, Has.Length.EqualTo(2));
        Assert.That(move, Is.All.InRange(0, 2));
        Assert.That(board[move[0]][move[1]], Is.Zero);

        return move;
    }

    private static int[][] Copy(int[][] board)
    {
        return board.Select(column => column.ToArray()).ToArray();
    }

    private static bool HasWon(int[][] board, int player)
    {
        var indices = Enumerable.Range(0, 3);
        var column = board.Any(cells => cells.All(cell => cell == player));
        var row = indices.Any(y => board.All(cells => cells[y] == player));
        var diagonal = indices.All(i => board[i][i] == player);
        var reverseDiagonal = indices.All(i => board[i][2 - i] == player);

        return column || row || diagonal || reverseDiagonal;
    }
}
