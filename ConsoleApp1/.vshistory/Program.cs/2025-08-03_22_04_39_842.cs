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

        static List<int> FindIndexesOfProducts(string value, List<string> list, bool ignoreRegister = false)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {

                }
            }

            return result;
        }
    }
}