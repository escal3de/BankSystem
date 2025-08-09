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
                "Char Distance Mode - checking characters for inaccuracy (inaccurate comparison)\n" +
                "\n" +
                "for continue press ENTER");
        }
    }

    internal class CharDistance
    {
        public static string Distance(string input, string[] commands)
        {
            if (commands == null || commands.Length == 0)
                return string.Empty;

            string bestMatch = string.Empty;
            double highestSimilarity = 0;

            foreach (string command in commands)
            {
                double similarity = CalculateSimilarity(input, command);

                if (similarity > highestSimilarity)
                {
                    highestSimilarity = similarity;
                    bestMatch = command;
                }
            }

            return highestSimilarity > 0.6 ? bestMatch : string.Empty;
        }

        private static double CalculateSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2))
                return 0;

            int matches = 0;
            foreach (char c1 in s1)
            {
                foreach (char c2 in s2)
                {
                    if (char.ToLower(c1) == char.ToLower(c2))
                    {
                        matches++;
                        break;
                    }
                }
            }

            double maxLength = Math.Max(s1.Length, s2.Length);
            return matches / maxLength;
        }
    }
}
