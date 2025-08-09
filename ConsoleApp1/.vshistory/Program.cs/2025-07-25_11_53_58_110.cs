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
            foreach (string people in peoples)
            {
                int counter = 1;

                Console.WriteLine($"{counter}. {people}");

                counter++;
            }
        }
    }
}