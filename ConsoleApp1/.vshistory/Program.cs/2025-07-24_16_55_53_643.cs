using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string palindrom = "level";
            bool IsSuccess = IsPalindrome(palindrom, out string revers);

            Console.WriteLine($"Строка палиндром? Ответ {IsSuccess}. Полученый результат: {revers}");
        }

        static bool IsPalindrome(string palindrom, out string revers)
        {

        }
    }
}