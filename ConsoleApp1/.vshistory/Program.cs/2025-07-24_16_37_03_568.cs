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
                max = int.MinValue;
                min = int.MaxValue;

                if (array.Length == null || array.Length == 0;)
                {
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
                    }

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