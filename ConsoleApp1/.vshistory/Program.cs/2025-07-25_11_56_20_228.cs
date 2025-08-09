using System;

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
        }
    }
}