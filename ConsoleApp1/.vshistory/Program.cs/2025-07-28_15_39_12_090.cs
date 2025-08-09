using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[2] { "Парик", "Пират" };

            while (true)
            {
                string input = Console.ReadLine();

                for (int i = 0; i < words.Length; i++)
                {
                    if (input[i] == words[0][i])
                    {
                        Console.WriteLine(i);
                    }
                }
            }
        }
    }
}