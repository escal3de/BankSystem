using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            string[] answers = ["собака", "пират", "кошка", "хомяк", "утюг"];
            string result = string.Empty;

            while (true)
            {
                try
                {
                    Console.WriteLine(result == string.Empty ? "Пока вы ничего не угадали" : $"Результат: {result}");

                    Console.Write("-> ");
                    char userInput = Convert.ToChar(Console.ReadLine());

                    foreach (char c in answer)
                    {
                        if (c == userInput)
                        {
                            result += c;
                        }
                    }

                    Console.Clear();

                    if (result == answer)
                    {
                        Console.WriteLine($"Вы выиграли! Слово: {result}");
                        break;
                    }
                }
                catch
                {
                    Console.WriteLine("Нужно ввести один символ.");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
            }
        }
    }
}