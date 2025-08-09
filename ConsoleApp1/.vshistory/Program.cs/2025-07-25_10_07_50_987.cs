using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 5;
            int b = 0;
            string separator = "/";

            Console.WriteLine(Calculate(a, b));
            Console.WriteLine(Calculate(a, b, separator));
        }

        static double Calculate(int a, int b, string operation = "+")
        {
            return operation switch
            {
                "+" => (double)(a + b),
                "-" => (double)(a - b),
                "*" => (double)(a * b),
                "/" => b == 0 ? b : (double)(a / b),
                _ => 0,
            };
        }
    }
}