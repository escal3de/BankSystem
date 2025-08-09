using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            string word = string.Empty;
            string[] words = [];

            int[] first = [];
            int[] second = [];

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '[')
                {
                    first.Append(s.IndexOf(s[i]));
                }

                if (s[i] == ']')
                {
                    second.Append(s.IndexOf(s[i]));
                }
            }

            if (first.Length == second.Length && first.Length != 0 && second.Length != 0)
            {
                for (int i = 0; i < first.Length; i++)
                {
                    word = s.Substring(first[i], (second[i] - first[i]));
                    words.Append(word);
                }
            }

            else
            {
                Console.WriteLine("Скобок не найдено.");
            }

            Console.WriteLine(string.Join(", ", words));
        }
    }
}