using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int age = 21;
            Console.WriteLine("Возраст перед инкрементом" + age);
        }

        static void Increment(ref int age)
        {
            age++;
            Console.WriteLine("Возраст в методе: " + age);
        }
    }
}