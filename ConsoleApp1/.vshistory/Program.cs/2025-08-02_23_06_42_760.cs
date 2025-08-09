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

            string result = "Корректное расширение файла не найдено";

            int cnt = -1;
            if (s.IndexOf('.') != -1 && !string.IsNullOrEmpty(s))
            {
                if (s.Substring(s.IndexOf('.')) != ".")
                {
                    foreach (char c in s)
                    {
                        if (!char.IsLetter(c) && !char.IsDigit(c))
                        {
                            cnt++;
                        }
                    }

                    if (cnt == 0 && cnt != -1)
                    {
                        result = s.Substring(0, findDot) + format;
                    }
                }
            }

            Console.WriteLine(result);
        }
    }
}