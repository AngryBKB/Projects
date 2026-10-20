using System;
using System.Net;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class Network : Entity, INetwork
    {
        public static Network current { get; private set; }
        
        private NetworkBase network;

        public NetTime netTime { get; private set; }

        public Network() : base(nameof(Network))
        {
            current = this;
            netTime = new NetTime();
        }
        
        public void Setup(NetworkProtocol protocol)
        {
            if (network != null)
            {
                throw new Exception("Network already setup!");
            }

            network = new ExampleNetworkImpl();
            network.Setup(protocol);
        }

        public ISession Connect(IPEndPoint point)
        {
            var session = network.Connect(point);
            return session as ISession;
        }

        public void Update(float deltaTime)
        {
            if (network != null)
            {
                network.Update();
            }
            
            netTime.Update(deltaTime);
        }

        public void Close()
        {
            if (network != null)
            {
                network.Close();
                network = null;
            }
        }
        
#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            if (network != null)
            {
                network.ToString(builder);
                builder.AppendFormat("\n\n");
            }
            
            if (netTime != null)
            {
                netTime.ToString(builder);
            }
        }
#endif
    }
}