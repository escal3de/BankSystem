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

            int cnt = 0;
            if (s.IndexOf('.') != -1)
            {
                if (s.Substring(s.IndexOf('.')) != ".")
                {
                    foreach (char c in s)
                    {
                        if (!char.IsLetter(c))
                        {
                            cnt++;
                        }
                    }

                    if (cnt == 0)
                    {
                        result = s.Substring(0, findDot) + format; 
                    }

                    else
                    {
                        result = "Корректное расширение файла не найдено";
                    }
                }

                else
                {
                    result = "Корректное расширение файла не найдено";
                }
            }

            else
            {
                result = "Корректное расширение файла не найдено";
            }

            Console.WriteLine(result);
        }
    }
}