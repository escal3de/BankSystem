using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            List<string> words = new List<string>();
            List<int> first = new List<int>();
            List<int> second = new List<int>();

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '[')
                {
                    first.Add(i);
                }
                else if (s[i] == ']')
                {
                    second.Add(i);
                }
            }

            if (first.Count == second.Count && first.Count > 0)
            {
                for (int i = 0; i < first.Count; i++)
                {
                    if (second[i] > first[i])
                    {
                        int start = first[i] + 1;
                        int length = second[i] - first[i] - 1;
                        string word = s.Substring(start, length);
                        words.Add(word);
                    }
                }

                if (words.Count > 0)
                {
                    Console.WriteLine(string.Join(", ", words));
                }
                else
                {
                    Console.WriteLine("Скобки пустые или не содержат текста.");
                }
            }
            else
            {
                Console.WriteLine("Скобок не найдено или они несбалансированы.");
            }
        }
    }
}