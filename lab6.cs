using System;

class Time
{
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    public Time() : this(0, 0, 0) { }

    public Time(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
        Normalize();
    }

    private void Normalize()
    {
        Minutes += Seconds / 60;
        Seconds %= 60;
        if (Seconds < 0) { Seconds += 60; Minutes--; }

        Hours += Minutes / 60;
        Minutes %= 60;
        if (Minutes < 0) { Minutes += 60; Hours--; }

        Hours %= 24;
        if (Hours < 0) Hours += 24;
    }

    public static Time Add(Time t1, Time t2)
    {
        return new Time(
            t1.Hours + t2.Hours,
            t1.Minutes + t2.Minutes,
            t1.Seconds + t2.Seconds);
    }

    public static Time Subtract(Time t1, Time t2)
    {
        return new Time(
            t1.Hours - t2.Hours,
            t1.Minutes - t2.Minutes,
            t1.Seconds - t2.Seconds);
    }

    public override string ToString() => $"{Hours:D2}:{Minutes:D2}:{Seconds:D2}";
}

class Program
{
    static void Main()
    {
        Time t1 = new Time(10, 45, 30);
        Time t2 = new Time(2, 20, 50);

        Console.WriteLine("Lab 6 - Executed by Rakshya Maharjan");


        Console.WriteLine("=== Digital Clock Application ===");
        Console.WriteLine($"Time 1: {t1}");
        Console.WriteLine($"Time 2: {t2}");
        Console.WriteLine($"Addition      : {Time.Add(t1, t2)}");
        Console.WriteLine($"Subtraction   : {Time.Subtract(t1, t2)}");
    }
}
