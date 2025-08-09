using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int first = s.IndexOf('[');
            int second = s.IndexOf("]");
        }
    }
}