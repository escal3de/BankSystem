using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int k = int.Parse(Console.ReadLine());

            Console.WriteLine(s.Remove(k - 1, k + 1));
        }
    }
}