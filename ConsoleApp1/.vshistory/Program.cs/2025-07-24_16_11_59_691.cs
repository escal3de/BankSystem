using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int sides = 4;
            bool IsSuccess = IsEven(sides, out int rightSides);

            Console.WriteLine($"Фигура задана {sides} сторонами с результатом {IsSuccess}, фигура создана. У неё: {rightSides} стороны(он)");
        }

        static bool IsEven(int sides, out int rightSides)
        {
            if (sides >= 3 && sides % 2 == 0)
            {
                rightSides = sides;
                return true;
            }

            else
            {
                if (sides < 3)
                {
                    rightSides = 4;
                }

                else
                {
                    rightSides = sides + 1;
                }

                return false;
            }
        }
    }
}