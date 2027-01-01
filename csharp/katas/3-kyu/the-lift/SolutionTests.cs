using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSampleUp()
    {
        CheckRoute([[], [], [5, 5, 5], [], [], [], []], 5, [0, 2, 5, 0]);
    }

    [Test]
    public void MatchesCodewarsSampleDown()
    {
        CheckRoute([[], [], [1, 1], [], [], [], []], 5, [0, 2, 1, 0]);
    }

    [Test]
    public void MatchesCodewarsSampleUpAndUp()
    {
        CheckRoute([[], [3], [4], [], [5], [], []], 5, [0, 1, 2, 3, 4, 5, 0]);
    }

    [Test]
    public void MatchesCodewarsSampleDownAndDown()
    {
        CheckRoute([[], [0], [], [], [2], [3], []], 5, [0, 5, 4, 3, 2, 1, 0]);
    }

    [Test]
    public void StaysOnGroundWhenNobodyIsWaiting()
    {
        CheckRoute([[], []], 1, [0]);
    }

    [Test]
    public void StopsWhenFullAndReturnsForTheWaitingPassenger()
    {
        CheckRoute([[3], [2], [], []], 1, [0, 1, 3, 1, 2, 0]);
    }

    [Test]
    public void FreesSeatsBeforeBoardingAndRecordsTheTurnOnlyOnce()
    {
        CheckRoute([[1], [2], [0]], 1, [0, 1, 2, 0]);
    }

    [Test]
    public void ReusesEverySeatFreedAtTheSameFloor()
    {
        CheckRoute([[2, 2], [], [4, 3], [], []], 2, [0, 2, 3, 4, 0]);
    }

    [Test]
    public void MakesRepeatedTripsForAnOversizedQueue()
    {
        CheckRoute([[], [0, 0, 0, 0, 0]], 2, [0, 1, 0, 1, 0, 1, 0]);
    }

    [Test]
    public void PreservesQueueOrderWithinEachDirection()
    {
        CheckRoute([[], [0, 4, 2], [], [], []], 1, [0, 1, 4, 1, 0, 1, 2, 0]);
    }

    [Test]
    public void ContinuesToHighestDownCallAfterLastPassengerLeaves()
    {
        CheckRoute([[2], [], [], [1], [], [0]], 2, [0, 2, 5, 3, 1, 0]);
    }

    [Test]
    public void ReturnsToLowestUpCallBeforePickingUpOtherPassengers()
    {
        CheckRoute([[], [5, 3], [4], [], [], [3]], 1, [0, 1, 2, 5, 3, 1, 2, 3, 2, 4, 0]);
    }

    private static void CheckRoute(int[][] queues, int capacity, int[] expected)
    {
        Assert.That(Dinglemouse.TheLift(queues, capacity), Is.EqualTo(expected));
    }
}
