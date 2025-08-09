using System;

namespace ConsoleApp1
{
    class Program
    {
        private static void Main(string[] args)
        {
            bool isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Choose a command: create, remove, clear, add, help, stop: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "create": break;
                    case "remove": break;
                    case "clear": break;
                    case "add": break;
                    case "help": break;
                    case "stop": isRun = false; break;
                }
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
                case "stop": isRun = false; break;
            }
        }
    }
}