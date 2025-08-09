using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string c = Console.ReadLine();

            Console.WriteLine(char.IsUpper(c[0]) ? "YES" : "NO");
        }
    }
}