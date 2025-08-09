using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            int n = 3;
            string[] names = { "Игорь Кузнецов", "Елена Соколова", "Максим Петров" };
            AddNumbers(names);
        }

        static void AddNumbers(params string[] peoples)
        {
            for (int i = 1; i < peoples.Length + 1; i++)
            {
                Console.WriteLine($"{i}. {peoples[i]}");
            }
        }
    }
}