using System;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string format = "Иосиф:Яблочный спас";
            if (SplitNameAndHoliday(format, out string name, out string holiday))
            {
                Console.WriteLine($"{name} поздравляю тебя с праздником под названием: {holiday}");
            }
            else
            {
                Console.WriteLine("Неверный формат праздника");
            }
        }

        static bool SplitNameAndHoliday(string format, out string name, out string holiday)
        {
            try
            {
                string[] array = format.Split(':');
                name = array[0];
                holiday = array[1];
                return true;
            }

            catch
            {
                return false;
            }
        }
    }
}