using System;
using System.Net;
using System.Threading;
using Framework.Core;
using Framework.Entity;

namespace Examples
{
    internal class Program
    {
        private static readonly Server server = new Server();

        private static void Main(string[] args)
        {
            if (args != null)
            {
                foreach (var a in args)
                {
                    Log.Debug(a);
                }
            }
            
            server.Start();
            server.Accept(new IPEndPoint(IPAddress.Parse("192.168.24.65"), 7788));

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

                EventSystem.current.Update(0.01f);
                server.Update();
            }
        }
    }
}