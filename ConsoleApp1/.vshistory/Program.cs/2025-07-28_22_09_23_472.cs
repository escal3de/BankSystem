using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string format = Console.ReadLine();

            int findDot = s.LastIndexOf('.');

            Console.WriteLine(s.Substring(0, findDot) + format);
        }
    }
}