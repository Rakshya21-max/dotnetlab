
using System;

class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Animal makes a sound.");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat says: Meow!");
    }
}

class Cow : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cow says: Moo!");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 16 - Executed by Rakshya Maharjan");
        Animal[] animals = { new Animal(), new Cat(), new Cow() };

        Console.WriteLine("=== Method Overriding (Virtual Methods) ===\n");
        foreach (Animal animal in animals)
            animal.MakeSound();
    }
}
