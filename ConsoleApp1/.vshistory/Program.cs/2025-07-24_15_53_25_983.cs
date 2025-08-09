using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            string[] books = new string[n];

            for (int i = 0; i < n; i++)
            {
                string book = Console.ReadLine();
                books[i] = book;
            }
        }

        static void SwapBooks(ref int index1, ref int index2)
        {

        }
    }
}