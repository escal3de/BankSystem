using System;

class Program
{
    static void Main()
    {
        string ldown = Console.ReadLine();
        string lup = Console.ReadLine();

        int downHours = int.Parse(ldown.Substring(0, 2));
        int downMins = int.Parse(ldown.Substring(3, 2));
        int upHours = int.Parse(lup.Substring(0, 2));
        int upMins = int.Parse(lup.Substring(3, 2));

        int downTotal = downHours * 60 + downMins;
        int upTotal = upHours * 60 + upMins;

        int diff;
        if (upTotal > downTotal)
        {
            diff = upTotal - downTotal;
        }
        else
        {
            diff = (1440 - downTotal) + upTotal;
        }

        int hours = diff / 60;
        int mins = diff % 60;

        if (hours == 0)
        {
            Console.WriteLine($"Будильник зазвонит через {mins} минут.");
        }
        else if (mins == 0)
        {
            Console.WriteLine($"Будильник зазвонит через {hours} час(часов).");
        }
        else
        {
            Console.WriteLine($"Будильник зазвонит через {hours} час(часов) и {mins} минут.");
        }
    }
}