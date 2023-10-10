using System;
using System.Net;
using System.Threading;
using Framework.Core;

namespace Examples
{
    internal class Program
    {
        private static readonly Server server = new Server();
        private static Service service;

        private static void Main()
        {
            server.Start();
            service = server.Accept(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7788));

            var thread = new Thread(Run);
            thread.Start();
            
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }
                
                if (line.ToLower() == "exit")
                {
                    server.Close();
                    break;
                }

                var s_input = new S_Input();
                s_input.input = line;
                server.Call(s_input);
            }
        }

        private static void Run()
        {
            while (true)
            {
                Thread.Sleep(10);

                if (server.exit)
                {
                    break;
                }
                
                server.Update();
            }
        }
    }
}