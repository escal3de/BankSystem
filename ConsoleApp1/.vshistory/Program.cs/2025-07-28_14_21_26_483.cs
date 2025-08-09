using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] words = new string[n];

            for (int i = 0; i < n; i++)
            {
                words[i] = (Console.ReadLine().ToLower());
            }

            while (true)
            {
                if (words.Length < 2) break;

                else
                {
                    for (int i = 0; i < words.Length; i++)
                    {

                    }
                }
            }
        }
    }
}