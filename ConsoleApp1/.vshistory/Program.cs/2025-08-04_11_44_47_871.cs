using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                string animations = "-";
                Console.Write($"\r{animations}");
                animations += "-";
                Thread.Sleep(1000);
            }
        }
    }
}