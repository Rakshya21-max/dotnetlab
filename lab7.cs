using System;

abstract class Shape
{
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();

    public void DisplayDetails()
    {
        Console.WriteLine($"Area     : {CalculateArea():F2}");
        Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
    }
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius) => this.radius = radius;

    public override double CalculateArea() => Math.PI * radius * radius;
    public override double CalculatePerimeter() => 2 * Math.PI * radius;
}

class Rectangle : Shape
{
    private double length, width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public override double CalculateArea() => length * width;
    public override double CalculatePerimeter() => 2 * (length + width);
}

class Triangle : Shape
{
    private double sideA, sideB, sideC;

    public Triangle(double a, double b, double c)
    {
        sideA = a; sideB = b; sideC = c;
    }

    public override double CalculateArea()
    {
        double s = (sideA + sideB + sideC) / 2;
        return Math.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
    }

    public override double CalculatePerimeter() => sideA + sideB + sideC;
}

class Program
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Triangle(3, 4, 5)
        };

        Console.WriteLine("Lab 7 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Geometry Application (Abstract Shapes) ===\n");
        Console.WriteLine("Circle:");
        shapes[0].DisplayDetails();
        Console.WriteLine("\nRectangle:");
        shapes[1].DisplayDetails();
        Console.WriteLine("\nTriangle:");
        shapes[2].DisplayDetails();
    }
}
