using System.Collections.Generic;
using System.Net;
using Framework.Core;

namespace Examples
{
    public class Server
    {
        public bool exit;
        private readonly Network network = new Network(NetworkProtocol.Tcp);
        
        public void Start()
        {
            exit = false;
            MessageTypeHelper.Init();
            network.onCreateSession += OnCreateSession;
        }

        private static Session OnCreateSession(Service service, int channelId)
        {
            return new ServerSession(service, channelId);
        }

        public Service Accept(EndPoint endPoint)
        {
            return network.Accept(endPoint);
        }

        public void Call(IMessage message)
        {
            var sessions = new List<Session>();
            network.GetSessions(sessions);
            foreach (var session in sessions)
            {
                session.Call(message);
            }
        }
        
        public void Update()
        {
            network.Update();
        }

        public void Close()
        {
            network.onCreateSession -= OnCreateSession;
            network.Dispose();
            exit = true;
        }
    }
}