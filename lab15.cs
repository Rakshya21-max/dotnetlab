using System;

class Calculator
{
    public int Add(int a, int b) => a + b;

    public double Add(double a, double b) => a + b;

    public int Add(int a, int b, int c) => a + b + c;

    public string Add(string a, string b) => a + b;
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("Lab 15 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Method Overloading ===\n");
        Console.WriteLine($"Add(5, 10)           = {calc.Add(5, 10)}");
        Console.WriteLine($"Add(5.5, 2.3)        = {calc.Add(5.5, 2.3)}");
        Console.WriteLine($"Add(1, 2, 3)         = {calc.Add(1, 2, 3)}");
        Console.WriteLine($"Add(\"Hello\", \" World\") = {calc.Add("Hello", " World")}");
    }
}
