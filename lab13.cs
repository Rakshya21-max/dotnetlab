using System;

class BcaSubjects
{
    private readonly string[] subjects =
    {
        "Data Structures and Algorithms",
        "Operating Systems",
        "Database Management System",
        "Computer Networks",
        "Software Engineering",
        "Web Technology"
    };

    public int Count => subjects.Length;

    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= subjects.Length)
                throw new IndexOutOfRangeException("Invalid subject index.");
            return subjects[index];
        }
    }
}

class Program
{
    static void Main()
    {
        BcaSubjects semester = new BcaSubjects();

        Console.WriteLine("Lab 13 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== BCA 5th Semester Subjects ===\n");
        for (int i = 0; i < semester.Count; i++)
        {
            Console.WriteLine($"Subject {i + 1}: {semester[i]}");
        }
    }
}
