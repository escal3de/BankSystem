using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string word = string.Empty;

            string[] words = [];

            foreach (char c in s)
            {
                if (c == '[')
                {
                    while (true)
                    {
                        word += c;

                        if (c == ']')
                        {
                            words = word.Split(',');
                            break;
                        }
                    }
                }
            }

            for (int i = 0; i < words.Length; i++)
            {
                Console.Write(words[i] + ", ");
            }
        }
    }
}