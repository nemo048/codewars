using System.Collections.Generic;
using System.Linq;

public static class Kata
{
    public static int CountPatternsFrom(char firstDot, int length)
    {
        if (length is < 1 or > 9 || firstDot is < 'A' or > 'I')
        {
            return 0;
        }

        var start = firstDot - 'A';
        var counts = new Dictionary<State, int> { [new State(start, 1 << start)] = 1 };
        for (var size = 1; size < length; size++)
        {
            counts = ExtendPatterns(counts);
        }

        return counts.Values.Sum();
    }

    private static Dictionary<State, int> ExtendPatterns(Dictionary<State, int> counts)
    {
        var next = new Dictionary<State, int>();
        foreach (var (state, count) in counts)
        {
            state.AddMoves(next, count);
        }

        return next;
    }

    private readonly record struct State(int Last, int Visited)
    {
        public void AddMoves(Dictionary<State, int> next, int count)
        {
            foreach (var dot in Enumerable.Range(0, 9).Where(CanMoveTo))
            {
                var destination = new State(dot, Visited | (1 << dot));
                next[destination] = next.GetValueOrDefault(destination) + count;
            }
        }

        private bool CanMoveTo(int dot)
        {
            if (HasVisited(dot))
            {
                return false;
            }

            var rowSum = Last / 3 + dot / 3;
            var columnSum = Last % 3 + dot % 3;
            var hasMidpoint = rowSum % 2 == 0 && columnSum % 2 == 0;

            return !hasMidpoint || HasVisited((Last + dot) / 2);
        }

        private bool HasVisited(int dot)
        {
            return (Visited & (1 << dot)) != 0;
        }
    }
}
