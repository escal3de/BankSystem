using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { -1, 2, 5, 8 };
            bool IsSuccess = FindMinMax(scores, out int min, out int max);

            Console.WriteLine($"Операция завершилась с результатом: {IsSuccess}. Min: {min}, Max: {max}");

            static bool FindMinMax(int[] array, out int min, out int max)
            {
                max = 0;
                min = 0;

                if (array.Length == null || array.Length < 2)
                {
                    return false;
                }

                for (int i = 0; i < array.Length; i++)
                {
                    int num = array[i];

                    if (num < min)
                    {
                        min = num;
                    }

                    if (num > max)
                    {
                        max = num;
                    }

                    if (num < 0)
                    {
                        max = 0;
                        min = 0;
                        return false;
                    }
                }

                return true;
            }
        }
    }
}