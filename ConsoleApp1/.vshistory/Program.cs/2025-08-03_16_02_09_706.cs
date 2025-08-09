using System;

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

            // Находим все позиции скобок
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