using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string s = (Console.ReadLine().ToLower());
                char firstLetter = s[0];
                char lastLetter = s[s.Length - 1];


            }
        }
    }
}