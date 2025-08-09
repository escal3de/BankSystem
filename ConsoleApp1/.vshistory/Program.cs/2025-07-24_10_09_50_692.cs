using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int age = 21;

            Console.WriteLine("Возраст перед инкрементом: " + age);
            Increment(ref age);
            Console.WriteLine("Возраст после инкремента: " + age);
        }

        static void Increment(ref int number)
        {
            number++;
            Console.WriteLine("Возраст в методе: " + number);
        }
    }
}