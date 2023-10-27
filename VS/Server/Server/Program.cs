using System;
using System.Diagnostics;
using System.Net;
using System.Threading;
using CommandLine;
using Framework.Entity;

namespace Examples
{
    internal class Program
    {
        private static readonly Server server = new Server();

        private static void Main(string[] args)
        {
            Options options = null;
            Parser.Default.ParseArguments<Options>(args)
                .WithNotParsed(err => throw new Exception(err.ToString()))
                .WithParsed(o => options = o);
            
            server.Start();
            server.Accept(new IPEndPoint(IPAddress.Parse(options.ip), options.port));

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
                if (server.exit)
                {
                    break;
                }

                Thread.Sleep(1);

                EventSystem.current.Update(0.001f);
                server.Update();
            }
        }
    }
}