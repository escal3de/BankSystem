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

        static string JoinNotes(string separator, params string[] words)
        {
            foreach (string word in words)
            {

            }
        }
    }
}