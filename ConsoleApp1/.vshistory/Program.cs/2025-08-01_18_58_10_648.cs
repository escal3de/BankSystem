using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] numbers = new string[n];
            char[] chars = new char[15];

            string result = string.Empty;

            for (int i = 0; i < n; i++)
            {
                numbers[i] = Console.ReadLine();
            }

            for (int i = 0; i < n; i++)
            {
                string cleanNumber = numbers[i]
                    .Replace(":", "")
                    .Replace("[]", "")
                    .Replace("-", "")
                    .Replace("()", "")
                    .Replace("|", "");

                for (int j = 0; j < n; j++)
                {
                    if (j == 0 || j == 2 || j == 3 || j == 4
                         || j == 6 || j == 7 || j == 8
                          || j == 10 || j == 11
                          || j == 14 || j == 15)
                    {
                        chars[j] = cleanNumber[j];
                    }

                    if (j == 1)
                    {
                        chars[j] = '-';
                    }
                }

                for (int k = 0; k < chars.Length; k++)
                {
                    Console.Write(chars[k]);
                }
            }
        }
    }
}