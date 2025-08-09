using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = "01234567891011121314151617";
            for (int i = 2; i < s.Length; i = i + 3)
            {
                Console.Write(s[i]);
            }
        }
    }
}