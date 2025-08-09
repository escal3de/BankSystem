using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Console.ReadLine().Replace("WUB", " ").Replace(" ", "()").Replace(")(", "").Replace("()", " ").Trim());
        }
    }
}