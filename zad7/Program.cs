using System;

class Program
{
    static void Main()
    {
        Console.Write("Vuvedi N: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Vuvedi K: ");
        int k = int.Parse(Console.ReadLine());

        if (n < 0 || k < 0 || k > n)
        {
            Console.WriteLine("Nevalidni vhodni danni"); 
            return;
        }

        long permutations = Factorial(n);
        long combinations = Factorial(n) / (Factorial(k) * Factorial(n - k));
        long variations = Factorial(n) / Factorial(n - k);

        Console.WriteLine($"Permutacii: {permutations}");
        Console.WriteLine($"Kombinacii: {combinations}");
        Console.WriteLine($"Varicaii: {variations}");
    }

    static long Factorial(int n)
    {
        long result = 1;

        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }

        return result;
    }
}
