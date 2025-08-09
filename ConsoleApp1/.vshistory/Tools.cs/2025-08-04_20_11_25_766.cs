using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Tools
    {
        public static bool userIsExists()
        {
            if (Command.users.Count != 0 && Command.ids.Count != 0 && Command.users.Count == Command.ids.Count)
            {
                return true;
            }

            return false;
        }

        public static void Help()
        {
            Console.Clear();

            Console.WriteLine("--- Help ---\n" +
                "create - create a user\n" +
                "all_users - show all users\n" +
                "remove_user - remove a user\n" +
                "clear - remove all users\n" +
                "add_money - add money to the user\n" +
                "remove_money - remove money to the user\n" +
                "help - this menu\n" +
                "\n" +
                "for continue press ENTER");
        }
    }

    internal class CharDistance
    {
        private static string Distance(string choice, string[] commands)
        {
            for (int i = 0; i < commands.Length; i++)
            {
                int counter = 0;
                double result = (counter - choice.Length) / choice.Length * 100;
                string command = commands[i];

                Console.WriteLine(counter);

                if (result > 60)
                {
                    return command;
                }

                for (int j = 0; j < command.Length; j++)
                {
                    for (int k = 0; k < choice.Length; k++)
                    {
                        if (choice[k] == command[j])
                        {
                            counter++;
                        }
                    }
                }
            }

            return string.Empty;
        }

        public static string ChoiceHandler(string choice, string[] commands)
        {
            if (Program.CharDistanceMode)
            {
                string word = Distance(choice, commands);

                return word;
            }

            else
            {
                return choice;
            }
        }
    }
}
