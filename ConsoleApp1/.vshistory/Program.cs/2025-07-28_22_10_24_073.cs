using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string format = Console.ReadLine();

            int findDot = s.LastIndexOf('.');

            Console.WriteLine(s.Substring(findDot) != string.Empty ? s.Substring(0, findDot) + format : "Корректное расширение файла не найдено");
        }
    }
}