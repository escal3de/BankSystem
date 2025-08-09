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
            day += 13;

            if (day > 31)
            {
                day -= 31;
                month += 1;
            }

            string result = $"{day}{separator}{month}{separator}{year}";

            return result;
        }

        static int GetDaysInMonth(int day, int month)
        {
            return month switch
            {

            }
        }

        static bool IsLeapYear(int year)
        {
            return (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);
        }
    }
}