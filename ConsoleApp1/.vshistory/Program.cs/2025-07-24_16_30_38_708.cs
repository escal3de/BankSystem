using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 1, 5, 6, 3 };
            bool IsSuccess = FindMinMax(scores, out int min, out int max);

            Console.WriteLine($"Операция завершилась с результатом: {IsSuccess}. Min: {min}, Max: {max}");

            static bool FindMinMax(int[] array, out int min, out int max)
            {
                max = 0;
                min = 0;

                if (array.Length >= 2)
                {
                    max = int.MaxValue();
                    min = array.Min();

                    return true;
                }

                else
                {
                    return false;
                }
            }
        }
    }
}