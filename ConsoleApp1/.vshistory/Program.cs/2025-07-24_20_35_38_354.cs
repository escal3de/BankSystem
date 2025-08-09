using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {​
            SendNotification(message: "Новое сообщение");
            SendNotification(message: "Новое сообщение", sound: "ping");
            SendNotification(message: "Важно!", isUrgent: true);
            SendNotification(message: "Важно!", "ping", isUrgent: true);
        }

        static void SendNotification(
            string message, 
            string sound = "default", 
            bool isUrgent = false
        )
        {

        }
    }
}