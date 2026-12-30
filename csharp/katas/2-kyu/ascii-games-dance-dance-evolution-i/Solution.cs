using System;
using System.Collections.Generic;

public class Kata
{
    private readonly record struct Move(int Target, char Arrow);

    public static string Dance(string danceMap)
    {
        var rows = danceMap.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var cells = string.Concat(rows);
        var moves = new List<Move>[cells.Length];

        for (var cell = 0; cell < cells.Length; cell++)
        {
            moves[cell] = FindMoves(rows, cell);
        }

        return LongestCycle(moves, cells.IndexOf('S'));
    }

    private static List<Move> FindMoves(string[] rows, int cell)
    {
        var width = rows[0].Length;
        var row = cell / width;
        var column = cell % width;
        var moves = new List<Move>();

        foreach (var arrow in "↖↑↗←→↙↓↘")
        {
            TryAddMove(arrow);
        }

        return moves;

        void TryAddMove(char arrow)
        {
            var step = Direction(arrow);
            var nextRow = row + step.Row;
            var nextColumn = column + step.Column;
            if (nextRow < 0 || nextRow >= rows.Length || nextColumn < 0 || nextColumn >= width)
            {
                return;
            }

            if (Allows(rows[row][column], step) && Allows(rows[nextRow][nextColumn], step))
            {
                moves.Add(new Move(nextRow * width + nextColumn, arrow));
            }
        }
    }

    private static (int Row, int Column) Direction(char arrow)
    {
        const string neighborhood = "↖↑↗" +
                                    "←S→" +
                                    "↙↓↘";
        var index = neighborhood.IndexOf(arrow);

        return (index / 3 - 1, index % 3 - 1);
    }

    private static bool Allows(char tile, (int Row, int Column) step)
    {
        var direction = Direction(tile);

        return direction.Row * step.Row + direction.Column * step.Column >= 0;
    }

    private static string LongestCycle(List<Move>[] moves, int start)
    {
        var best = string.Empty;
        var path = new char[moves.Length];
        var visited = new bool[moves.Length];
        var stack = new Stack<(int Cell, int NextMove)>();
        stack.Push((start, 0));

        while (best.Length < path.Length && stack.TryPop(out var frame))
        {
            Explore(frame.Cell, frame.NextMove);
        }

        return best;

        void Explore(int cell, int nextMove)
        {
            if (nextMove == moves[cell].Count)
            {
                visited[cell] = false;

                return;
            }

            stack.Push((cell, nextMove + 1));
            var move = moves[cell][nextMove];
            if (visited[move.Target])
            {
                return;
            }

            path[stack.Count - 1] = move.Arrow;
            if (move.Target != start)
            {
                visited[move.Target] = true;
                stack.Push((move.Target, 0));

                return;
            }

            if (stack.Count > best.Length)
            {
                best = new string(path, 0, stack.Count);
            }
        }
    }
}
