using System.Collections.Generic;
using System.Linq;

public static class Kata
{
    public static (string type, string[] ranks) Hand(string[] holeCards, string[] communityCards)
    {
        var cards = holeCards.Concat(communityCards).ToArray();
        var flush = cards.GroupBy(card => card[^1]).FirstOrDefault(suit => suit.Count() >= 5);
        var candidates = flush?.ToArray() ?? cards;
        var counts = candidates.GroupBy(card => card[..^1])
            .ToDictionary(group => group.Key, group => group.Count());

        var rankOrder = new[] { "A", "K", "Q", "J", "10", "9", "8", "7", "6", "5", "4", "3", "2" };
        var straight = Enumerable.Range(0, rankOrder.Length - 4)
            .Select(start => rankOrder[start..(start + 5)])
            .FirstOrDefault(run => run.All(counts.ContainsKey));

        if (straight != null && flush != null)
        {
            return ("straight-flush", straight);
        }

        if (straight != null)
        {
            return ("straight", straight);
        }

        var ranks = rankOrder.Where(counts.ContainsKey).ToArray();
        if (flush != null)
        {
            return ("flush", ranks[..5]);
        }

        return EvaluateGroups(ranks, counts);
    }

    private static (string type, string[] ranks) EvaluateGroups(string[] ranks, Dictionary<string, int> counts)
    {
        var groups = ranks.OrderByDescending(rank => counts[rank]).ToArray();
        var first = groups[0];
        var second = groups[1];

        return (counts[first], counts[second]) switch
        {
            (4, _) => ("four-of-a-kind", [first, ranks.First(rank => rank != first)]),
            (3, >= 2) => ("full house", [first, second]),
            (3, _) => ("three-of-a-kind", groups[..3]),
            (2, 2) => ("two pair", [first, second, ranks.First(rank => rank != first && rank != second)]),
            (2, _) => ("pair", groups[..4]),
            _ => ("nothing", ranks[..5])
        };
    }
}
