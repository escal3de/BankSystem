using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine(s.Remove(n - 1, s.Length));
        }
    }
}