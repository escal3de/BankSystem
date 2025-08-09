using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] words = [];

            int first = 0;
            int second = 0;

            while (true)
            {
                if (first == -1 || second == -1)
                {
                    break;
                }

                first = s.IndexOf('[');
                second = s.IndexOf(']');

                Console.WriteLine(s.Substring(first + 1, second - first - 1));
            }
        }
    }
}