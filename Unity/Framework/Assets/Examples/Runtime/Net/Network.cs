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
        
        private readonly Entity entity;
        private NetworkComponent networkComponent;

        public NetTime netTime { get; private set; }

        public Network() : base(nameof(Network))
        {
            current = this;
            
            entity = new Entity(this);
            netTime = new NetTime();
        }
        
        public void Setup(NetworkProtocol protocol)
        {
            if (networkComponent != null)
            {
                throw new Exception("Network already setup!");
            }
            
            networkComponent = entity.AddComponent<NetworkComponent>();
            networkComponent.Setup(protocol);
            
            SetSerializerAndDispatcher(new MessageSerializer(), new MessageDispatcher());
        }
        
        public void SetSerializerAndDispatcher(IMessageSerializer serializer, IMessageDispatcher dispatcher)
        {
            networkComponent.serializer = serializer;
            networkComponent.dispatcher = dispatcher;
        }

        public ISession Connect(IPEndPoint point)
        {
            var session = networkComponent.Connect(point);
            return session;
        }

        public void Update(float deltaTime)
        {
            netTime.Update(deltaTime);
        }

        public void Close()
        {
            if (networkComponent != null)
            {
                networkComponent.Close();
                Destroy(networkComponent);
                networkComponent = null;
            }
        }
    }
}