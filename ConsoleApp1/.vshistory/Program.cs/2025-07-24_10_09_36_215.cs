using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int age = 21;
            Console.WriteLine("Возраст перед инкрементом: " + age);
            int result = Increment(age);
            Console.WriteLine("Возраст в методе: " + result);
            Console.WriteLine("Возраст после инкремента: " + result);
        }

        static int Increment(int number)
        {
            number++;

            return number;
        }
    }
}