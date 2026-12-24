using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

public static class Loopover
{
    [return: MaybeNull]
    public static List<string> Solve(char[][] mixedUpBoard, char[][] solvedBoard)
    {
        var board = mixedUpBoard.SelectMany(row => row).ToArray();
        var goal = solvedBoard.SelectMany(row => row).ToArray();
        var puzzle = new Puzzle(board, mixedUpBoard[0].Length, new List<string>());

        puzzle.PlaceTiles(goal);
        if (board[^1] == goal[^1])
        {
            return puzzle.Moves;
        }

        if (!puzzle.ShiftEvenLine())
        {
            return null;
        }

        puzzle.PlaceTiles(goal);

        return puzzle.Moves;
    }

    private sealed record Puzzle(char[] Tiles, int Width, List<string> Moves)
    {
        private int Height => Tiles.Length / Width;

        public void PlaceTiles(char[] goal)
        {
            for (var target = 0; target < Tiles.Length - 2; target++)
            {
                var source = Array.IndexOf(Tiles, goal[target], target);
                PlaceTile(source, target);
            }
        }

        private void PlaceTile(int source, int target)
        {
            if (source == target)
            {
                return;
            }

            var row = source / Width;
            var column = source % Width;
            var targetColumn = target % Width;

            if (column == targetColumn)
            {
                var neighbor = row * Width + (column + 1) % Width;
                Cycle(source, neighbor, target);
                return;
            }

            if (row != target / Width)
            {
                var corner = row * Width + targetColumn;
                Cycle(corner, target, source);
                return;
            }

            var vertical = (source + Width) % Tiles.Length;
            Cycle(source, vertical, target);

            if (row != Height - 1)
            {
                return;
            }

            RestoreTopTile(source, vertical);
        }

        private void RestoreTopTile(int source, int vertical)
        {
            var spare = Tiles.Length - 1;
            if (source == spare)
            {
                spare--;
            }

            Cycle(source, spare, vertical);
        }

        private void Cycle(int corner, int incoming, int outgoing)
        {
            var first = ShiftToCorner(incoming, corner);
            var second = ShiftToCorner(outgoing, corner);
            Moves.AddRange(first.Forward);
            Moves.AddRange(second.Forward);
            Moves.AddRange(first.Backward);
            Moves.AddRange(second.Backward);

            (Tiles[corner], Tiles[outgoing], Tiles[incoming]) =
                (Tiles[incoming], Tiles[corner], Tiles[outgoing]);
        }

        private Shift ShiftToCorner(int from, int corner)
        {
            if (from / Width == corner / Width)
            {
                return CreateShift($"R{corner / Width}", $"L{corner / Width}", Shortest(corner - from, Width));
            }

            var distance = (corner - from) / Width;

            return CreateShift($"D{corner % Width}", $"U{corner % Width}", Shortest(distance, Height));
        }

        private static int Shortest(int distance, int length)
        {
            if (Math.Abs(distance) <= length / 2)
            {
                return distance;
            }

            return distance - Math.Sign(distance) * length;
        }

        private static Shift CreateShift(string positive, string negative, int distance)
        {
            if (distance < 0)
            {
                (positive, negative) = (negative, positive);
            }

            var count = Math.Abs(distance);

            return new Shift(Enumerable.Repeat(positive, count), Enumerable.Repeat(negative, count));
        }

        public bool ShiftEvenLine()
        {
            if (Width % 2 == 0)
            {
                Moves.Add("L0");
                var first = Tiles[0];
                Array.Copy(Tiles, 1, Tiles, 0, Width - 1);
                Tiles[Width - 1] = first;

                return true;
            }

            if (Height % 2 != 0)
            {
                return false;
            }

            Moves.Add("U0");
            var top = Tiles[0];
            for (var index = Width; index < Tiles.Length; index += Width)
            {
                Tiles[index - Width] = Tiles[index];
            }

            Tiles[^Width] = top;

            return true;
        }
    }

    private sealed record Shift(IEnumerable<string> Forward, IEnumerable<string> Backward);
}
