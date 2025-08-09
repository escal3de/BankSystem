using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int amount = int.Parse(Console.ReadLine());
            bool isSuccess = ResetProgress(ref levelProgress);

            Console.WriteLine($"Уровень игрока обнулён с результатом {isSuccess}. Теперь у игрока {levelProgress} уровень");
        }
    }
}