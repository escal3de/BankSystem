using System; 

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();

            string word = string.Empty;
            string[] words = [];

            int[] firsts = [];
            int[] seconds = [];

            bool isRun = true;

            while (isRun)
            {
                foreach (char c in s)
                {
                    if (c == '[')
                    {
                        word += c;
                    }
                }

                words.Append(word);
            }

            Console.WriteLine(string.Join(", ", words));
        }
    }
}