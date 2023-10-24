using System.Collections.Generic;
using System.Net;
using Framework.Core;

namespace Examples
{
    public class Server
    {
        public bool exit;
        private Network network;
        
        public void Start()
        {
            exit = false;
            network = new Network(NetworkProtocol.Tcp)
            {
                serializer = new MessageSerializer(),
                dispatcher = new MessageDispatcher(),
            };
            
            MessageTypeHelper.Init();
        }

        public void Accept(EndPoint endPoint)
        {
            network.Accept(endPoint);
        }

        public void Call(IMessage message)
        {
            // var sessions = new List<Session>();
            // network.GetSessions(sessions);
            // foreach (var session in sessions)
            // {
            //     session.Call(message);
            // }
            
            Players.Foreach(player =>
            {
                var net = player.GetComponent<NetComponent>();
                net.Call(message);
            });
        }
        
        public void Update()
        {
            network.Update();
        }

        public void Close()
        {
            if (network != null)
            {
                network.Dispose();
                network = null;
            }
            
            exit = true;
        }
    }
}