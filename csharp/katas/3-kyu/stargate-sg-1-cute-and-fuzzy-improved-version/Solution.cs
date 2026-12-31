using System;
using System.Collections.Generic;

public class SG1
{
    public static string WireDHD(string existingWires)
    {
        var start = existingWires.IndexOf('S');
        var goal = existingWires.IndexOf('G');
        var moves = GetMoves(existingWires);
        var previous = new int[existingWires.Length];
        var distances = new double[existingWires.Length];
        Array.Fill(distances, double.PositiveInfinity);
        distances[start] = 0;

        var queue = new PriorityQueue<int, double>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out var current, out var distance) && current != goal)
        {
            VisitNeighbors(current, distance);
        }

        if (double.IsPositiveInfinity(distances[goal]))
        {
            return "Oh for crying out loud...";
        }

        return MarkPath(existingWires, previous, goal);

        void VisitNeighbors(int from, double distance)
        {
            if (distance > distances[from])
            {
                return;
            }

            foreach (var (offset, cost) in moves)
            {
                TryUpdate(from, from + offset, distance + cost);
            }
        }

        void TryUpdate(int from, int to, double distance)
        {
            if (!CanEnter(existingWires, to) || distance >= distances[to])
            {
                return;
            }

            distances[to] = distance;
            previous[to] = from;
            queue.Enqueue(to, distance);
        }
    }

    private static bool CanEnter(string map, int cell)
    {
        return cell >= 0 && cell < map.Length && map[cell] is '.' or 'G';
    }

    private static (int Offset, double Cost)[] GetMoves(string map)
    {
        var stride = map.IndexOf('\n') + 1;
        if (stride == 0)
        {
            return [(-1, 1), (1, 1)];
        }

        var diagonal = Math.Sqrt(2);

        return
        [
            (-1, 1), (1, 1), (-stride, 1), (stride, 1),
            (-stride - 1, diagonal), (-stride + 1, diagonal),
            (stride - 1, diagonal), (stride + 1, diagonal)
        ];
    }

    private static string MarkPath(string map, int[] previous, int goal)
    {
        var result = map.ToCharArray();
        for (var cell = previous[goal]; result[cell] != 'S'; cell = previous[cell])
        {
            result[cell] = 'P';
        }

        return new string(result);
    }
}
