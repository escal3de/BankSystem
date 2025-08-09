using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            double c = 25;

            bool IsSuccess = ConvertTemperature(c, out double f, out double k);
            Console.WriteLine($"Температура перешла абсолютный 0 со значением {IsSuccess}. F: {f}, K: {k}"); ;
        }

        static bool ConvertTemperature(double c, out double f, out double k)
        {
            f = c + 273.15;
        }
    }
}