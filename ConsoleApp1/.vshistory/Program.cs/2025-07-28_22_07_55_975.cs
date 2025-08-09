using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string format = Console.ReadLine();

            int findDot = s.IndexOf('.');

            Console.WriteLine(s.Substring(findDot););
        }
    }
}