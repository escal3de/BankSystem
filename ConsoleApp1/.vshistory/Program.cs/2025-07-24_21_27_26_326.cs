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

        static int GetDaysInMonth(int month, int year)
        {
            return month switch
            {
                1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                4 or 6 or 9 or 11 => 30,
                2 => IsLeapYear(year) ? 28 : 29,
                _ => throw new ArgumentOutOfRangeException(nameof(month)),
            };
        }

        static bool IsLeapYear(int year)
        {
            return (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);
        }
    }
}