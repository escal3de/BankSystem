using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { -1, 5, 6, 3 };
            bool IsSuccess = FindMinMax(scores, out int min, out int max);

            Console.WriteLine($"Операция завершилась с результатом: {IsSuccess}. Min: {min}, Max: {max}");
        }

        static bool FindMinMax(int[] array, out int min, out int max)
        {
            max = array[0];
            min = array[0];

            if (array.Length == null || array.Length < 2)
            {
                max = 0;
                min = 0;
                return false;
            }

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }

                else if (array[i] > max)
                {
                    max = array[i];
                }

                if (array[i] < 0)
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