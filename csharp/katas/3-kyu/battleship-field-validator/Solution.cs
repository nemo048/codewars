using System.Linq;

namespace Solution;

public class BattleshipField
{
    public static bool ValidateBattlefield(int[,] field)
    {
        const int size = 10;
        var occupiedCells =
            from row in Enumerable.Range(0, size)
            from column in Enumerable.Range(0, size)
            where field[row, column] == 1
            select (row, column);

        if (occupiedCells.Any(cell => HasDiagonalNeighbor(cell.row, cell.column)))
        {
            return false;
        }

        var shipLengths =
            from cell in occupiedCells
            where !IsOccupied(cell.row - 1, cell.column) && !IsOccupied(cell.row, cell.column - 1)
            select GetShipLength(cell.row, cell.column);

        return shipLengths.Order().SequenceEqual(new[] { 1, 1, 1, 1, 2, 2, 2, 3, 3, 4 });

        bool IsOccupied(int row, int column)
        {
            return row is >= 0 and < size && column is >= 0 and < size && field[row, column] == 1;
        }

        bool HasDiagonalNeighbor(int row, int column)
        {
            return IsOccupied(row + 1, column - 1) || IsOccupied(row + 1, column + 1);
        }

        int GetShipLength(int row, int column)
        {
            var length = 1;
            for (var next = row + 1; IsOccupied(next, column); next++)
            {
                length++;
            }

            for (var next = column + 1; IsOccupied(row, next); next++)
            {
                length++;
            }

            return length;
        }
    }
}
