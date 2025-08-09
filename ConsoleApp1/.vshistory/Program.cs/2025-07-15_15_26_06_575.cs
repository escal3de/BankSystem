using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[,] array = new string[3, 5];

            for (int j = 0; j < 3; j++)
            {
                for (int i = 0; i < 3; i++)
                {
                    string[] s = Console.ReadLine().Split(" ");
                    array[i, j] = s[i];
                }
            }

            string result = "NO";

            for (int j = 0; j < 3; j++)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (array[i, j] == array[j, i])
                    {
                        result = "YES";
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}