using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            int first = 0;
            int second = 0;

            while (true)
            {
                int first = s.IndexOf('[');
                int second = s.IndexOf(']');

                Console.WriteLine(s.Substring(first + 1, second - first - 1));
            }
        }
    }
}