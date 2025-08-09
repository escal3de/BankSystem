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
            int amountDay = 28;
            
            switch (month)
            {
                case 01: case 03: case 05:
                case 07: case 08: case 10:
                case 12: amountDay = 31; break;

                case 04: case 06: case 09: case 11: amountDay = 30; break;

                case 02: 
                    if (!(year % 4 == 0) && (year % 100 != 0 || year % 400 == 0)) // проверка на високосный год
                    {
                        amountDay = 29;
                    }
                    break;
            }

            day += 13;

            if (day > amountDay)
            {
                day -= amountDay;
                month += 1;
            }

            string result = $"{day}{separator}{month}{separator}{year}";

            return result;
        }

        public static bool IsLeapYear(int year)
        {
            return (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);
        }
    }
}