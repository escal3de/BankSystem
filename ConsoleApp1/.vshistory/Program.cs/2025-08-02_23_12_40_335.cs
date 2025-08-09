using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string filename = Console.ReadLine();
            string newExtension = Console.ReadLine();

            string result = "Корректное расширение файла не найдено";

            // Проверяем, что новое расширение не пустое и начинается с точки
            if (string.IsNullOrEmpty(newExtension)
            {
                Console.WriteLine(result);
                return;
            }

            if (!newExtension.StartsWith("."))
            {
                newExtension = "." + newExtension;
            }

            int lastDotIndex = filename.LastIndexOf('.');

            if (lastDotIndex > 0 && lastDotIndex < filename.Length - 1)
            {
                string currentExtension = filename.Substring(lastDotIndex);

                bool isValidExtension = true;
                for (int i = 1; i < currentExtension.Length; i++)
                {
                    if (!char.IsLetterOrDigit(currentExtension[i]))
                    {
                        isValidExtension = false;
                        break;
                    }
                }

                if (isValidExtension)
                {
                    result = filename.Substring(0, lastDotIndex) + newExtension;
                }
            }

            Console.WriteLine(result);
        }
    }
}