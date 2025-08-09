using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());

            decimal amount = 0m;

            for (int i = 0; i < n; i++)
            {
                string[] s = Console.ReadLine().Split('#');

                amount = s[2] * s[1];
            }
        }
    }
}