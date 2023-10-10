using System;
using System.Net;
using System.Threading;
using Framework.Core;

namespace Examples
{
    internal class Program
    {
        private static readonly Client client = new Client();
        private static Session session;
        
        private static void Main()
        {
            client.Start();
            session =  client.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7788));
            
            session.onConnect += OnConnect;
            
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
                    client.Close();
                    break;
                }

                for (var i = 0; i < 100; i++)
                {
                    var c2s_input = new C2S_Input();
                    c2s_input.input = i.ToString();
                    session.Call(c2s_input, response =>
                    {
                    
                    });
                }
            }
        }

        private static async void OnConnect()
        {
            var c2s_login = new C2S_Login();
            c2s_login.account = "abc";
            c2s_login.password = "123";

            // session.Call(c2s_login, response =>
            // {
            //     
            // });
            var response = await session.Call(c2s_login) as S2C_Login;
            Log.Debug("xyz");
        }

        private static void Run()
        {
            while (true)
            {
                Thread.Sleep(10);
                
                if (client.exit)
                {
                    break;
                }

                client.Update();
            }          
        } 
    }
}