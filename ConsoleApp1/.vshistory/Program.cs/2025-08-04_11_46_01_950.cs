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
                if (animations == "------")
                {
                    break;
                }

                Console.Write($"\r{animations}");
                animations += "-";
                Thread.Sleep(1000);
            }
        }
    }
}