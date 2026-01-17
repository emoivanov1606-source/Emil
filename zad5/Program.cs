using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Vuvedi broi vektori N: ");
        int n = int.Parse(Console.ReadLine());

        double minLength = double.MaxValue;
        double[] shortestVector = new double[3];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Vuvedi vektor {i + 1} (x y z):");
            double[] v = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(double.Parse)
                .ToArray();

            double length = Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);

            if (length < minLength)
            {
                minLength = length;
                shortestVector = v;
            }
        }

        Console.WriteLine($"Nai-kus vektor: ({shortestVector[0]}, {shortestVector[1]}, {shortestVector[2]})");
        Console.WriteLine($"Duljina: {minLength:F2}");
    }
}
