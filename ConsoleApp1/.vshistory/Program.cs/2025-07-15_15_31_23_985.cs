using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            string[,] array = new string[n, n];

            for (int j = 0; j < n; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    string[] s = Console.ReadLine().Split(" ");
                    array[i, j] = s[j];
                }
            }

            string result = "YES";

            for (int j = 0; j < n; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (array[j, i] != array[i, j])
                    {
                        result = "NO";
                        break;
                    }
                }

                if (result == "NO")
                {
                    break;
                }
            }

            Console.WriteLine(result);
        }
    }
}