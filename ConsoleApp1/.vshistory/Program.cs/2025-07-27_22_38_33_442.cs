using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string c = Console.ReadLine();

            if (char.IsLower(c)) Console.WriteLine(char.ToUpper(c));
            else Console.WriteLine(char.ToLower(c));
        }
    }
}