using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            Console.WriteLine(s.Replace(" ", "()").Replace(")(", " ").Replace("()", " "));
        }
    }
}