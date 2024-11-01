using System.Collections;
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

        public override IEnumerator Init()
        {
            net = new Entity(nameof(net));
            yield return base.Init();
        }

        public void Setup()
        {
            var network = net.AddComponent<NetworkComponent>();
            network.Setup(protocol);
        }

        public Session Connect()
        {
            var network = net.GetComponent<NetworkComponent>();
            var session = network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            return session;
        }

        public Session ConnectWith(string inIp, int inPort)
        {
            var network = net.GetComponent<NetworkComponent>();
            var session = network.Connect(new IPEndPoint(IPAddress.Parse(inIp), inPort));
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
            if (net != null)
            {
                var network = net.GetComponent<NetworkComponent>();
                if (network != null)
                {
                    network.Close();
                    ObjectBase.Destroy(network);
                }
            }
        }

        public override void Dispose()
        {
            Close();
            base.Dispose();
        }
    }
}