using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            string[] words = new string[n];

            string result = string.Empty;

            for (int i = 0; i < n; i++)
            {
                words[i] = Console.ReadLine();
            }

            for (int i = 0; i < words.Length; i++)
            {
                for (int j = 0; j < words[i].Length - 1; j++)
                {
                    if (words[i][j] == words[i][j + 1])
                    {
                        result += words[i][j];
                        Console.WriteLine(words[i][j]);
                    }

                    else
                    {
                        result = "НЕТ";
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}