using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string operation = "+";

            bool IsSuccess = TryCalculateTotal(result: out double result, operation: operation, 3, 5.5, 7.1, 7.78, 19);

            if (IsSuccess) Console.WriteLine(result);
            else
            {
                Console.WriteLine("Невозможно выполнить операцию");
            }
        }

        static bool TryCalculateTotal(out double result, string operation, params double[] numbers)
        {
            result = 0;

            if (numbers == null || numbers.Length < 2)
            {
                return false;
            }

            switch (operation)
            {
                case "+":
                    result = 0;
                    foreach (var number in numbers)
                    {
                        result += number;
                    }
                    return true;

                case "-":
                    result = numbers[0];
                    for (int i = 1; i < numbers.Length; i++)
                    {
                        result -= numbers[i];
                    }
                    return true;

                case "*":
                    result = 1;
                    foreach (var number in numbers)
                    {
                        result *= number;
                    }
                    return true;

                case "/":
                    result = numbers[0];
                    for (int i = 1; i < numbers.Length; i++)
                    {
                        if (numbers[i] == 0)
                        {
                            result = 0;
                            return false;
                        }
                        result /= numbers[i];
                    }
                    return true;

                default:
                    return false;
            }
        }
    }
}