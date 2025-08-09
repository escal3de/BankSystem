using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            int bigLetterCounter = 0;
            int smallLetterCounter = 0;

            foreach (char c in s)
            {
                if (char.IsLower(c)) smallLetterCounter++;
                if (char.IsUpper(c)) bigLetterCounter++;
            }

            Console.WriteLine(bigLetterCounter > smallLetterCounter 
                ? s.ToUpper() 
                : bigLetterCounter < smallLetterCounter ? s.ToLower() : s.ToLower());
        }
    }
}