using System;

class Number
{
    public int Value { get; set; }

    public Number(int value) => Value = value;

    public static Number operator ++(Number n) => new Number(n.Value + 1);
    public static Number operator --(Number n) => new Number(n.Value - 1);

    public static Number operator +(Number a, Number b) => new Number(a.Value + b.Value);
    public static Number operator -(Number a, Number b) => new Number(a.Value - b.Value);
    public static Number operator *(Number a, Number b) => new Number(a.Value * b.Value);
    public static Number operator /(Number a, Number b) => new Number(a.Value / b.Value);

    public static bool operator ==(Number a, Number b) => a.Value == b.Value;
    public static bool operator !=(Number a, Number b) => a.Value != b.Value;

    public override string ToString() => Value.ToString();

    public override bool Equals(object? obj) => obj is Number n && Value == n.Value;
    public override int GetHashCode() => Value.GetHashCode();
}

class Program
{
    static void Main()
    {
        Number a = new Number(10);
        Number b = new Number(5);

        Console.WriteLine("Lab 18 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Operator Overloading ===\n");
        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"++a = {++a}");
        Console.WriteLine($"--b = {--b}");
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"a == b : {a == b}");
        Console.WriteLine($"a != b : {a != b}");
    }
}
