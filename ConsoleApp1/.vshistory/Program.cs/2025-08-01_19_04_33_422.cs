using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] numbers = new string[n];
            string[] cleanNumbers = new string[n];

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

                cleanNumbers[i] = cleanNumber.Insert(1, "-").Insert(5, "-").Insert(9, "-").Insert(12, "-");
            }

            for (int i = 0; i < n; i++)
            {
                if (n == 1)
                {
                    Console.WriteLine("номер телефона: " + cleanNumbers[i]);
                }
                
                else Console.WriteLine(cleanNumbers[i]);
            }
        }
    }
}