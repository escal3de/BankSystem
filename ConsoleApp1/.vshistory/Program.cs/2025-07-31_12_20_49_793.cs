using System;
using System.IO;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string filename = Console.ReadLine();
            string newExtension = Console.ReadLine();

            int lastDotIndex = filename.LastIndexOf('.');

            if (string.IsNullOrEmpty(newExtension))
            {
                Console.WriteLine("Корректное расширение файла не найдено");
                return;
            }

            if (lastDotIndex == -1 || lastDotIndex == filename.Length - 1)
            {
                Console.WriteLine("Корректное расширение файла не найдено");
                return;
            }

            if (!newExtension.StartsWith("."))
            {
                newExtension = "." + newExtension;
            }

            string newFilename = filename.Substring(0, lastDotIndex) + newExtension;
            Console.WriteLine(newFilename);
        }
    }
}