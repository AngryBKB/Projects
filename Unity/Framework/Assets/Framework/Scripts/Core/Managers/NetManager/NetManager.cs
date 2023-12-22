using System.Net;
using Framework.ECS;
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

        private Entity net;

        public Session Connect()
        {
            CloseNet();

            net = new Entity(nameof(net));
            var network = net.AddComponent<NetworkComponent>();
            network.Setup(protocol);
            var session = network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            return session;
        }

        public void SetSerializerAndDispatcher(IMessageSerializer serializer, IMessageDispatcher dispatcher)
        {
            var network = net.GetComponent<NetworkComponent>();
            network.serializer = serializer;
            network.dispatcher = dispatcher;
        }

        public void Close()
        {
            CloseNet();
        }

        private void CloseNet()
        {
            if (net != null)
            {
                ObjectBase.Destroy(net);
                net = null;
            }
        }

        public override void Dispose()
        {
            CloseNet();
            base.Dispose();
        }
    }
}