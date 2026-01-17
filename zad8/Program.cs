using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        int[] counts = new int[6]; 
        int totalThrows = 100000;

        
        for (int i = 0; i < totalThrows; i++)
        {
            int roll = rand.Next(1, 7); 
            counts[roll - 1]++; 
        }

        
        Console.WriteLine("Rezultati ot 100 000 hvurlqniq:");
        for (int i = 0; i < counts.Length; i++)
        {
            double probability = (double)counts[i] / totalThrows;
            Console.WriteLine($"{i + 1}: {counts[i]} puti, veroqtnost = {probability:P2}");
        }
    }
}
