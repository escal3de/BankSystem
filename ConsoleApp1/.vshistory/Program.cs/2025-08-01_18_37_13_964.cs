using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] numbers = [];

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

                foreach (char c in cleanNumber)
                {
                    if (c == cleanNumber[0])
                    {
                        result += c;
                    }

                    if (c == cleanNumber[2] || c == cleanNumber[3] || c == cleanNumber[4])
                    {
                        result += c;
                    }

                    else
                    {
                        result += "-";
                    }
                }
            }
        }
    }
}