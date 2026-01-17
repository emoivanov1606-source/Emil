using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Vuvedi koeficentite na polinoma (razdeli gi s interval):"); 
        double[] a = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(double.Parse)
            .ToArray();

        if (a.Length == 2)
        {
            SolveLinear(a[0], a[1]);
        }
        else if (a.Length == 3)
        {
            SolveQuadratic(a[0], a[1], a[2]);
        }
        else
        {
            Console.WriteLine("Zapazwat se samo lineiini i kvadratni polinomi.");  
        }
    }

    static void SolveLinear(double a, double b)
    {
        if (a == 0)
        {
            Console.WriteLine("Nqma reshenie.");
            return;
        }

        double x = -b / a;
        Console.WriteLine($"Koren: x = {x}");
    }

    static void SolveQuadratic(double a, double b, double c)
    {
        if (a == 0)
        {
            SolveLinear(b, c);
            return;
        }

        double d = b * b - 4 * a * c;

        if (d > 0)
        {
            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);
            Console.WriteLine($"Dva korena: x1 = {x1}, x2 = {x2}");
        }
        else if (d == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine($"Edin koren: x = {x}");
        }
        else
        {
            Console.WriteLine("Nqma realni koreni.");
        }
    }
}
