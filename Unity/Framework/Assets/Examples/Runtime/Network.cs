using System.Net;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Network;

namespace Examples
{
    public class Network : Entity, INetwork
    {
        private readonly Entity entity = new Entity();
        private NetworkComponent networkComponent;
        
        public void Setup(NetworkProtocol protocol)
        {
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