using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Skriv in tal separerade med *:");
        string input = Console.ReadLine();

        string[] delar = input.Split('*');

        long produkt = 1;

        for (int i = 0; i < delar.Length; i++)
        {
            long tal = long.Parse(delar[i]);
            produkt *= tal;
        }

        Console.WriteLine("Produkten av talen är: " + produkt);
    }
}
