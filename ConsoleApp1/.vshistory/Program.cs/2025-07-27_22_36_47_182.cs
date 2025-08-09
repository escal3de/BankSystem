using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            char c = Convert.ToChar(Console.ReadLine());

            Console.WriteLine(char.IsUpper(c) ? c : char.ToLower(c));
        }
    }
}