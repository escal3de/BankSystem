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

            static bool FindMinMax(int[] array, out int min, out int max)
            {
                max = 0;
                min = 0;

                if (array.Length >= 2)
                {
                    for (int i = 0; i < array.Length; i++)
                    {
                        for (int j = 0; j < array.Length; j++)
                        {
                            if (array[i] > array[i])
                            {
                                min = array[i];
                            }

                            else
                            {
                                max = array[j];
                            }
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