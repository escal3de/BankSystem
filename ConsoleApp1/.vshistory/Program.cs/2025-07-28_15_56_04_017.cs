using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            string[] answers = ["пират", "кошка", "хомяк"];
            string result = string.Empty;

            int word = rand.Next(answers.Length);

            char a = '?';
            char b = '?';
            char cc = '?';
            char d = '?';
            char e = '?';

            while (true)
            {
                try
                {
                    Console.WriteLine($"{a}{b}{cc}{d}{e}");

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