using System;

class Circle
{
    private double radius;

    public Circle()
    {
        radius = 0;
    }

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public void SetRadius(double radius)
    {
        this.radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * radius * radius;
    }

    public double GetCircumference()
    {
        return 2 * Math.PI * radius;
    }

    static void Main()
    {
        Circle defaultCircle = new Circle();
        Circle circle = new Circle(7);

        Console.WriteLine("Lab 1 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Circle Geometry Application ===");
        Console.WriteLine($"Default Circle - Area: {defaultCircle.GetArea():F2}, Circumference: {defaultCircle.GetCircumference():F2}");

        defaultCircle.SetRadius(3);
        Console.WriteLine($"After SetRadius(3) - Area: {defaultCircle.GetArea():F2}, Circumference: {defaultCircle.GetCircumference():F2}");

        Console.WriteLine($"Circle (radius 7) - Area: {circle.GetArea():F2}, Circumference: {circle.GetCircumference():F2}");
    }
}
