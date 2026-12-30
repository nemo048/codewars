using System;
using System.Collections.Generic;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("↑↑↘\n↓S↑\n↖↓↓", 4)]
    [TestCase("↓↑↘→\n←↑S↗\n↖↓↓↙\n←↓→↘", 10)]
    [TestCase("↖→↓←↗\n↑←↓→↓\n↑→S←↓\n↑←↓→↓\n↙→↑←↘", 19)]
    public void MatchesCodewarsSample(string map, int expectedLength)
    {
        AssertLongestCycle(map, expectedLength);
    }

    [TestCase("↘→↓←↙\n↑←↓→↓\n↑→S←↓\n↑←↓→↓\n↗→↑←↖", 19)]
    [TestCase("S↓\n↑←", 4)]
    [TestCase("S→↓\r\n↑←↓", 6)]
    [TestCase("↑S↑", 2)]
    public void ReturnsOneLongestCycle(string map, int expectedLength)
    {
        AssertLongestCycle(map, expectedLength);
    }

    [TestCase("S")]
    [TestCase("↘↓↙\n→S←\n↗↑↖")]
    [TestCase("↖↑↗\n←S→\n↙↓↘")]
    public void ReturnsEmptyWhenNoCycleExists(string map)
    {
        Assert.That(Kata.Dance(map), Is.Empty);
    }

    private static void AssertLongestCycle(string map, int expectedLength)
    {
        var route = Kata.Dance(map);
        Assert.That(route, Has.Length.EqualTo(expectedLength));

        var rows = map.Replace("\r", "").Split('\n');
        var startRow = Array.FindIndex(rows, row => row.Contains('S'));
        var start = (Row: startRow, Column: rows[startRow].IndexOf('S'));
        var position = start;
        var visited = new HashSet<(int, int)>();

        foreach (var step in route)
        {
            Assert.That(visited.Add(position), Is.True, $"Repeated cell {position}");
            AssertAllowed(rows[position.Row][position.Column], step);
            position = Advance(position, step);
            Assert.That(position.Row, Is.InRange(0, rows.Length - 1));
            Assert.That(position.Column, Is.InRange(0, rows[0].Length - 1));
            AssertAllowed(rows[position.Row][position.Column], step);
        }

        Assert.That(position, Is.EqualTo(start));
    }

    private static void AssertAllowed(char tile, char step)
    {
        const string compass = "↑↗→↘↓↙←↖";
        Assert.That(compass, Does.Contain(step.ToString()));
        if (tile == 'S')
        {
            return;
        }

        var difference = Math.Abs(compass.IndexOf(tile) - compass.IndexOf(step));
        Assert.That(Math.Min(difference, 8 - difference), Is.AtMost(2), $"{tile} forbids {step}");
    }

    private static (int Row, int Column) Advance((int Row, int Column) position, char step)
    {
        var (row, column) = position;

        return step switch
        {
            '↑' => (row - 1, column),
            '↗' => (row - 1, column + 1),
            '→' => (row, column + 1),
            '↘' => (row + 1, column + 1),
            '↓' => (row + 1, column),
            '↙' => (row + 1, column - 1),
            '←' => (row, column - 1),
            '↖' => (row - 1, column - 1),
            _ => throw new ArgumentOutOfRangeException(nameof(step))
        };
    }
}
