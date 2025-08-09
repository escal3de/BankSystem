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

            bool isRun = true;

            while (isRun)
            {
                foreach (char c in s)
                {
                    if (c == '[')
                    {
                        first.Append(s.IndexOf(c));
                    }

                    if (c == ']')
                    {
                        second.Append(s.IndexOf(c));
                    }
                }

                if (first.Length == second.Length)
                {
                    for (int i = 0; i < first.Length; i++)
                    {
                        word = s.Substring(first[i], (second[i] - first[i]));
                        words.Append(word);
                    }

                    isRun = false;
                }

                else
                {
                    //Console.WriteLine("Неверно указаны скобки.");
                    isRun = false;
                }
            }

            for (int i = 0; i < words.Length ; i++)
            {
                Console.WriteLine(words[i] + ", ");
            }

            Console.WriteLine(string.Join(", ", words));
        }
    }
}