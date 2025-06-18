using System;
using System.Net;
using System.Threading;
using Framework.Logger;
using Framework.Network;

namespace Examples
{
    internal class Program
    {
        private static Session session;
        private static void Main()
        {
            MessageTypeHelper.Init();
            
            var thread = new Thread(Run);
            thread.Start();

            session = Game.instance.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7788));
            session.onConnect += OnConnect;

            while (true)
            {
                Thread.Sleep(10);
                
                if (Game.instance.exit)
                {
                    break;
                }

                Game.instance.Tick();
            }
        }

        private static async void OnConnect()
        {
            var c2s_login = new C2S_Login();
            c2s_login.account = "xyz";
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
                var line = Console.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }
                
                if (line.ToLower() == "exit")
                {
                    Game.instance.Close();
                    break;
                }

                //for (var i = 0; i < 5; i++)
                {
                    var c2s_input = new C2S_Input();
                    c2s_input.input = line;
                    session.Call(c2s_input, response =>
                    {
                    
                    });
                }
            }          
        } 
    }
}