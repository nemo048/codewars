using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public class Skyscrapers
{
    private const int Size = 6;
    private const ulong AllHeights = (1UL << Size) - 1;

    private static Permutation[] Permutations { get; } = CreatePermutations();

    public static int[][] SolvePuzzle(int[] clues)
    {
        var pending = new Stack<Line[]>();
        var lines = CreateLines(clues);

        while (!ReduceToSolution(lines))
        {
            PushAlternatives(lines, pending);
            lines = pending.Pop();
        }

        return lines.Take(Size).Select(row => row.Decode()).ToArray();
    }

    private static Line[] CreateLines(int[] clues)
    {
        var lines = new Line[2 * Size];
        for (var i = 0; i < Size; i++)
        {
            var left = clues[^(i + 1)];
            var right = clues[Size + i];
            var top = clues[i];
            var bottom = clues[3 * Size - 1 - i];
            lines[i] = Line.FromClues(left, right);
            lines[Size + i] = Line.FromClues(top, bottom);
        }

        return lines;
    }

    private static bool ReduceToSolution(Line[] lines)
    {
        var rows = lines.AsSpan(0, Size);
        var columns = lines.AsSpan(Size);
        var changed = true;
        while (changed && lines.All(line => line.Possible != 0))
        {
            changed = ReduceLines(rows, columns);
            changed |= ReduceLines(columns, rows);
        }

        return lines.All(line => line.Candidates.Length == 1);
    }

    private static bool ReduceLines(Span<Line> lines, ReadOnlySpan<Line> crossingLines)
    {
        var changed = false;
        for (var i = 0; i < Size; i++)
        {
            var allowed = GetAllowedHeights(crossingLines, i);
            var reduced = lines[i].Restrict(allowed);
            changed |= reduced.Possible != lines[i].Possible;
            lines[i] = reduced;
        }

        return changed;
    }

    private static ulong GetAllowedHeights(ReadOnlySpan<Line> crossingLines, int position)
    {
        var allowed = 0UL;
        for (var i = 0; i < Size; i++)
        {
            allowed |= crossingLines[i].HeightsAt(position) << (Size * i);
        }

        return allowed;
    }

    private static void PushAlternatives(Line[] lines, Stack<Line[]> pending)
    {
        if (lines.Any(line => line.Candidates.Length == 0))
        {
            return;
        }

        var index = Enumerable.Range(0, lines.Length)
            .Where(i => lines[i].Candidates.Length > 1)
            .MinBy(i => lines[i].Candidates.Length);

        foreach (var candidate in lines[index].Candidates)
        {
            var branch = (Line[])lines.Clone();
            branch[index] = new Line([candidate], candidate);
            pending.Push(branch);
        }
    }

    private sealed record Line(ulong[] Candidates, ulong Possible)
    {
        public static Line FromClues(int front, int back)
        {
            var candidates = Permutations
                .Where(p => front == 0 || p.Front == front)
                .Where(p => back == 0 || p.Back == back)
                .Select(p => p.Mask)
                .ToArray();

            return FromCandidates(candidates);
        }

        public Line Restrict(ulong allowed)
        {
            if ((Possible & allowed) == Possible)
            {
                return this;
            }

            var remaining = Array.FindAll(Candidates, mask => (mask & allowed) == mask);

            return FromCandidates(remaining);
        }

        private static Line FromCandidates(ulong[] candidates)
        {
            var possible = 0UL;
            foreach (var candidate in candidates)
            {
                possible |= candidate;
            }

            return new Line(candidates, possible);
        }

        public ulong HeightsAt(int position)
        {
            return (Possible >> (Size * position)) & AllHeights;
        }

        public int[] Decode()
        {
            return Enumerable.Range(0, Size)
                .Select(i => BitOperations.TrailingZeroCount(HeightsAt(i)) + 1)
                .ToArray();
        }
    }

    private sealed record Permutation(ulong Mask, int Front, int Back);

    private static Permutation[] CreatePermutations()
    {
        int[][] permutations = [[]];
        for (var height = 1; height <= Size; height++)
        {
            permutations = permutations.SelectMany(row => InsertHeight(row, height)).ToArray();
        }

        return permutations
            .Select(row => new Permutation(Encode(row), CountVisible(row), CountVisible(row.Reverse())))
            .ToArray();
    }

    private static IEnumerable<int[]> InsertHeight(int[] row, int height)
    {
        for (var i = 0; i <= row.Length; i++)
        {
            yield return [.. row[..i], height, .. row[i..]];
        }
    }

    private static ulong Encode(int[] row)
    {
        var mask = 0UL;
        for (var i = 0; i < Size; i++)
        {
            mask |= 1UL << (Size * i + row[i] - 1);
        }

        return mask;
    }

    private static int CountVisible(IEnumerable<int> heights)
    {
        var tallest = 0;
        var count = 0;
        foreach (var height in heights)
        {
            count += Convert.ToInt32(height > tallest);
            tallest = Math.Max(tallest, height);
        }

        return count;
    }
}
