using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] s = Console.ReadLine().Split();

            Console.WriteLine(char.IsUpper(s[0][0]) && char.IsUpper(s[1][1]) ? "YES" : "NO");
        }
    }
}