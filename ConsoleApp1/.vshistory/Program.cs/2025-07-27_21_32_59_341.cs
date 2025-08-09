using System;

namespace ConsoleApp1
{
    class Progrram
    {
        static void Main(string[] args)
        {
            string message = "Привет";

            for (int i = 0; i < message.Length; i++)
            {
                Console.Write(message[i]);
                Thread.Sleep(300);
            }

            Console.Clear();

            for (int i = message.Length - 1; i >= 0; i--)
            {
                Console.Write(message[i]);
                Thread.Sleep(300);
            }
        }
    }
}