using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 20 - Executed by Rakshya Maharjan");

        Console.WriteLine("=== C# Collections ===\n");

        List<string> subjects = new List<string> { "C#", "Java", "Python" };
        subjects.Add("JavaScript");
        Console.WriteLine("List:");
        foreach (string subject in subjects)
            Console.WriteLine($"  - {subject}");

        Stack<int> stack = new Stack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        Console.WriteLine("\nStack (LIFO - pop order):");
        while (stack.Count > 0)
            Console.WriteLine($"  Popped: {stack.Pop()}");

        Queue<string> queue = new Queue<string>();
        queue.Enqueue("First");
        queue.Enqueue("Second");
        queue.Enqueue("Third");
        Console.WriteLine("\nQueue (FIFO - dequeue order):");
        while (queue.Count > 0)
            Console.WriteLine($"  Dequeued: {queue.Dequeue()}");

        LinkedList<int> linkedList = new LinkedList<int>();
        linkedList.AddLast(1);
        linkedList.AddLast(2);
        linkedList.AddFirst(0);
        Console.WriteLine("\nLinkedList:");
        foreach (int value in linkedList)
            Console.WriteLine($"  - {value}");

        Dictionary<string, string> contacts = new Dictionary<string, string>
        {
            { "Rakshya", "9801111111" },
            { "Anil", "9802222222" }
        };
        contacts["Sunita"] = "9803333333";

        Console.WriteLine("\nDictionary:");
        foreach (KeyValuePair<string, string> entry in contacts)
            Console.WriteLine($"  {entry.Key} : {entry.Value}");
    }
}
