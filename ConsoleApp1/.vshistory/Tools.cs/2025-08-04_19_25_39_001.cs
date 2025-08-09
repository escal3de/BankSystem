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

    internal class LivensteinDistance
    {
        public static int Compute(string first, string second)
        {
            if (first.Length == 0)
            {
                return second.Length;
            }

            if (second.Length == 0)
            {
                return first.Length;
            }

            var d = new int[first.Length + 1, second.Length + 1];
            for (var i = 0;
                i <= first.Length;
                i++)
            {
                d[i, 0] = i;
            }

            for (var j = 0;
                j <= second.Length;
                j++)
            {
                d[0, j] = j;
            }

            for (var i = 1;
                i <= first.Length;
                i++)
            {
                for (var j = 1;
                    j <= second.Length;
                    j++)
                {
                    var cost = (second[j - 1] == first[i - 1]) ? 0 : 1;
                    d[i, j] = Min(d[i - 1, j] + 1, d[i, j - 1] + 1, d[i - 1, j - 1] + cost);
                }
            }

            return d[first.Length, second.Length];
        }

        private static int Min(int e1, int e2, int e3) =>
            Math.Min(Math.Min(e1, e2), e3);

        public static string ReadLineHandler(string choice)
        {
            if (Program.LevenshteinDistanceMode)
            {
                return
            }
        }
    }
}
