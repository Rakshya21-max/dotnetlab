using System;

abstract class Department
{
    public string DepartmentName { get; protected set; } = "";
    public abstract void GeneratePatientReport(string patientName, int patientId);
}

class Cardiology : Department
{
    public Cardiology() => DepartmentName = "Cardiology";

    public override void GeneratePatientReport(string patientName, int patientId)
    {
        Console.WriteLine($"[{DepartmentName}] Heart checkup report for {patientName} (ID: {patientId})");
        Console.WriteLine("  - ECG: Normal");
        Console.WriteLine("  - Blood Pressure: 120/80");
    }
}

class Neurology : Department
{
    public Neurology() => DepartmentName = "Neurology";

    public override void GeneratePatientReport(string patientName, int patientId)
    {
        Console.WriteLine($"[{DepartmentName}] Brain scan report for {patientName} (ID: {patientId})");
        Console.WriteLine("  - MRI: No abnormalities detected");
        Console.WriteLine("  - Reflex Test: Normal");
    }
}

class Program
{
    static void Main()
    {
        Department cardiology = new Cardiology();
        Department neurology = new Neurology();

        Console.WriteLine("Lab 8 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Hospital Management System ===\n");
        cardiology.GeneratePatientReport("Anita Sharma", 1001);
        Console.WriteLine();
        neurology.GeneratePatientReport("Ramesh Karki", 1002);
    }
}
