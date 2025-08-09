using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] s = Console.ReadLine().Split();

            int n = Convert.ToInt32(s[0]);
            int m = Convert.ToInt32(s[1]);

            int[,] colorNumbers = new int[n, m];

            string[] colors = ["C", "M", "Y", "W", "G", "B"];

            for (int i = 0; i < n; i++)
            {
                string[] color = Console.ReadLine().Split();


            }
        }
    }
}