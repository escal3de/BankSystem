using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine("Исходное значение переменной: " + number);
            NextEvenNumber(ref number);
            Console.WriteLine("Измененное значение переменной: " + number);
        }

        static void NextEvenNumber(ref int number)
        {
            if (number % 2 == 0)
            {
                number += 2;
            }

            else
            {
                number++;
            }
        }
    }
}