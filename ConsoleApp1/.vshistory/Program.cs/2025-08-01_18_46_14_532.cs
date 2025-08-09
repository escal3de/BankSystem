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

                for (int j = 0; j < numbers[i].Length; j++)
                {
                    if (cleanNumber[j] == cleanNumber[0] || cleanNumber[j] == cleanNumber[2] || cleanNumber[j] == cleanNumber[3] || cleanNumber[j] == cleanNumber[4]
                         || cleanNumber[j] == cleanNumber[6] || cleanNumber[j] == cleanNumber[7] || cleanNumber[j] == cleanNumber[8]
                         || cleanNumber[j] == cleanNumber[10] || cleanNumber[j] == cleanNumber[11]
                         || cleanNumber[j] == cleanNumber[13] || cleanNumber[j] == cleanNumber[14])
                    {
                        result += cleanNumber[j];
                    }

                    else
                    {
                        result += "-";
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}