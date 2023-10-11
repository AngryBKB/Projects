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
        }

        public Session Connect(EndPoint point)
        {
            var session = network.Connect(point);
            session.SetMessageSerializer(new MessageSerializer());
            session.SetMessageDispatcher(new MessageDispatcher());

            return session;
        }

        public void Update()
        {
            network.Update();
        }

        public void Close()
        {
            network.Dispose();
            exit = true;
        }
    }
}