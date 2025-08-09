using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] words = [];

            string word = string.Empty;

            bool isRun = true;

            foreach (char c in s)
            {
                if (c == '[')
                {
                    while (isRun)
                    {
                        if (c == ']')
                        {
                            isRun = false;
                        }

                        word += c;
                    }
                }
            }

            Console.WriteLine(word);
        }
    }
}