using System;
using System.Collections.Generic;
using System.Linq;

public class Car : ICar
{
    private IFuelTank Tank { get; }
    private IEngine Engine { get; }
    private IDrivingProcessor Driving { get; }
    private IOnBoardComputer Computer { get; }

    public IDrivingInformationDisplay drivingInformationDisplay { get; }
    public IFuelTankDisplay fuelTankDisplay { get; }
    public IOnBoardComputerDisplay onBoardComputerDisplay { get; }
    public bool EngineIsRunning => Engine.IsRunning;

    public Car() : this(20)
    {
    }

    public Car(double fuelLevel) : this(fuelLevel, 10)
    {
    }

    public Car(double fuelLevel, int maxAcceleration)
    {
        Tank = new FuelTank(fuelLevel);
        Engine = new Engine(Tank);
        Driving = new DrivingProcessor(maxAcceleration);
        Computer = new OnBoardComputer(Driving, Tank);
        drivingInformationDisplay = new DrivingInformationDisplay(Driving);
        fuelTankDisplay = new FuelTankDisplay(Tank);
        onBoardComputerDisplay = new OnBoardComputerDisplay(Computer);
    }

    public void EngineStart()
    {
        if (EngineIsRunning || Tank.FillLevel == 0)
        {
            return;
        }

        Engine.Start();
        Driving.EngineStart();
        Computer.TripReset();
        Computer.ElapseSecond();
    }

    public void EngineStop()
    {
        if (!EngineIsRunning)
        {
            return;
        }

        Engine.Stop();
        Driving.EngineStop();
        Computer.ElapseSecond();
    }

    public void Refuel(double liters) => Tank.Refuel(liters);
    public void Accelerate(int speed) => Drive(Driving.IncreaseSpeedTo, speed);
    public void BrakeBy(int speed) => Drive(Driving.ReduceSpeed, speed);
    public void FreeWheel() => BrakeBy(1);
    public void RunningIdle() => FreeWheel();

    private void Drive(Action<int> changeSpeed, int speed)
    {
        if (!EngineIsRunning)
        {
            return;
        }

        changeSpeed(speed);
        Engine.Consume(Driving.ActualConsumption);
        Computer.ElapseSecond();

        if (!EngineIsRunning)
        {
            Driving.EngineStop();
        }
    }
}

public class FuelTank(double fuelLevel) : IFuelTank
{
    public double FillLevel { get; private set; } = Math.Clamp(fuelLevel, 0, 60);
    public bool IsOnReserve => FillLevel < 5;
    public bool IsComplete => FillLevel == 60;

    public void Consume(double liters)
    {
        FillLevel = Math.Max(0, Math.Round(FillLevel - liters, 10));
    }

    public void Refuel(double liters)
    {
        FillLevel = Math.Min(60, FillLevel + Math.Max(0, liters));
    }
}

public class FuelTankDisplay(IFuelTank tank) : IFuelTankDisplay
{
    public double FillLevel => Math.Round(tank.FillLevel, 2);
    public bool IsOnReserve => tank.IsOnReserve;
    public bool IsComplete => tank.IsComplete;
}

public class Engine(IFuelTank tank) : IEngine
{
    public bool IsRunning { get; private set; }

    public void Start() => IsRunning = tank.FillLevel > 0;
    public void Stop() => IsRunning = false;

    public void Consume(double liters)
    {
        if (!IsRunning)
        {
            return;
        }

        tank.Consume(liters);
        if (tank.FillLevel == 0)
        {
            Stop();
        }
    }
}

public class DrivingProcessor(int maxAcceleration) : IDrivingProcessor
{
    private int AccelerationLimit { get; } = Math.Clamp(maxAcceleration, 5, 20);
    public int ActualSpeed { get; private set; }
    public double ActualConsumption { get; private set; }

    public void EngineStart() => ActualConsumption = 0;

    public void EngineStop()
    {
        ActualSpeed = 0;
        ActualConsumption = 0;
    }

    public void IncreaseSpeedTo(int speed)
    {
        if (speed < ActualSpeed)
        {
            ReduceSpeed(1);

            return;
        }

        var speedLimit = Math.Min(250, ActualSpeed + AccelerationLimit);
        SetSpeed(Math.Min(speed, speedLimit));
    }

    public void ReduceSpeed(int speed)
    {
        var reduction = Math.Clamp(speed, 0, 10);
        SetSpeed(Math.Max(0, ActualSpeed - reduction));
    }

    private void SetSpeed(int speed)
    {
        ActualConsumption = speed switch
        {
            0 => 0.0003,
            _ when speed < ActualSpeed => 0,
            <= 60 => 0.0020,
            <= 100 => 0.0014,
            <= 140 => 0.0020,
            <= 200 => 0.0025,
            _ => 0.0030
        };
        ActualSpeed = speed;
    }
}

