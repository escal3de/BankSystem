using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            string server = "example.com";
            int port = 9000;
            int timeout = 60;

            Connect(server: server);
            Connect(server: server, port: port);
            Connect(server: server, port: port, timeout: timeout);
        }
    }
}