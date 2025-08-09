using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Choose a command: create, remove, clear, add, help, stop: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "create":
                        break;

                    case "remove":
                        break;

                    case "clear":
                        break;

                    case "add":
                        break;

                    case "help":
                        break;

                    case "stop":
                        isRun = false;
                        break;
                }
            }
        }
    }
}