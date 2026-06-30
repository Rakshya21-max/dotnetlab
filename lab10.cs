using System;

class Animal
{
    public void Eat() => Console.WriteLine("Animal is eating.");
}

class Dog : Animal
{
    public void Bark() => Console.WriteLine("Dog is barking.");
}

class LivingBeing
{
    public void Breathe() => Console.WriteLine("Living being is breathing.");
}

class Mammal : LivingBeing
{
    public void Walk() => Console.WriteLine("Mammal is walking.");
}

class Human : Mammal
{
    public void Speak() => Console.WriteLine("Human is speaking.");
}

class Employee
{
    public string Name { get; set; } = "";
    public void Work() => Console.WriteLine($"{Name} is working.");
}

class Manager : Employee
{
    public void ManageTeam() => Console.WriteLine($"{Name} is managing the team.");
}

class Developer : Employee
{
    public void WriteCode() => Console.WriteLine($"{Name} is writing code.");
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 10 - Executed by Rakshya Maharjan");

        Console.WriteLine("=== Inheritance Demonstrations ===\n");

        Console.WriteLine("1. Single-level Inheritance:");
        Dog dog = new Dog();
        dog.Eat();
        dog.Bark();

        Console.WriteLine("\n2. Multi-level Inheritance:");
        Human human = new Human();
        human.Breathe();
        human.Walk();
        human.Speak();

        Console.WriteLine("\n3. Hierarchical Inheritance:");
        Manager manager = new Manager { Name = "Alice" };
        Developer developer = new Developer { Name = "Bob" };
        manager.Work();
        manager.ManageTeam();
        developer.Work();
        developer.WriteCode();
    }
}
