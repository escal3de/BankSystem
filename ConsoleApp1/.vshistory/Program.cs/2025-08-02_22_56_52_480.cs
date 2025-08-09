using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string[] s = Console.ReadLine().Split();

                Console.WriteLine($"Добрый день, {s[0]}! Рады приветствовать вас в городе {название_города}!");
            }
        }
    }
}