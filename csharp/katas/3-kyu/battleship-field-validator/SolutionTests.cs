using NUnit.Framework;

namespace Solution;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSample()
    {
        Assert.That(BattleshipField.ValidateBattlefield(CreateSample()), Is.True);
    }

    [Test]
    public void AcceptsShipsAlongAllFourEdges()
    {
        var field = new int[,]
        {
            { 1, 0, 0, 1, 1, 1, 0, 0, 0, 1 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 1, 0, 0, 1, 0, 0, 0, 1, 1 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 0, 0, 0, 0, 0, 1, 1, 1, 1 }
        };

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.True);
    }

    [TestCase(6)]
    [TestCase(8)]
    public void RejectsSubmarinesTouchingDiagonally(int column)
    {
        var field = CreateSample();
        field[7, 3] = 0;
        field[9, column] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsSubmarinesTouchingByAnEdge()
    {
        var field = CreateSample();
        field[7, 3] = 0;
        field[8, 6] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsBentCruiser()
    {
        var field = CreateSample();
        field[5, 6] = 0;
        field[4, 4] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsFiveDeckShip()
    {
        var field = CreateSample();
        field[7, 3] = 0;
        field[4, 0] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsWrongFleetWithTenShipsAndTwentyDecks()
    {
        var field = CreateSample();
        field[3, 0] = 0;
        field[0, 7] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsMissingSubmarine()
    {
        var field = CreateSample();
        field[7, 3] = 0;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsExtraSubmarine()
    {
        var field = CreateSample();
        field[9, 9] = 1;

        Assert.That(BattleshipField.ValidateBattlefield(field), Is.False);
    }

    [Test]
    public void RejectsEmptyField()
    {
        Assert.That(BattleshipField.ValidateBattlefield(new int[10, 10]), Is.False);
    }

    private static int[,] CreateSample()
    {
        return new int[,]
        {
            { 1, 0, 0, 0, 0, 1, 1, 0, 0, 0 },
            { 1, 0, 1, 0, 0, 0, 0, 0, 1, 0 },
            { 1, 0, 1, 0, 1, 1, 1, 0, 1, 0 },
            { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
            { 0, 0, 0, 0, 1, 1, 1, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
            { 0, 0, 0, 1, 0, 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 1, 0, 0 },
            { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }
        };
    }
}
