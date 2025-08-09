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

        static string CreateRectangle(int width, int height = 0)
        {
            string result = string.Empty;

            if (height == 0)
            {
                result = $"Квадрат {width}x{width}";
            }

            else
            {
                result = $"Прямоугольник {width}x{height}";
            }

            return result; ;
        }
    }
}