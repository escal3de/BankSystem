using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine().ToLower();

            Console.WriteLine(s.IndexOf("хорош") != -1 ? "YES" : "NO");
        }
    }
}