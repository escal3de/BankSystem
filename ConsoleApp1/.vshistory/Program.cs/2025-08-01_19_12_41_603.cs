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

                foreach (char c in numbers[i])
                {
                    if (char.IsDigit(c))
                    {

                    }
                }

                cleanNumbers[i] = cleanNumber.Insert(1, "-").Insert(5, "-").Insert(9, "-").Insert(12, "-");
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(cleanNumbers[i]);
            }
        }
    }
}