using System;

namespace ConsoleApp1
{
    class Program
    {
        private static void Main(string[] args)
        {
            List<object> users = new List<object>();

            bool isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Choose a command: create, remove, clear, add, help, stop: ");
                string choice = Console.ReadLine();

                if (choice == "stop") isRun = false;
                else CommandCheck(choice);

                Thread.Sleep(1500);
            }
        }

        static void CommandCheck(string command)
        {
            switch (command)
            {
                case "create": break;
                case "remove": break;
                case "clear": break;
                case "add": break;
                case "help": break;
                default: Console.WriteLine("Command not found"); break;
            }
        }
    }
}