using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            int n = 72;
            int[] numbers = { 43, 85, 34, 21, 90, 123, 4, 6 };
            FindMax(n, numbers);
        }

        static void FindMax(int n, params int[] numbers)
        {
            int max = int.MinValue;
            int min = int.MaxValue;

            foreach (int num in numbers)
            {
                if (num < min)
                {
                    min = num;
                }

                if (num > max && num < n)
                {
                    max = num;
                }

                else
                {
                    max = 0;
                }
            }

            Console.WriteLine(max);
        }
    }
}