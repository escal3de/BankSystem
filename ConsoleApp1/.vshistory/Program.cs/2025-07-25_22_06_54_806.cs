using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string separator = ", ";

            Console.WriteLine(JoinNotes(separator, "Eat", "sleep", "code", "repeat"));
        }
    }
}