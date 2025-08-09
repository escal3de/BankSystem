using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            int counterUmn = 0;
            int counterPlus = 0;

            foreach (char c in s)
            {
                if (c == '+')
                {
                    counterPlus++;
                }

                if (c == '*')
                {
                    counterUmn++;
                }
            }

            Console.WriteLine($"Символ + встречается {counterPlus} раз");
            Console.WriteLine($"Символ * встречается {counterUmn} раз");
        }
    }
}