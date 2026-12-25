using System;
using System.Collections.Generic;

public class Dinglemouse
{
    public static int TrainCrash(string track, string aTrain, int aTrainPos, string bTrain, int bTrainPos, int limit)
    {
        var route = new TrackMap(track.Split('\n', StringSplitOptions.RemoveEmptyEntries)).TraceLoop();
        var first = new Train(aTrain, aTrainPos, route);
        var second = new Train(bTrain, bTrainPos, route);
        var occupied = new HashSet<Cell>();
        first.Place(occupied);
        second.Place(occupied);

        var totalLength = aTrain.Length + bTrain.Length;
        var time = 0;
        while (time < limit && occupied.Count == totalLength)
        {
            first.ReleaseTail(occupied);
            second.ReleaseTail(occupied);
            first.Advance(occupied);
            second.Advance(occupied);
            time++;
        }

        if (occupied.Count < totalLength)
        {
            return time;
        }

        return -1;
    }

    private sealed class Train(string cars, int start, List<Cell> route)
    {
        private int Position { get; set; } = start;
        private int Direction { get; } = GetDirection(cars);
        private int Wait { get; set; }
        private Cell Engine => route[Position];

        public void Place(HashSet<Cell> occupied)
        {
            for (var offset = 0; offset < cars.Length; offset++)
            {
                occupied.Add(CarAt(offset));
            }
        }

        public void ReleaseTail(HashSet<Cell> occupied)
        {
            if (Wait == 0)
            {
                occupied.Remove(CarAt(cars.Length - 1));
            }
        }

        public void Advance(HashSet<Cell> occupied)
        {
            if (Wait > 0)
            {
                Wait--;

                return;
            }

            Position = (Position + Direction + route.Count) % route.Count;
            occupied.Add(Engine);
            if (Engine.IsStation && cars[0] is not ('x' or 'X'))
            {
                Wait = cars.Length - 1;
            }
        }

        private Cell CarAt(int offset)
        {
            var index = Position - Direction * (offset % route.Count);

            return route[(index + route.Count) % route.Count];
        }

        private static int GetDirection(string cars)
        {
            if (char.IsUpper(cars[0]))
            {
                return -1;
            }

            return 1;
        }
    }

    private readonly record struct Point(int X, int Y)
    {
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    }

    private readonly record struct Cell(Point Location, bool IsStation);

    private sealed class TrackMap(string[] rows)
    {
        public List<Cell> TraceLoop()
        {
            var route = new List<Cell>();
            var start = new Point(rows[0].IndexOf('/'), 0);
            var position = start;
            var direction = new Point(1, 0);
            do
            {
                route.Add(new Cell(position, At(position) == 'S'));
                position += direction;
                direction = NextDirection(position, direction);
            } while (position != start);

            return route;
        }

        private Point NextDirection(Point position, Point incoming)
        {
            var piece = At(position);
            if (piece is not ('/' or '\\'))
            {
                return incoming;
            }

            var diagonal = GetDiagonal(piece, incoming);
            var next = At(position + diagonal);
            if (next == piece || next is 'X' or 'S')
            {
                return diagonal;
            }

            var horizontal = new Point(diagonal.X, 0);
            if (At(position + horizontal) is '-' or '+' or 'S')
            {
                return horizontal;
            }

            return new Point(0, diagonal.Y);
        }

        private static Point GetDiagonal(char piece, Point incoming)
        {
            var slope = piece switch { '/' => -1, _ => 1 };
            if (incoming.X == 0)
            {
                return new Point(slope * incoming.Y, incoming.Y);
            }

            return new Point(incoming.X, slope * incoming.X);
        }

        private char At(Point point)
        {
            if (point.Y < 0 || point.Y >= rows.Length)
            {
                return ' ';
            }

            var row = rows[point.Y];
            if (point.X < 0 || point.X >= row.Length)
            {
                return ' ';
            }

            return row[point.X];
        }
    }
}
