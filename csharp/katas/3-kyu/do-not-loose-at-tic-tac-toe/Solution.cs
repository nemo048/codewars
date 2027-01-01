using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public class TTTSolver
{
    public static int[] TurnMethod(int[][] board, int player)
    {
        var start = new Position(Mask(board, player), Mask(board, 3 - player));
        var move = ChooseMove(start);
        var cell = BitOperations.TrailingZeroCount((uint)move);

        return [cell % 3, cell / 3];
    }

    private static int Mask(int[][] board, int player)
    {
        var cells = Enumerable.Range(0, 9).Where(cell => board[cell % 3][cell / 3] == player);

        return cells.Sum(cell => 1 << cell);
    }

    private static int ChooseMove(Position start)
    {
        const int topLeft = 1;
        const int center = 1 << 4;
        if (start.Current == 0 && (start.Free & center) != 0)
        {
            return center;
        }

        if (start.Current == 0)
        {
            return topLeft;
        }

        var win = start.WinningCells(start.Current);
        if (win != 0)
        {
            return FirstCell(win);
        }

        var moves = start.Candidates();
        if (BitOperations.IsPow2(moves))
        {
            return moves;
        }

        return Cells(moves).MinBy(move => Evaluate(start.Play(move)));
    }

    private static int FirstCell(int mask)
    {
        return mask & -mask;
    }

    private static IEnumerable<int> Cells(int mask)
    {
        while (mask != 0)
        {
            var cell = FirstCell(mask);
            yield return cell;
            mask ^= cell;
        }
    }

    private static int Evaluate(Position start)
    {
        var parents = new Stack<Search>();
        var search = start.BeginSearch();
        while (search.Remaining != 0 || parents.Count > 0)
        {
            search = search.Advance(parents);
        }

        return search.Score;
    }

    private readonly record struct Search(Position Board, int Remaining, int Score)
    {
        public Search Advance(Stack<Search> parents)
        {
            if (Remaining == 0)
            {
                return parents.Pop().WithReply(Score);
            }

            var move = FirstCell(Remaining);
            parents.Push(this with { Remaining = Remaining ^ move });

            return Board.Play(move).BeginSearch();
        }

        private Search WithReply(int opponentScore)
        {
            if (opponentScore == -1)
            {
                return new Search(Board, 0, 1);
            }

            return this with { Score = Math.Max(Score, -opponentScore) };
        }
    }

    private readonly record struct Position(int Current, int Opponent)
    {
        public int Free => 0b111_111_111 & ~(Current | Opponent);

        public Position Play(int move)
        {
            return new Position(Opponent, Current | move);
        }

        public Search BeginSearch()
        {
            if (WinningCells(Current) != 0)
            {
                return new Search(this, 0, 1);
            }

            if (Free == 0)
            {
                return new Search(this, 0, 0);
            }

            return new Search(this, Candidates(), -1);
        }

        public int Candidates()
        {
            var blocks = WinningCells(Opponent);
            if (blocks != 0)
            {
                return FirstCell(blocks);
            }

            return Free;
        }

        public int WinningCells(int marks)
        {
            ReadOnlySpan<int> lines =
            [
                0b000_000_111, 0b000_111_000, 0b111_000_000,
                0b001_001_001, 0b010_010_010, 0b100_100_100,
                0b100_010_001, 0b001_010_100
            ];
            var cells = 0;
            foreach (var line in lines)
            {
                cells |= SingleCell(line & ~marks);
            }

            return cells & Free;
        }

        private static int SingleCell(int cells)
        {
            if (BitOperations.IsPow2(cells))
            {
                return cells;
            }

            return 0;
        }
    }
}
