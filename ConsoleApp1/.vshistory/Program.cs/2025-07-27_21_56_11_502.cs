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