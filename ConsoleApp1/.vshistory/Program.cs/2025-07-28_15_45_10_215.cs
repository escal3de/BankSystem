using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string answer = "Привет".ToLower();
            string result = string.Empty;

            while (true)
            {
                Console.WriteLine(result == string.Empty ? "Пока вы ничего не угадали" : $"Результат: {result}");

                Console.Write("-> ");
                string userInput = Console.ReadLine();

                Console.Clear();
            }
        }
    }
}