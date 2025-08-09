using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int number = 100;
            Console.WriteLine("Исходное значение переменной: " + number);
            // здесь вызовите вашу функцию
            Console.WriteLine("Измененное значение переменной: " + number);
        }

        static void NextEvenNumber(ref int number)
        {

        }
    }
}