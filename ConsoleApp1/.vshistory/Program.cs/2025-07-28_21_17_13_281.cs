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
                for (int j = 0; j < s.Length; j++)
                {
                    if (s[i] == s[j])
                    {
                        result += s[j];
                        i = s.Length;
                        break;
                    }
                }
            }

            Console.WriteLine(result != string.Empty ? result : "-1");
        }
    }
}