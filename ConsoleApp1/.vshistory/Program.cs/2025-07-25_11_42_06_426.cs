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

            while (true)
            {
                int daysInMonth = GetDaysInMonth(month, year);

                if (day <= daysInMonth)
                    break;

                day -= daysInMonth;
                month++;

                if (month > 12)
                {
                    month = 1;
                    year++;
                }
            }

            return $"{day}{separator}{month}{separator}{year}";

            static int GetDaysInMonth(int month, int year)
            {
                return month switch
                {
                    1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                    4 or 6 or 9 or 11 => 30,
                    2 => IsLeapYear(year) ? 29 : 28,
                    _ => throw new ArgumentOutOfRangeException(nameof(month)),
                };
            }

            static bool IsLeapYear(int year)
            {
                return (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);
            }
        }
    }
}