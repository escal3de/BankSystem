using System;

namespace ConsoleApp1
{
    public class Program
    {
        private static void Main(string[] args)
        {

            bool isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Choose a command: create, all_users, remove, clear, add, help, stop: ");
                string choice = Console.ReadLine().ToLower();

                if (choice == "stop") isRun = false;
                else CommandCheck(choice);

                Thread.Sleep(1500);
            }
        }

        static void CommandCheck(string command)
        {
            switch (command)
            {
                case "create": Command.Command_Create(); break;
                case "all_users": Command.ShowAllUsers(); break;
                case "remove": break;
                case "clear": break;
                case "add": break;
                case "help": break;
                default: Console.WriteLine("Command not found"); break;
            }
        }
    }
}