using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 1, 5, 6, 3 };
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

            foreach (int num in array)
            {
                if (num < 0)
                {
                    return false;
                }
            }

            foreach (int num in array)
            {

                if (num < min)
                {
                    min = num;
                }

                if (num > max)
                {
                    max = num;
                }
            }

            return true;
        }
    }
}