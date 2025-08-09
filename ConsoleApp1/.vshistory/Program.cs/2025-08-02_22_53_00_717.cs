using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string format1 = string.Format("{0:0.00}", 25);
            string format2 = string.Format("{0:0.00}", 12345.3);
            string format3 = string.Format("{0:0.00}", 12345.32);
            string format4 = string.Format("{0:0.00}", 12345.325);

            Console.WriteLine("{0} {1} {2} {3}", format1, format2, format3, format4);

        }
    }
}