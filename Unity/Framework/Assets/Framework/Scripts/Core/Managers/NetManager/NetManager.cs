using System.Net;
using UnityEngine;

namespace Framework.Core
{
    public class NetManager : Manager
    {
        [SerializeField]
        private string ip = "127.0.0.1";
        
        [SerializeField]
        private int port = 7788;

        [SerializeField]
        private NetworkProtocol protocol = NetworkProtocol.Tcp;

        private Network network;

        public Session Connect()
        {
            NetDispose();
            
            network = new Network(protocol);
            var session = network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            return session;
        }
        
        public void SetSerializerAndDispatcher(IMessageSerializer serializer, IMessageDispatcher dispatcher)
        {
            network.serializer = serializer;
            network.dispatcher = dispatcher;
        }

        protected override void Update()
        {
            if (network != null)
            {
                network.Update();
            }
        }

        private void NetDispose()
        {
            if (network != null)
            {
                network.Dispose();
                network = null;
            }
        }

        public override void Dispose()
        {
            NetDispose();
            base.Dispose();
        }
    }
}