using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string seperator = Convert.ToChar(Console.ReadLine());

            string s1 = Console.ReadLine();
            string s2 = Console.ReadLine();
            string s3 = Console.ReadLine();

            Console.WriteLine("{0}{3}{1}{3}{2}", s1, s2, s3, seperator);
        }
    }
}