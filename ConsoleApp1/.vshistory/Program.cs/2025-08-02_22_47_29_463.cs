using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            char seperator = Convert.ToChar(Console.ReadLine());

            string s1 = Console.ReadLine();
            string s2 = Console.ReadLine();
            string s3 = Console.ReadLine();

            Console.WriteLine("", s1, s2, s3, seperator);
        }
    }
}