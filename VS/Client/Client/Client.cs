using System.Net;
using Framework.Core;

namespace Examples
{
    public class Client
    {
        public bool exit;
        private Network network;
        
        public void Start()
        {
            exit = false;
            network = new Network(NetworkProtocol.Tcp)
            {
                serializer = new MessageSerializer(),
                dispatcher = new MessageDispatcher()
            };
            
            MessageTypeHelper.Init();
        }

        public Session Connect(EndPoint point)
        {
            var session = network.Connect(point);
            return session;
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