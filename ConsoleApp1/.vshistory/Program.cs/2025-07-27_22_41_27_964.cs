using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string s2 = Console.ReadLine();

            Console.WriteLine(char.ToLower(s[0]) == char.ToLower(s2[s2.Length - 1]) ? "YES" : "NO");
        }
    }
}