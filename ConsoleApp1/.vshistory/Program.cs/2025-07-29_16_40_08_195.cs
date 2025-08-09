using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            while (true)
            {
                if (s.IndexOf('[') == -1 && s.IndexOf(']') == -1)
                {
                    break;
                }

                int first = s.IndexOf('[');
                int second = s.IndexOf(']');

                Console.WriteLine(s.Substring(first + 1, second - first - 1));
            }
        }
    }
}