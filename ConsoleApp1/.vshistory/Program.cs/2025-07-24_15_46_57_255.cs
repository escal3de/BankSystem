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

        static void SwapSpeeds(ref double enemySpeed, ref double playerSpeed)
        {
            double newEnemySpeed = enemySpeed;
            double newPlayerSpeed = playerSpeed;

            playerSpeed = newEnemySpeed;
            enemySpeed = newPlayerSpeed;
        }
    }
}