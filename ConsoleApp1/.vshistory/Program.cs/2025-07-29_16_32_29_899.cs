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

            string result = string.Empty;

            if (s.Substring(s.IndexOf('.')) != "." && s.IndexOf('.') != -1)
            {
                result = s.Substring(0, findDot) + format;
            }

            else
            {
                result = "Корректное расширение файла не найдено";
            }

            Console.WriteLine(result);
        }
    }
}