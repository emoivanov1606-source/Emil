using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Vuvedi chisla razdeleni s interval:");
        double[] numbers = Console.ReadLine()
                                  .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(double.Parse)
                                  .ToArray();

        
        double average = numbers.Average();

        
        double median = CalculateMedian(numbers);

        
        List<double> modes = CalculateMode(numbers);

        Console.WriteLine($"Sredno aretmetichno: {average:F2}");
        Console.WriteLine($"Mediana: {median}");

        Console.Write("Moda: ");
        foreach (var mode in modes)
            Console.Write(mode + " ");
    }

    static double CalculateMedian(double[] numbers)
    {
        var sorted = numbers.OrderBy(x => x).ToArray();
        int n = sorted.Length;

        if (n % 2 == 0)
            return (sorted[n / 2 - 1] + sorted[n / 2]) / 2;
        else
            return sorted[n / 2];
    }

    static List<double> CalculateMode(double[] numbers)
    {
        var groups = numbers
            .GroupBy(x => x)
            .Select(g => new { Value = g.Key, Count = g.Count() });

        int maxCount = groups.Max(g => g.Count);

        return groups
            .Where(g => g.Count == maxCount)
            .Select(g => g.Value)
            .ToList();
    }
}
