using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            char c = Convert.ToChar(Console.ReadLine());

            Console.WriteLine(char.IsDigit(c) ? "YES" : "NO");
        }
    }
}