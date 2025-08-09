using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>() { "Apple", "Banana", "apple" };
            FindIndexesOfProducts(value: "apple", list: list);
            FindIndexesOfProducts(value: "apple", list: list, ignoreRegister: true);
        }

        static void FindIndexesOfProducts(string value, List<string> list, bool ignoreRegister = false)
        {
            int[] result = new int[list.Count];

            for (int i = 0; i < list.Count; i++)
            {
                if (ignoreRegister)
                {
                    if (list[i].ToLower() == value.ToLower())
                    {
                        result.Append(i);
                    }
                }

                else
                {
                    if (list[i] == value)
                    {
                        result.Append(i);
                    }
                }
            }

            Console.WriteLine(string.Join(", ", result));
        }
    }
}