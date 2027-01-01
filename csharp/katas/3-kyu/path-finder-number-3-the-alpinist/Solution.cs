using System;
using System.Collections.Generic;

public class Finder
{
    public static int PathFinder(string maze)
    {
        var heights = maze.Split('\n');
        var size = heights.Length;
        var target = (size - 1, size - 1);
        var best = new int?[size, size];
        var queue = new PriorityQueue<(int Row, int Column), int>();
        best[0, 0] = 0;
        queue.Enqueue((0, 0), 0);

        int cost;
        while (queue.TryDequeue(out var cell, out cost) && cell != target)
        {
            Explore(cell, cost);
        }

        return cost;

        void Explore((int Row, int Column) cell, int currentCost)
        {
            var (row, column) = cell;
            if (currentCost != best[row, column])
            {
                return;
            }

            var from = (heights[row][column], currentCost);
            TryMove(from, row - 1, column);
            TryMove(from, row + 1, column);
            TryMove(from, row, column - 1);
            TryMove(from, row, column + 1);
        }

        void TryMove((char Height, int Cost) from, int row, int column)
        {
            if (row < 0 || row >= size || column < 0 || column >= size)
            {
                return;
            }

            var nextCost = from.Cost + Math.Abs(from.Height - heights[row][column]);
            if (best[row, column] <= nextCost)
            {
                return;
            }

            best[row, column] = nextCost;
            queue.Enqueue((row, column), nextCost);
        }
    }
}
