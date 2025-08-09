using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int distance = 10;
            int discount = 50;

            Console.WriteLine(CalculateDelivery(distance: distance));
            Console.WriteLine(CalculateDelivery(distance: distance, discount: discount));
        }

        static double CalculateDelivery(double distance, double discount = 0)
        {
            return discount == 0 ? distance * 20 : distance * 20 * (1 - (discount / 100));
        }
    }
}