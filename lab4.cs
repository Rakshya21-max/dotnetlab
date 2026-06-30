
using System;

class Student
{
    public string Name { get; }
    public int RollNo { get; }
    public static int TotalStudents { get; private set; }

    public Student()
    {
        Name = "Unknown";
        RollNo = 0;
        TotalStudents++;
    }

    public Student(string name, int rollNo)
    {
        Name = name;
        RollNo = rollNo;
        TotalStudents++;
    }

    public Student(Student other)
    {
        Name = other.Name;
        RollNo = other.RollNo;
        TotalStudents++;
    }

    static Student()
    {
        TotalStudents = 0;
        Console.WriteLine("Static constructor executed.");
    }

    public void Display()
    {
        Console.WriteLine($"Name: {Name}, Roll No: {RollNo}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 4 - Executed by Rakshya Maharjan");

        Console.WriteLine("=== Types of Constructors ===\n");

        Student s1 = new Student();
        Console.Write("Default constructor      -> ");
        s1.Display();

        Student s2 = new Student("Rakshya", 101);
        Console.Write("Parameterized constructor -> ");
        s2.Display();

        Student s3 = new Student(s2);
        Console.Write("Copy constructor         -> ");
        s3.Display();

        Console.WriteLine($"\nTotal students created: {Student.TotalStudents}");
    }
}
