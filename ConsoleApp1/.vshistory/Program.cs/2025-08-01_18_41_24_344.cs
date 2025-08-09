using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] numbers = new string[n];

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
                    if (c == cleanNumber[0] || c == cleanNumber[2] || c == cleanNumber[3] || c == cleanNumber[4]
                         || c == cleanNumber[6] || c == cleanNumber[7] || c == cleanNumber[8]
                         || c == cleanNumber[10] || c == cleanNumber[11]
                         || c == cleanNumber[13] || c == cleanNumber[14])
                    {
                        result += c;
                    }

                    else
                    {
                        result += "-";
                    }
                }

                Console.WriteLine(result);
            }
        }
    }
}