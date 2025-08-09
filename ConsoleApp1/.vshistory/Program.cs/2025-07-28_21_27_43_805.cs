using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            foreach (char c in s)
            {
                if (s.LastIndexOf(c) != -1 && s.IndexOf(c) != -1)
                {
                    Console.WriteLine(c);
                    break;
                }
            }
        }
    }
}