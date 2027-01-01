using NUnit.Framework;

namespace Solution;

public class SolutionTests
{
    [TestCase("K♠ A♦ J♣ Q♥ 9♥ 2♥ 3♦", "nothing", "A K Q J 9")]
    [TestCase("A♠ 2♦ 3♣ 4♥ 5♥ 7♥ 8♦", "nothing", "A 8 7 5 4")]
    [TestCase("K♠ Q♦ J♣ Q♥ 9♥ 2♥ 3♦", "pair", "Q K J 9")]
    [TestCase("K♠ J♦ J♣ K♥ 9♥ 2♥ 3♦", "two pair", "K J 9")]
    [TestCase("4♠ 9♦ J♣ Q♥ Q♠ 2♥ Q♦", "three-of-a-kind", "Q J 9")]
    [TestCase("Q♠ 2♦ J♣ 10♥ 9♥ K♥ 3♦", "straight", "K Q J 10 9")]
    [TestCase("A♠ K♦ J♥ 5♥ 10♥ Q♥ 3♥", "flush", "Q J 10 5 3")]
    [TestCase("A♠ A♦ K♣ K♥ A♥ Q♥ 3♦", "full house", "A K")]
    [TestCase("2♠ 3♦ 2♣ 2♥ 3♠ 3♥ 2♦", "four-of-a-kind", "2 3")]
    [TestCase("8♠ 6♠ 7♠ 5♠ 9♠ J♠ 10♠", "straight-flush", "J 10 9 8 7")]
    [TestCase("A♠ A♦ J♣ 5♥ 10♥ 2♥ 3♦", "pair", "A J 10 5")]
    public void MatchesCodewarsSample(string cards, string type, string ranks)
    {
        AssertHand(cards, type, ranks);
    }

    [TestCase("A♠ 10♦ K♥ Q♠ J♣ 9♥ K♣", "straight", "A K Q J 10")]
    [TestCase("2♠ 3♦ A♥ K♥ Q♥ J♥ 10♥", "straight-flush", "A K Q J 10")]
    [TestCase("A♣ 2♣ 3♣ 4♣ 5♣ 6♥ 7♠", "flush", "A 5 4 3 2")]
    [TestCase("A♥ 9♥ Q♥ J♥ 10♥ 8♥ 7♥", "straight-flush", "Q J 10 9 8")]
    [TestCase("6♣ 2♦ 5♣ 4♠ 4♦ 3♠ 6♥", "straight", "6 5 4 3 2")]
    [TestCase("3♣ A♣ 10♣ 8♣ 6♣ J♣ K♠", "flush", "A J 10 8 6")]
    public void SelectsBestStraightOrFlush(string cards, string type, string ranks)
    {
        AssertHand(cards, type, ranks);
    }

    [TestCase("K♦ 7♥ 7♣ K♠ 7♠ K♥ A♣", "full house", "K 7")]
    [TestCase("2♦ 2♥ 2♣ A♠ A♥ K♦ K♥", "full house", "2 A")]
    [TestCase("2♦ 2♥ 2♣ 2♠ 9♥ 9♦ K♥", "four-of-a-kind", "2 K")]
    [TestCase("4♦ 4♥ 9♣ 9♠ J♥ J♦ A♥", "two pair", "J 9 A")]
    [TestCase("4♦ 4♥ 9♣ 9♠ J♥ J♦ 2♥", "two pair", "J 9 4")]
    public void SelectsBestGroupsAndKicker(string cards, string type, string ranks)
    {
        AssertHand(cards, type, ranks);
    }

    private static void AssertHand(string cards, string type, string ranks)
    {
        var deal = cards.Split(' ');
        var actual = Kata.Hand(deal[..2], deal[2..]);

        Assert.That(actual.type, Is.EqualTo(type));
        Assert.That(actual.ranks, Is.EqualTo(ranks.Split(' ')));
    }
}
