using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            string[] words = new string[n];

            if (n < 1) return;

            for (int i = 0; i < n; i++)
            {
                words[i] = Console.ReadLine();
            }

            string prefix = SearchPrefix(words);
            Console.WriteLine(string.IsNullOrEmpty(prefix) ? "НЕТ" : prefix);
        }

        static string SearchPrefix(string[] words)
        {
            if (words.Length == 0) return string.Empty;

            string prefix = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                while (words[i].IndexOf(prefix) != 0)
                {
                    prefix = prefix.Substring(0, prefix.Length - 1);
                    if (string.IsNullOrEmpty(prefix)) return string.Empty;
                }
            }

            return prefix;
        }
    }
}