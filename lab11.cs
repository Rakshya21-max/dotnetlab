using System;

class Vehicle
{
    public string Brand { get; set; } = "";
    public int Year { get; set; }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Vehicle - Brand: {Brand}, Year: {Year}");
    }
}

class MotorVehicle : Vehicle
{
    public int NumberOfWheels { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Motor Vehicle - Wheels: {NumberOfWheels}");
    }
}

class Airplane : Vehicle
{
    public int MaxAltitude { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Airplane - Max Altitude: {MaxAltitude} ft");
    }
}

class Truck : MotorVehicle
{
    public double LoadCapacity { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Truck - Load Capacity: {LoadCapacity} tons");
    }
}

class Car : MotorVehicle
{
    public int SeatingCapacity { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Car - Seating Capacity: {SeatingCapacity}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 11 - Executed by Rakshya Maharjan");

        Console.WriteLine("=== Vehicle Class Diagram Implementation ===\n");

        Truck truck = new Truck
        {
            Brand = "Tata",
            Year = 2022,
            NumberOfWheels = 6,
            LoadCapacity = 10
        };

        Car car = new Car
        {
            Brand = "Toyota",
            Year = 2024,
            NumberOfWheels = 4,
            SeatingCapacity = 5
        };

        Airplane airplane = new Airplane
        {
            Brand = "Boeing",
            Year = 2020,
            MaxAltitude = 41000
        };

        truck.DisplayInfo();
        Console.WriteLine();
        car.DisplayInfo();
        Console.WriteLine();
        airplane.DisplayInfo();
    }
}
