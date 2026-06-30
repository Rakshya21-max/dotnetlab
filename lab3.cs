using System;

static class StringHelper
{
    public static string ToUpperCase(string input) => input.ToUpper();
    public static string ToLowerCase(string input) => input.ToLower();
    public static int GetLength(string input) => input.Length;
}

class Program
{
    static void Main()
    {
        string text = "Hello World";

        Console.WriteLine("Lab 3 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== String Helper (Static Class) ===");
        Console.WriteLine($"Original : {text}");
        Console.WriteLine($"Uppercase: {StringHelper.ToUpperCase(text)}");
        Console.WriteLine($"Lowercase: {StringHelper.ToLowerCase(text)}");
        Console.WriteLine($"Length   : {StringHelper.GetLength(text)}");
    }
}
