using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[,] array = new string[3, 5];

            for (int j = 0; j < 3; i++)
            {
                for (int i = 0; i < 3; i++)
                {
                    string[] s = Console.ReadLine().Split(" ");
                    args[i] = s[i];
                }
            }

            Console.WriteLine(array);
        }
    }
}