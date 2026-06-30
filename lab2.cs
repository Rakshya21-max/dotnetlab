
using System;

class Calculator
{
    public static double Add(double a, double b) => a + b;
    public static double Subtract(double a, double b) => a - b;
    public static double Multiply(double a, double b) => a * b;
    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero.");
        return a / b;
    }

    static void Main()
    {
        double x = 20, y = 4;

        Console.WriteLine("Lab 2 - Executed by Rakshya Maharjan");
        Console.WriteLine("=== Static Calculator ===");
        Console.WriteLine($"{x} + {y} = {Add(x, y)}");
        Console.WriteLine($"{x} - {y} = {Subtract(x, y)}");
        Console.WriteLine($"{x} * {y} = {Multiply(x, y)}");
        Console.WriteLine($"{x} / {y} = {Divide(x, y)}");
    }
}
