using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            int counter = 0;

            foreach (char c in s)
            {
                char lastC = c;

                if (c == lastC)
                {
                    counter++;
                }
            }

            Console.WriteLine(counter);
        }
    }
}