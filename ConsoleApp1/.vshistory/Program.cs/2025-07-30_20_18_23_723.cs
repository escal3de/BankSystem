using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string result = string.Empty;

            foreach (char c in s)
            {
                if (c == '[')
                {
                    while (c != ']')
                    {
                        result += c;
                    }
                }
            }
        }
    }
}