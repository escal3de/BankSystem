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

                amount = decimal.Parse(s[2]) * decimal.Parse(s[1]);
            }

            Console.WriteLine(amount);
        }
    }
}