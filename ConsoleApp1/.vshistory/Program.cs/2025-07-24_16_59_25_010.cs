using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string palindrom = "хакер в реках";
            bool IsSuccess = IsPalindrome(palindrom, out string revers);

            Console.WriteLine($"Строка палиндром? Ответ {IsSuccess}. Полученый результат: {revers}");
        }

        static bool IsPalindrome(string palindrom, out string revers)
        {
            revers = "";

            for (int i = palindrom.Length - 1; i >= 0; i--)
            {
                revers += palindrom[i];
            }

            if (palindrom == revers)
            {
                revers = "Это не палиндром";
                return true;
            }

            return false;
        }
    }
}