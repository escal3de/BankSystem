using System;

namespace ConsoleApp1
{
    public class Program
    {
        public static bool LevenshteinDistanceMode = false;
        public static string[] commands = ["create", "all_users", "remove_user", "clear", "add_money", "remove_money", "help"];
        private static void Main(string[] args)
        {
            bool isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Turn on Levenshtein Distance Mode? (Y | N): ");

                string turnOn = Console.ReadLine().ToLower();

                switch (turnOn)
                {
                    case "y": LevenshteinDistanceMode = true; isRun = false; break;
                    case "n": LevenshteinDistanceMode = false; isRun = false; break;
                    default: Console.WriteLine("Uncorrect choice. Try again."); break;
                }

                Console.WriteLine("for continue press ENTER");
                Console.ReadKey();
            }

            isRun = true;

            while (isRun)
            {
                Console.Clear();

                Console.Write("Choose a command: create, all_users, remove_user, clear, add_money, remove_money, help, stop: ");
                string choice = Console.ReadLine().ToLower();
                string result = CharDistance.ChoiceHandler(choice).ToLower();

                if (choice == "stop") isRun = false;
                else CommandCheck(choice);

                Console.ReadKey();
            }
        }

        static void CommandCheck(string command)
        {
            switch (command)
            {
                case "create": Command.Create(); break;
                case "all_users": Command.ShowAllUsers(); break;
                case "remove_user": Command.RemoveUser(); break;
                case "clear": Command.Clear(); break;
                case "add_money": Command.AddMoney(); break;
                case "remove_money": Command.RemoveMoney(); break;
                case "help": Tools.Help(); break;
                default: Console.WriteLine("Command not found"); break;
            }
        }
    }
}