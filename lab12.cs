using System;

class Product
{
    private string _name = "";
    private double _price;
    private string _internalCode = "P001";
    private int _quantity;

    public string Category { get; set; } = "General";

    public string Name
    {
        get => _name;
        set => _name = value;
    }

    public double Price
    {
        get => _price;
    }

    public string InternalCode
    {
        set => _internalCode = value;
    }

    public int Quantity
    {
        get => _quantity;
        set => _quantity = value >= 0 ? value : 0;
    }

    public Product(string name, double price)
    {
        _name = name;
        _price = price;
    }

    public void Display()
    {
        Console.WriteLine($"Name     : {Name}");
        Console.WriteLine($"Price    : {Price:C}");
        Console.WriteLine($"Category : {Category}");
        Console.WriteLine($"Quantity : {Quantity}");
        Console.WriteLine($"Code set via write-only property (not readable from outside)");
    }
}

class Program
{
    static void Main()
    {
        Product product = new Product("Laptop", 85000)
        {
            Category = "Electronics",
            Quantity = 10
        };

        product.InternalCode = "LAP-2024";

        Console.WriteLine("Lab 12 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Types of Properties ===\n");
        product.Display();
    }
}
