using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] words = [];

            string word = string.Empty;

            foreach (char c in s)
            {
                int first = s.IndexOf('[');
                int second = s.IndexOf(']');

                for (int i = first; first < second; i++)
                {
                    word += c;
                }
            }

            Console.WriteLine(word);
        }
    }
}