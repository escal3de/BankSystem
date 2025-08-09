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
                first = s.IndexOf('[');
                second = s.IndexOf(']');

                if (first == -1 || second == -1)
                {
                    break;
                }

                else
                {

                }

                Console.WriteLine(s.Substring(first + 1, second - first - 1));
            }
        }
    }
}