using System;
using System.Collections.Generic;

class ContactBook
{
    private readonly List<string> names = new();
    private readonly List<string> phoneNumbers = new();

    public int Count => names.Count;

    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= names.Count)
                throw new IndexOutOfRangeException("Contact not found.");
            return $"{names[index]} - {phoneNumbers[index]}";
        }
        set
        {
            string[] parts = value.Split('-', 2);
            if (parts.Length != 2)
                throw new ArgumentException("Use format: Name-PhoneNumber");

            if (index >= names.Count)
            {
                names.Add(parts[0].Trim());
                phoneNumbers.Add(parts[1].Trim());
            }
            else
            {
                names[index] = parts[0].Trim();
                phoneNumbers[index] = parts[1].Trim();
            }
        }
    }

    public string this[string name]
    {
        get
        {
            int index = names.FindIndex(n => n.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (index == -1)
                throw new KeyNotFoundException($"Contact '{name}' not found.");
            return phoneNumbers[index];
        }
    }
}

class Program
{
    static void Main()
    {
        ContactBook contacts = new ContactBook();

        contacts[0] = "Rakshya-9801111111";
        contacts[1] = "Anil-9802222222";
        contacts[2] = "Sunita-9803333333";

        Console.WriteLine("Lab 14 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Contact Information System ===\n");
        Console.WriteLine("All contacts:");
        for (int i = 0; i < contacts.Count; i++)
            Console.WriteLine($"  [{i}] {contacts[i]}");

        Console.WriteLine($"\nPhone number of Anil: {contacts["Anil"]}");
    }
}
