using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] words = new string[n];

            for (int i = 0; i < n; i++)
            {
                words[i] = (Console.ReadLine().ToLower());
            }

            int counter = 0;

            while (true)
            {
                if (words.Length < 2) break;

                else
                {
                    for (int i = 0; i < n - 1; i++)
                    {
                        string first = words[i];
                        string second = words[i + 1];

                        if (first[first.Length - 1] == second[0])
                        {
                            counter++;
                        }

                        else break;
                    }

                    break;
                }
            }

            Console.WriteLine(isEven(counter) ? "Маша" : "Паша");
            Console.WriteLine($"Counter = {counter}");
        }

        static bool isEven(int number)
        {
            return number % 2 == 0;
        }
    }
}