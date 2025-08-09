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
                foreach (char x in s)
                {
                    if (c == x)
                    {
                        counter++;
                    }
                }
            }

            Console.WriteLine(counter);
        }
    }
}