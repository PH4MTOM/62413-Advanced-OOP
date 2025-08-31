using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your name?");

            // Handle Possible Null '?'
            string? name = Console.ReadLine();
            Console.WriteLine($"Hello {name}");
        }
    }
}