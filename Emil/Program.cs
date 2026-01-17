// ZADACHA 3ta


using System;
using System.Linq;

class Program
{
    static void Main()
    {
        double[,] matrix = new double[3, 3];

        Console.WriteLine("Vuvedi elementite na matricata 3x3(red po red):"); 

        for (int i = 0; i < 3; i++)
        {
            double[] row = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(double.Parse)
                .ToArray();

            for (int j = 0; j < 3; j++)
            {
                matrix[i, j] = row[j];
            }
        }

        double determinant =
              matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1])
            - matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])
            + matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);

        Console.WriteLine($"Determinantata: {determinant}");
    }
}

