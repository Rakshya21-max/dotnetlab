using System;

struct Company
{
    public string Name;
    public string Address;
    public string Phone;
    public double Salary;

    public Company(string name, string address, string phone, double salary)
    {
        Name = name;
        Address = address;
        Phone = phone;
        Salary = salary;
    }

    public void Display()
    {
        Console.WriteLine($"Company Name : {Name}");
        Console.WriteLine($"Address      : {Address}");
        Console.WriteLine($"Phone        : {Phone}");
        Console.WriteLine($"Salary       : {Salary:C}");
    }
}

class Program
{
    static void Main()
    {
        Company company = new Company(
            "Tech Solutions Pvt. Ltd.",
            "Kathmandu, Nepal",
            "9801234567",
            45000);

        Console.WriteLine("Lab 5 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Company Management System ===\n");
        company.Display();
    }
}
