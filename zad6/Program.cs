using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Vuvedi purvoto mnojestvo:"); 
        int[] setA = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        Console.WriteLine("Vuvedi vtoroto mnojestvo:");
        int[] setB = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        var intersection = setA.Intersect(setB);
        var union = setA.Union(setB);
        var difference = setA.Except(setB);

        Console.WriteLine("Sechenie: " + string.Join(" ", intersection));
        Console.WriteLine("Obedinenie: " + string.Join(" ", union));
        Console.WriteLine("Razlika (A - B): " + string.Join(" ", difference));
    }
}
