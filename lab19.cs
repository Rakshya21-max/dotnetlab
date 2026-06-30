using System;
using System.Collections.Generic;

class GenericBox<T>
{
    public T Item { get; set; } = default!;

    public void Display()
    {
        Console.WriteLine($"Box contains: {Item} (Type: {typeof(T).Name})");
    }
}

class GenericHelper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static T GetMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 19 - Executed by Rakshya Maharjan");

        Console.WriteLine("=== Generic Class and Method ===\n");

        GenericBox<int> intBox = new GenericBox<int> { Item = 42 };
        GenericBox<string> stringBox = new GenericBox<string> { Item = "Hello Generics" };

        intBox.Display();
        stringBox.Display();

        int x = 10, y = 25;
        Console.WriteLine($"\nBefore Swap: x = {x}, y = {y}");
        GenericHelper.Swap(ref x, ref y);
        Console.WriteLine($"After Swap : x = {x}, y = {y}");

        Console.WriteLine($"Max(100, 75) = {GenericHelper.GetMax(100, 75)}");
        Console.WriteLine($"Max(\"apple\", \"banana\") = {GenericHelper.GetMax("apple", "banana")}");
    }
}
