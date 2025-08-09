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
            s.Substring(findDot);

            Console.WriteLine(s);
        }
    }
}