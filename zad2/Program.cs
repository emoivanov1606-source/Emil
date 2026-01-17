using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Izberi posoka na preobrazuwane:");
        Console.WriteLine("1 ot destichnata v druga broina sistema");
        Console.WriteLine("2 ot druga broina sistema w desetichna"); 

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            ConvertFromDecimal();
        }
        else if (choice == 2)
        {
            ConvertToDecimal();
        }
        else
        {
            Console.WriteLine("NEVALIDEN IZBOR");
        }
    }

    
    static void ConvertFromDecimal()
    {
        Console.Write("Vuvedei deseti4no chislo: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Vuvedi osnovata (2 - 16): ");
        int baseTo = int.Parse(Console.ReadLine());

        string result = Convert.ToString(number, baseTo).ToUpper();
        Console.WriteLine($"Rezultat: {result}");
    }

   
    static void ConvertToDecimal()
    {
        Console.Write("Vuvedi chislo: ");
        string number = Console.ReadLine();

        Console.Write("Vuvedi osnova (2 - 16): ");
        int baseFrom = int.Parse(Console.ReadLine());

        int result = Convert.ToInt32(number, baseFrom);
        Console.WriteLine($"Rezultata v desetichna: {result}");
    }
}
