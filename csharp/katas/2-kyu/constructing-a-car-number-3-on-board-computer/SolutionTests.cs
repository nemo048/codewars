using NUnit.Framework;

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSampleRealAndDrivingTimeBeforeStarting()
    {
        var car = new Car();

        Assert.That(car.onBoardComputerDisplay.TripRealTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TripDrivingTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TotalRealTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TotalDrivingTime, Is.EqualTo(0));
    }

    [Test]
    public void MatchesCodewarsSampleRealAndDrivingTimeAfterDriving()
    {
        var car = new Car();

        car.EngineStart();

        car.RunningIdle();
        car.RunningIdle();

        Drive(car, 30, 5);

        car.BrakeBy(10);
        car.BrakeBy(10);

        car.Accelerate(30);

        Assert.That(car.onBoardComputerDisplay.TripRealTime, Is.EqualTo(11));
        Assert.That(car.onBoardComputerDisplay.TripDrivingTime, Is.EqualTo(8));
        Assert.That(car.onBoardComputerDisplay.TotalRealTime, Is.EqualTo(11));
        Assert.That(car.onBoardComputerDisplay.TotalDrivingTime, Is.EqualTo(8));
    }

    [Test]
    public void MatchesCodewarsSampleActualSpeedBeforeDriving()
    {
        var car = new Car();

        car.EngineStart();

        car.RunningIdle();
        car.RunningIdle();

        Assert.That(car.onBoardComputerDisplay.ActualSpeed, Is.EqualTo(0));
    }

    [Test]
    public void MatchesCodewarsSampleAverageSpeedWhileMoving()
    {
        var car = new Car();

        car.EngineStart();

        car.RunningIdle();
        car.RunningIdle();

        Drive(car, 30, 3);

        car.BrakeBy(10);
        car.BrakeBy(10);
        car.BrakeBy(10);

        Assert.That(car.onBoardComputerDisplay.TripAverageSpeed, Is.EqualTo(18));
        Assert.That(car.onBoardComputerDisplay.TotalAverageSpeed, Is.EqualTo(18));
    }

    [Test]
    public void MatchesCodewarsSampleAverageSpeedAfterTripReset()
    {
        var car = new Car();

        car.EngineStart();

        car.RunningIdle();
        car.RunningIdle();

        Drive(car, 30, 5);

        car.BrakeBy(10);
        car.BrakeBy(10);
        car.BrakeBy(10);

        car.onBoardComputerDisplay.TripReset();

        Drive(car, 20, 2);

        Assert.That(car.onBoardComputerDisplay.TripAverageSpeed, Is.EqualTo(15));
        Assert.That(car.onBoardComputerDisplay.TotalAverageSpeed, Is.EqualTo(20));
    }

    [Test]
    public void MatchesCodewarsSampleActualConsumptionEngineStart()
    {
        var car = new Car();

        car.EngineStart();

        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByDistance, Is.EqualTo(double.NaN));
    }

    [Test]
    public void MatchesCodewarsSampleActualConsumptionRunningIdle()
    {
        var car = new Car();

        car.EngineStart();

        car.RunningIdle();

        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(0.0003));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByDistance, Is.EqualTo(double.NaN));
    }

    [Test]
    public void MatchesCodewarsSampleActualConsumptionAccelerateTo100()
    {
        var car = new Car(40, 20);

        car.EngineStart();

        Drive(car, 100, 5);

        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(0.0014));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByDistance, Is.EqualTo(5));
    }

    [Test]
    public void MatchesCodewarsSampleActualConsumptionFreeWheel()
    {
        var car = new Car(40, 20);

        car.EngineStart();

        Drive(car, 100, 5);

        car.FreeWheel();

        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByDistance, Is.EqualTo(0));
    }

    [Test]
    public void MatchesCodewarsSampleAverageConsumptionsAfterEngineStart()
    {
        var car = new Car();

        car.EngineStart();

        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByTime, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByDistance, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByDistance, Is.EqualTo(0));
    }

    [Test]
    public void MatchesCodewarsSampleAverageConsumptionsAfterAccelerating()
    {
        var car = new Car();

        car.EngineStart();

        Drive(car, 30, 3);

        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByTime, Is.EqualTo(0.0015));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByTime, Is.EqualTo(0.0015));
        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByDistance, Is.EqualTo(44));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByDistance, Is.EqualTo(44));
    }

    [Test]
    public void MatchesCodewarsSampleAverageConsumptionsAfterBraking()
    {
        var car = new Car();

        car.EngineStart();

        Drive(car, 30, 3);

        car.BrakeBy(10);
        car.BrakeBy(10);
        car.BrakeBy(10);

        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByTime, Is.EqualTo(0.0009));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByTime, Is.EqualTo(0.0009));
        Assert.That(car.onBoardComputerDisplay.TripAverageConsumptionByDistance, Is.EqualTo(26.4));
        Assert.That(car.onBoardComputerDisplay.TotalAverageConsumptionByDistance, Is.EqualTo(26.4));
    }

    [Test]
    public void MatchesCodewarsSampleDrivenDistancesAfterEngineStart()
    {
        var car = new Car();

        car.EngineStart();

        Assert.That(car.onBoardComputerDisplay.TripDrivenDistance, Is.EqualTo(0));
        Assert.That(car.onBoardComputerDisplay.TotalDrivenDistance, Is.EqualTo(0));
    }

    [Test]
    public void MatchesCodewarsSampleDrivenDistancesAfterAccelerating()
    {
        var car = new Car();

        car.EngineStart();

        Drive(car, 30, 30);

        Assert.That(car.onBoardComputerDisplay.TripDrivenDistance, Is.EqualTo(0.24));
        Assert.That(car.onBoardComputerDisplay.TotalDrivenDistance, Is.EqualTo(0.24));
    }

    [Test]
    public void MatchesCodewarsSampleEstimatedRangeAfter150Seconds()
    {
        var car = new Car();

        car.EngineStart();

        Drive(car, 100, 150);

        Assert.That(car.onBoardComputerDisplay.EstimatedRange, Is.EqualTo(393));
    }

    [TestCase(0, 417)]
    [TestCase(50, 310)]
    [TestCase(100, 304)]
    [TestCase(101, 338)]
    public void RangeUsesLastHundredDrivingSeconds(int seconds, int expected)
    {
        var car = new Car();
        car.EngineStart();
        Drive(car, 100, seconds);

        Assert.That(car.onBoardComputerDisplay.EstimatedRange, Is.EqualTo(expected));
    }

    [Test]
    public void RestartResetsOnlyTheTrip()
    {
        var car = new Car();
        var display = car.onBoardComputerDisplay;
        car.EngineStart();
        Drive(car, 30, 3);
        car.EngineStop();
        car.EngineStart();

        Assert.That(display.TripRealTime, Is.EqualTo(1));
        Assert.That(display.TripDrivingTime, Is.Zero);
        Assert.That(display.TripDrivenDistance, Is.Zero);
        Assert.That(display.TripAverageSpeed, Is.Zero);
        Assert.That(display.TotalRealTime, Is.EqualTo(6));
        Assert.That(display.TotalDrivingTime, Is.EqualTo(3));
        Assert.That(display.TotalDrivenDistance, Is.EqualTo(0.02));
        Assert.That(display.TotalAverageSpeed, Is.EqualTo(20));
        Assert.That(display.TotalAverageConsumptionByDistance, Is.EqualTo(44));
    }

    [Test]
    public void TotalResetKeepsTripSpeedAndRange()
    {
        var car = new Car();
        var display = car.onBoardComputerDisplay;
        car.EngineStart();
        Drive(car, 30, 3);
        var range = display.EstimatedRange;

        display.TotalReset();

        Assert.That(display.TotalRealTime, Is.Zero);
        Assert.That(display.TotalDrivingTime, Is.Zero);
        Assert.That(display.TotalDrivenDistance, Is.Zero);
        Assert.That(display.TotalAverageConsumptionByTime, Is.Zero);
        Assert.That(display.TripRealTime, Is.EqualTo(4));
        Assert.That(display.TripAverageConsumptionByTime, Is.EqualTo(0.0015));
        Assert.That(display.ActualSpeed, Is.EqualTo(30));
        Assert.That(display.EstimatedRange, Is.EqualTo(range));
    }

    [TestCase(1, 0.002)]
    [TestCase(60, 0.002)]
    [TestCase(61, 0.0014)]
    [TestCase(100, 0.0014)]
    [TestCase(101, 0.002)]
    [TestCase(140, 0.002)]
    [TestCase(141, 0.0025)]
    [TestCase(200, 0.0025)]
    [TestCase(201, 0.003)]
    [TestCase(250, 0.003)]
    public void ConsumptionDependsOnSpeedAtEndOfSecond(int speed, double expected)
    {
        var car = new Car(20, 20);
        car.EngineStart();
        Drive(car, speed, (speed + 19) / 20);

        Assert.That(car.drivingInformationDisplay.ActualSpeed, Is.EqualTo(speed));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(expected));
    }

    [TestCase(1, 5)]
    [TestCase(15, 15)]
    [TestCase(25, 20)]
    public void LimitsAccelerationAndTopSpeed(int acceleration, int expected)
    {
        var car = new Car(20, acceleration);
        car.EngineStart();
        car.Accelerate(300);
        Assert.That(car.drivingInformationDisplay.ActualSpeed, Is.EqualTo(expected));

        Drive(car, 300, 50);
        Assert.That(car.drivingInformationDisplay.ActualSpeed, Is.EqualTo(250));
    }

    [Test]
    public void LowerTargetCoastsAndBrakesReduceSpeedByAtMostTen()
    {
        var car = new Car();
        car.EngineStart();
        Drive(car, 20, 2);
        car.Accelerate(5);
        Assert.That(car.onBoardComputerDisplay.ActualSpeed, Is.EqualTo(19));
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.Zero);

        car.BrakeBy(30);
        Assert.That(car.onBoardComputerDisplay.ActualSpeed, Is.EqualTo(9));
        car.BrakeBy(10);
        Assert.That(car.onBoardComputerDisplay.ActualSpeed, Is.Zero);
        Assert.That(car.onBoardComputerDisplay.ActualConsumptionByTime, Is.EqualTo(0.0003));
    }

    [Test]
    public void RefuelingDoesNotAdvanceTimeAndReserveUsesUnroundedLevel()
    {
        var car = new Car(5);
        var tank = car.fuelTankDisplay;
        car.EngineStart();
        Assert.That(tank.IsOnReserve, Is.False);
        car.RunningIdle();
        Assert.That(tank.FillLevel, Is.EqualTo(5));
        Assert.That(tank.IsOnReserve, Is.True);

        car.Refuel(60);
        Assert.That(tank.IsComplete, Is.True);
        Assert.That(tank.FillLevel, Is.EqualTo(60));
        Assert.That(car.onBoardComputerDisplay.TripRealTime, Is.EqualTo(2));
    }

    [TestCase(0.0003)]
    [TestCase(0.0001)]
    public void EmptyTankStopsEngineUntilRefueled(double fuel)
    {
        var car = new Car(fuel);
        car.EngineStart();
        car.FreeWheel();
        Assert.That(car.EngineIsRunning, Is.False);
        Assert.That(car.fuelTankDisplay.FillLevel, Is.Zero);

        car.EngineStart();
        Assert.That(car.EngineIsRunning, Is.False);
        car.Refuel(1);
        car.EngineStart();
        Assert.That(car.EngineIsRunning, Is.True);
    }

    private static void Drive(Car car, int targetSpeed, int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            car.Accelerate(targetSpeed);
        }
    }
}
