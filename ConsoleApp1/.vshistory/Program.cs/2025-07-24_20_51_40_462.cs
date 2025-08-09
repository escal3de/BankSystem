using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int width = 5;
            int height = 4;

            Console.WriteLine(CreateRectangle(width));
            Console.WriteLine(CreateRectangle(width, height));
        }

        static string CreateRectangle(int width, int height = -1)
        {
            if (height == -1)
            {
                if (width <= 0)
                    return "Неверный формат";

                return $"Квадрат {width}x{width}";
            }

            else
            {
                if (width <= 0 || height <= 0)
                    return "Неверный формат";

                else if (width == height)
                    return $"Квадрат {width}x{width}";

                else return $"Прямоугольник {width}x{height}";
            }
        }
    }
}