public class DrivingInformationDisplay(IDrivingProcessor driving) : IDrivingInformationDisplay
{
    public int ActualSpeed => driving.ActualSpeed;
}

public class OnBoardComputer(IDrivingProcessor driving, IFuelTank tank) : IOnBoardComputer
{
    private Statistics Trip { get; set; } = new();
    private Statistics Total { get; set; } = new();
    private Queue<double> RecentConsumption { get; } = new(Enumerable.Repeat(4.8, 100));

    public int TripRealTime => Trip.RealTime;
    public int TripDrivingTime => Trip.DrivingTime;
    public int TripDrivenDistance => Trip.SpeedSum;
    public double TripAverageSpeed => Trip.AverageSpeed;
    public double TripAverageConsumptionByTime => Trip.AverageConsumptionByTime;
    public double TripAverageConsumptionByDistance => Trip.AverageConsumptionByDistance;

    public int TotalRealTime => Total.RealTime;
    public int TotalDrivingTime => Total.DrivingTime;
    public int TotalDrivenDistance => Total.SpeedSum;
    public double TotalAverageSpeed => Total.AverageSpeed;
    public double TotalAverageConsumptionByTime => Total.AverageConsumptionByTime;
    public double TotalAverageConsumptionByDistance => Total.AverageConsumptionByDistance;

    public int ActualSpeed => driving.ActualSpeed;
    public double ActualConsumptionByTime => driving.ActualConsumption;
    public double ActualConsumptionByDistance
    {
        get
        {
            if (ActualSpeed == 0)
            {
                return double.NaN;
            }

            return ActualConsumptionByTime * 3600 * 100 / ActualSpeed;
        }
    }

    public int EstimatedRange
    {
        get
        {
            var average = RecentConsumption.Average();
            if (average == 0)
            {
                return 0;
            }

            return (int)Math.Round(tank.FillLevel * 100 / average);
        }
    }

    public void TripReset() => Trip = new Statistics();
    public void TotalReset() => Total = new Statistics();

    public void ElapseSecond()
    {
        var consumption = ActualConsumptionByDistance;
        Trip.Record(ActualSpeed, ActualConsumptionByTime, consumption);
        Total.Record(ActualSpeed, ActualConsumptionByTime, consumption);

        if (ActualSpeed > 0)
        {
            RecentConsumption.Dequeue();
            RecentConsumption.Enqueue(consumption);
        }
    }

    private class Statistics
    {
        public int RealTime { get; private set; }
        public int DrivingTime { get; private set; }
        public int SpeedSum { get; private set; }
        private double FuelUsed { get; set; }
        private double ConsumptionSum { get; set; }

        public double AverageSpeed => (double)SpeedSum / Math.Max(1, DrivingTime);
        public double AverageConsumptionByTime => FuelUsed / Math.Max(1, RealTime);
        public double AverageConsumptionByDistance => ConsumptionSum / Math.Max(1, DrivingTime);

        public void Record(int speed, double fuel, double consumptionByDistance)
        {
            RealTime++;
            FuelUsed += fuel;
            if (speed == 0)
            {
                return;
            }

            DrivingTime++;
            SpeedSum += speed;
            ConsumptionSum += consumptionByDistance;
        }
    }
}

public class OnBoardComputerDisplay(IOnBoardComputer computer) : IOnBoardComputerDisplay
{
    public int TripRealTime => computer.TripRealTime;
    public int TripDrivingTime => computer.TripDrivingTime;
    public double TripDrivenDistance => Math.Round(computer.TripDrivenDistance / 3600.0, 2);
    public double TripAverageSpeed => Math.Round(computer.TripAverageSpeed, 1);
    public double TripAverageConsumptionByTime => Math.Round(computer.TripAverageConsumptionByTime, 5);
    public double TripAverageConsumptionByDistance => Math.Round(computer.TripAverageConsumptionByDistance, 1);

    public int TotalRealTime => computer.TotalRealTime;
    public int TotalDrivingTime => computer.TotalDrivingTime;
    public double TotalDrivenDistance => Math.Round(computer.TotalDrivenDistance / 3600.0, 2);
    public double TotalAverageSpeed => Math.Round(computer.TotalAverageSpeed, 1);
    public double TotalAverageConsumptionByTime => Math.Round(computer.TotalAverageConsumptionByTime, 5);
    public double TotalAverageConsumptionByDistance => Math.Round(computer.TotalAverageConsumptionByDistance, 1);

    public int ActualSpeed => computer.ActualSpeed;
    public double ActualConsumptionByTime => Math.Round(computer.ActualConsumptionByTime, 5);
    public double ActualConsumptionByDistance => Math.Round(computer.ActualConsumptionByDistance, 1);
    public int EstimatedRange => computer.EstimatedRange;

    public void TripReset() => computer.TripReset();
    public void TotalReset() => computer.TotalReset();
}
