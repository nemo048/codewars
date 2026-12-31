using System.Collections.Generic;
using System.Linq;

public class Dinglemouse
{
    public static bool Line(char[][] grid)
    {
        var positions =
            from row in Enumerable.Range(0, grid.Length)
            from column in Enumerable.Range(0, grid[row].Length)
            where grid[row][column] != ' '
            select new Position(row, column);

        var cells = positions.ToDictionary(p => p, p => grid[p.Row][p.Column]);
        var ends = cells.Keys.Where(p => cells[p] == 'X').ToArray();

        return Trace(cells, ends[0], ends[1]) || Trace(cells, ends[1], ends[0]);
    }

    private static bool Trace(Dictionary<Position, char> cells, Position start, Position end)
    {
        var remaining = new Dictionary<Position, char>(cells);
        var previous = start;
        var current = start;

        while (current != end && NextSteps(remaining, current, previous) is [var next])
        {
            remaining.Remove(current);
            (previous, current) = (current, next);
        }

        return current == end && remaining.Count == 1;
    }

    private static Position[] NextSteps(Dictionary<Position, char> remaining, Position current, Position previous)
    {
        return current.Exits(remaining[current], previous)
            .Where(next => next.Accepts(remaining.GetValueOrDefault(next), current))
            .ToArray();
    }

    private readonly record struct Position(int Row, int Column)
    {
        public IEnumerable<Position> Exits(char symbol, Position previous)
        {
            var turnHorizontal = symbol == '+' && previous.Column == Column;
            var turnVertical = symbol == '+' && previous.Row == Row;

            if (symbol is 'X' or '-' || turnHorizontal)
            {
                yield return new Position(Row, Column - 1);
                yield return new Position(Row, Column + 1);
            }

            if (symbol is 'X' or '|' || turnVertical)
            {
                yield return new Position(Row - 1, Column);
                yield return new Position(Row + 1, Column);
            }
        }

        public bool Accepts(char symbol, Position from)
        {
            return symbol switch
            {
                '-' => from.Row == Row,
                '|' => from.Column == Column,
                '+' or 'X' => true,
                _ => false
            };
        }
    }
}
