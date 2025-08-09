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
            string aa = s.Substring(s.IndexOf('.'));

            Console.Write(aa);

            Console.WriteLine(s.Substring(s.IndexOf('.')) != string.Empty ? s.Substring(0, findDot) + format : "Корректное расширение файла не найдено");
        }
    }
}