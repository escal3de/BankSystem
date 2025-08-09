using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int day = 25;
            int month = 10;
            int year = 1917;

            Console.WriteLine(FormatDate(ref day, ref month, ref year));

            string separator = "-";

            Console.WriteLine(FormatDate(ref day, ref month, ref year, separator));

            Console.WriteLine($"Даты переведены на современный календарь. Год: {year}, месяц: {month}, день: {day}");
        }

        static string FormatDate(ref int day, ref int month, ref int year, string separator = "/")
        {
            int newDay = 0;

            if (day > 31)
            {
                day += 13;
                newDay = 31 - day;
                month += 1;
            }

            day = newDay;

            string result = $"{Math.Abs(newDay)}{separator}{month}{separator}{year}";

            return result;
        }
    }
}