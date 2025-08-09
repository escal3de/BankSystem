using System;

namespace ConsoleApp1
{
    class Program
    {
        static void IncreaseArrayValues(ref int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] += 2;
            }
        }

        static void Main(string[] args)
        {

            int[] numbers = { 1, 2, 3, 4, 5 };
            IncreaseArrayValues(ref numbers);
            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}