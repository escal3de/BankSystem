using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] ldown = Console.ReadLine().Split("");
            string[] lup = Console.ReadLine().Split("");

            Console.WriteLine(ldown[0]);

            string ldownHours = ldown[0] + ldown[1];
            string ldownMin = ldown[3] + ldown[4];

            int formula = ((24 - Convert.ToInt32(ldownHours)) * 60) - Convert.ToInt32(ldownMin);

            Console.WriteLine(formula);
        }
    }
}