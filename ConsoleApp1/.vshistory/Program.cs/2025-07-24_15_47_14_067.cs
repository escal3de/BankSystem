using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int levelProgress = 5;
            bool isSuccess = ResetProgress(ref levelProgress);

            Console.WriteLine($"Уровень игрока обнулён с результатом {isSuccess}. Теперь у игрока {levelProgress} уровень");
        }

        static void ResetProgress(ref int levelProgress)
        {
        }
    }
}