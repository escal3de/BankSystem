using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] words = [];

            string word = string.Empty.Replace("[]", "");

            foreach (char c in s)
            {
                if (c == '[')
                {
                    word += c;

                    if (c == ']')
                    {
                        break;
                    }
                }
            }

            Console.WriteLine(word);
        }
    }
}