using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();         // 0123456789
            int k = int.Parse(Console.ReadLine()); // IRON PROGRAMMER!

            Console.WriteLine(s.Remove(k - 1, k - 1));
        }
    }
}