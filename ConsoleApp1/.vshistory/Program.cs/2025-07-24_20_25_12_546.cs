using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "";

            Greet(name);
        }

        static void Greet(string name = "Гость")
        {
            Console.WriteLine($"Привет, {name}!");
        }
    }
}