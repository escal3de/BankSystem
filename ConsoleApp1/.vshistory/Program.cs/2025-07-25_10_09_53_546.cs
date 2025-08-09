using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 5.5;
            double b = 0;
            string separator = "/";

            Console.WriteLine(Calculate(a, b));
            Console.WriteLine(Calculate(a, b, separator));
        }

        static double Calculate(double a, double b, string operation = "+")
        {
            return operation switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => b == 0 ? b : a / b,
                _ => 0,
            };
        }
    }
}