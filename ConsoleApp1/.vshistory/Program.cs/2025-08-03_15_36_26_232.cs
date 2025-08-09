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

            int first = s.IndexOf('[');
            int second = s.IndexOf(']');

            foreach (char c in s)
            {
                if (s.IndexOf('[') != -1)
                {
                    for (int i = first; first < second; i++)
                    {
                        word += c;
                    }
                }
            }

            Console.WriteLine(word);
        }
    }
}