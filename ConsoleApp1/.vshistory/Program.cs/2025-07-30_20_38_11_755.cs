using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            for (int i = 0; i < s.Length; i++)
            {
                int cnt = 0;

                for (int j = 0; j < s.Length; j++)
                {
                    if (s[i] == s[j])
                    {
                        cnt++;
                    }
                }

                if (cnt == 2)
                {
                    Console.WriteLine(s[i]);
                    return;
                }
            }
        }
    }
}