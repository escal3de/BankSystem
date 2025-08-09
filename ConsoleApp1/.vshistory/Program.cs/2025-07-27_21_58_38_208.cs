using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            int counter = 0;

            for (int i = 0; i < s.Length; i++)
            {
                for (int j = 1; j <= s.Length - 1; j++)
                {
                    if (s[i] == s[j])
                    {
                        counter++;
                    }
                }
            }

            Console.WriteLine(counter);
        }
    }
}