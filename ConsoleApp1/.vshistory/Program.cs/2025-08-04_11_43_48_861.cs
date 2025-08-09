using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("\r{0:Текущее время: hh:mm:ss}", DateTime.Now);
            }
        }
    }
}