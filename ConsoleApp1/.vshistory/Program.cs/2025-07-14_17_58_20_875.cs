using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите время выключения (HH:MM):");
            string ldown = Console.ReadLine();

            Console.WriteLine("Введите время включения (HH:MM):");
            string lup = Console.ReadLine();

            // Проверка формата времени
            if (!IsValidTime(ldown) || !IsValidTime(lup))
            {
                Console.WriteLine("Ошибка: время должно быть в формате HH:MM");
                return;
            }

            TimeSpan timeOff = ParseTime(ldown);
            TimeSpan timeOn = ParseTime(lup);

            // Расчёт разницы времени
            TimeSpan diff;
            if (timeOn > timeOff)
            {
                diff = timeOn - timeOff;
            }
            else
            {
                diff = timeOn.Add(TimeSpan.FromHours(24)) - timeOff;
            }

            // Форматированный вывод
            string message = FormatAlarmMessage(diff);
            Console.WriteLine(message);
        }

        static bool IsValidTime(string time)
        {
            return time.Length == 5 &&
                   time[2] == ':' &&
                   int.TryParse(time.Substring(0, 2), out int h) &&
                   int.TryParse(time.Substring(3, 2), out int m) &&
                   h >= 0 && h < 24 &&
                   m >= 0 && m < 60;
        }

        static TimeSpan ParseTime(string time)
        {
            int hours = int.Parse(time.Substring(0, 2));
            int minutes = int.Parse(time.Substring(3, 2));
            return new TimeSpan(hours, minutes, 0);
        }

        static string FormatAlarmMessage(TimeSpan diff)
        {
            if (diff.TotalMinutes == 0)
                return "Будильник зазвонит сразу!";

            string hoursPart = "";
            string minutesPart = "";

            if (diff.Hours > 0)
            {
                hoursPart = $"{diff.Hours} {GetHourWord(diff.Hours)}";
            }

            if (diff.Minutes > 0)
            {
                minutesPart = $"{diff.Minutes} {GetMinuteWord(diff.Minutes)}";
            }

            if (!string.IsNullOrEmpty(hoursPart) && !string.IsNullOrEmpty(minutesPart))
                return $"Будильник зазвонит через {hoursPart} и {minutesPart}.";
            else if (!string.IsNullOrEmpty(hoursPart))
                return $"Будильник зазвонит через {hoursPart}.";
            else
                return $"Будильник зазвонит через {minutesPart}.";
        }

        static string GetHourWord(int hours)
        {
            if (hours % 10 == 1 && hours % 100 != 11) return "час";
            if (hours % 10 >= 2 && hours % 10 <= 4 && (hours % 100 < 10 || hours % 100 >= 20)) return "часа";
            return "часов";
        }

        static string GetMinuteWord(int minutes)
        {
            if (minutes % 10 == 1 && minutes % 100 != 11) return "минуту";
            if (minutes % 10 >= 2 && minutes % 10 <= 4 && (minutes % 100 < 10 || minutes % 100 >= 20)) return "минуты";
            return "минут";
        }
    }
}