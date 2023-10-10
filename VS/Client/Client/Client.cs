using System.Net;
using Framework.Core;

namespace Examples
{
    public class Client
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
            return new ClientSession(service, channelId);
        }

        public Session Connect(EndPoint point)
        {
            return network.Connect(point);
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