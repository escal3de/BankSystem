using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string separator = "";

            Console.WriteLine(JoinNotes(separator, "Eat", "sleep", "code", "repeat"));
        }

        static string JoinNotes(string separator, params string[] words)
        {
            string result = string.Empty;

            if (words.Length == 0) {
                result = string.Empty;
            }

            else
            {
                string lastWord = words[words.Length - 1];

                foreach (string word in words)
                {
                    if (word == lastWord)
                    {
                        result += word;
                    }

                    else result += word + separator;
                }
            }

            return result;
        }
    }
}