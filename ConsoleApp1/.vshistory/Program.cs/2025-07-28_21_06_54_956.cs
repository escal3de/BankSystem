using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine().ToLower();

            int counter = 0;
            foreach (char c in s)
            {
                if (char.IsLower(c))
                {
                    counter++;
                }
            }

            Console.WriteLine(counter.);
        }
    }
}