using System;
using System.Net;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Network;

namespace Examples
{
    public class Network : Entity, INetwork
    {
        public static Network current { get; private set; }
        
        private NetworkImpl networkImpl;

        public NetTime netTime { get; private set; }

        public Network() : base(nameof(Network))
        {
            current = this;
            netTime = new NetTime();
        }
        
        public void Setup(NetworkProtocol protocol)
        {
            if (networkImpl != null)
            {
                throw new Exception("Network already setup!");
            }

            networkImpl = new NetworkImpl();
            networkImpl.onCreateNewSession += channel => new Session(networkImpl, channel, this);
            networkImpl.onSessionDestroy += Destroy;
            
            networkImpl.Setup(protocol);
            
            SetSerializerAndDispatcher(new MessageSerializer(), new MessageDispatcher());
        }
        
        public void SetSerializerAndDispatcher(IMessageSerializer serializer, IMessageDispatcher dispatcher)
        {
            networkImpl.serializer = serializer;
            networkImpl.dispatcher = dispatcher;
        }

        public ISession Connect(IPEndPoint point)
        {
            var session = networkImpl.Connect(point);
            return session;
        }

        public void Update(float deltaTime)
        {
            networkImpl.Update();
            netTime.Update(deltaTime);
        }

        public void Close()
        {
            if (networkImpl != null)
            {
                networkImpl.Close();
                networkImpl = null;
            }
        }
    }
}