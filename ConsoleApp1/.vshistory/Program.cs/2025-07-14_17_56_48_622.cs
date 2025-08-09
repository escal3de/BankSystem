using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string ldown = Console.ReadLine();
            string lup = Console.ReadLine();

            string ldownHours = ldown[0].ToString() + ldown[1].ToString();
            string ldownMin = ldown[3].ToString() + ldown[4].ToString();

            string lupHours = lup[0].ToString() + lup[1].ToString();
            string lupMin = lup[3].ToString() + lup[4].ToString();

            int formula1 = ((24 - Convert.ToInt32(ldownHours)) * 60) - Convert.ToInt32(ldownMin);
            int formula2 = Convert.ToInt32(lupHours) * 60;
            int hours = (formula1 + formula2) / 60;
            int min = (formula1 + formula2) % 60;

            Console.WriteLine(formula1);
            Console.WriteLine(formula2);
            Console.WriteLine(hours);
            Console.WriteLine(min);

            if (hours == 0)
            {
                Console.WriteLine($"Будильник зазвонит через {min} минут.");
            }

            if (min == 0)
            {
                Console.WriteLine($"Будильник зазвонит через {hours} час(часов).");
            }

            else
            {
                Console.WriteLine($"Будильник зазвонит через {hours} час(часов) и {min} минут.");
            }
        }
    }
}