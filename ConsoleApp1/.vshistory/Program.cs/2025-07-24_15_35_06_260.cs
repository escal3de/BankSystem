using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            Divide(dividend, divisor, out int quotient, out int remainder);

            Console.WriteLine($"Результат деления: {quotient} Остаток от деления: {remainder}");
        }
        void Divide(int divid, int divis, out int quot, out int rem)
        {
            quot = divid / divis;
            rem = divid % divis;
        }
    }
}