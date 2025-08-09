using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string animations = "-";
            while (true)
            {
                if (animations == "-")
                {

                }
                Console.Write($"\r{animations}");
                animations += "-";
                Thread.Sleep(1000);
            }
        }
    }
}