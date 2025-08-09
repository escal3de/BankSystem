using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Command
    {
        public static int global_id = 0;

        public static List<string> users = new List<string>();
        public static List<int> ids = new List<int>();
        public static List<int> money = new List<int>();

        public static void Create()
        {
            try
            {
                global_id++;

                Console.Write("Write username: ");
                string user = Console.ReadLine();

                users.Add(user);
                ids.Add(global_id);
                money.Add(0);

                Console.WriteLine($"Created user: name: {user}, id: {global_id}");
            }

            catch
            {
                Console.WriteLine("Write correct data");
            }
        }

        public static void ShowAllUsers()
        {
            if (Tools.userIsExists())
            {
                for (int i = 0; i < users.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. Name: {users[i]}, id: {ids[i]}, money: {money[i]}");
                }
            }

            else Console.WriteLine("Users not found");
        }

        public static void RemoveUser()
        {
            if (Tools.userIsExists())
            {
                Console.Write("Write a user: ");
                string user = Console.ReadLine();

                if (user == "--last")
                {
                    users.Remove(users.First());
                    ids.Remove(ids.First());

                    Console.WriteLine($"Last user {user} with id {ids.First()} has been removed (money: {money.First()})");
                }

                else
                {
                    Console.Write("Write a user ID: ");
                    int id = int.Parse(Console.ReadLine());

                    for (int i = 0; i < users.Count; i++)
                    {
                        if (user == users[i] && id == ids[i])
                        {
                            users.Remove(user);
                            ids.Remove(id);

                            Console.WriteLine($"User {user} with id {id} has been removed (money: {money[i]})");
                            break;
                        }

                        else Console.WriteLine("Users or id dont correct or not found");
                    }
                }
            }

            else Console.WriteLine("Users not found");
        }

        public static void Clear()
        {
            if (Tools.userIsExists())
            {
                for (int i = 0; i < users.Count;i++)
                {
                    users.Remove(users[i]);
                    ids.Remove(ids[i]);
                    money.Remove(money[i]);
                }
            }

            else Console.WriteLine("Users not found");
        }

        public static void AddMoney()
        {
            if (Tools.userIsExists())
            {
                Console.Write("Write a user: ");
                string user = Console.ReadLine();

                Console.Write("Write a user ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Write amount of money: ");
                int moneyForAdd = int.Parse(Console.ReadLine());

                for (int i = 0; i < users.Count; i++)
                {
                    if (user == users[i] && id == ids[i])
                    {
                        money[i] = moneyForAdd;
                        Console.WriteLine($"Successfully! Added money (amount: {moneyForAdd}) for user {user} with id {id}");
                        break;
                    }

                    else Console.WriteLine($"User {user} with {id} not found");
                }
            }

            else Console.WriteLine("Users not found");
        }

        public static void RemoveMoney()
        {
            if (Tools.userIsExists())
            {
                Console.Write("Write a user: ");
                string user = Console.ReadLine();

                Console.Write("Write a user ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Write amount of money for remove (if you write \"-1\", then everything will be removed): ");
                int moneyForRemove = int.Parse(Console.ReadLine());

                if (moneyForRemove == -1)
                {
                    for (int i = 0; i < users.Count; i++)
                    {
                        if (user == users[i] && id == ids[i])
                        {
                            money[i] = 0;
                            Console.WriteLine($"Successfully! Removed money (full amount: {money[i]}) for user {user} with id {id}");
                            break;
                        }
                    }
                }

                else
                {
                    for (int i = 0; i < users.Count; i++)
                    {
                        if (user == users[i] && id == ids[i])
                        {
                            money[i] -= moneyForRemove;
                            Console.WriteLine($"Successfully! Removed money (amount: {moneyForRemove}) for user {user} with id {id}");
                            break;
                        }
                    }
                }
            }

            else Console.WriteLine("Users not found");
        }
    }
}
