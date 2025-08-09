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

            int index1 = int.Parse(Console.ReadLine());
            int index2 = int.Parse(Console.ReadLine());

            SwapBooks(ref index1, ref index2, books);

            for (int i = 0; i < n; i++)
            {
                Console.Write(books[i] + " ");
            }
        }

        static void SwapBooks(ref int index1, ref int index2, string[] array)
        {
            string tempBook1 = array[index1];
            string tempBook2 = array[index2];

            array[index1] = tempBook2;
            array[index2] = tempBook1;
        }
    }
}