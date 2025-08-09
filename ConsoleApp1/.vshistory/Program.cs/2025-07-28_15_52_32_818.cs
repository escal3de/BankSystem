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

            int word = rand.Next(answers.Length);

            while (true)
            {
                try
                {
                    Console.WriteLine(result == string.Empty ? "Пока вы ничего не угадали" : $"Результат: {result}");

                    Console.Write("-> ");
                    char userInput = Convert.ToChar(Console.ReadLine());

                    foreach (char c in answers[word])
                    {
                        if (c == userInput)
                        {
                            result += c;
                        }
                    }

                    Console.Clear();

                    if (result == answers[word])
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