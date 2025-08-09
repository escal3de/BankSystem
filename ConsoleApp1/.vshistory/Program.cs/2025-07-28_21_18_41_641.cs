using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string result = string.Empty;

            for (int i = 0; i < s.Length; i++)
            {
                if (result != string.Empty) break;

                for (int j = 0; j < s.Length; j++)
                {
                    if (s[i] == s[j])
                    {
                        result += s[j];
                        break;
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}