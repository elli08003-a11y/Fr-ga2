using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.Marshalling;
namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 1;
            Console.WriteLine("Skriv in villket heltal som helst och skriv 0 för att sluta");
            while (x != 0)
            {
                 x = int.Parse(Console.ReadLine());
                Console.WriteLine("Du skrev in "+x);
            }
        }
    }
}