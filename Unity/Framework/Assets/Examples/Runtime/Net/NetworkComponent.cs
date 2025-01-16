using System.Net;
using Framework.ECS;
using Framework.Core.Game;
using Framework.Network;

namespace Examples
{
    public class NetworkComponent : ComponentBase, ILateUpdateSystem, IDestroySystem
    {
        private readonly NetworkImpl network = new NetworkImpl();

        public IMessageSerializer serializer
        {
            get
            {
                return network.serializer;
            }
            set
            {
                network.serializer = value;
            }
        }

        public IMessageDispatcher dispatcher
        {
            get
            {
                return network.dispatcher;
            }
            set
            {
                network.dispatcher = value;
            }
        }

        public NetworkComponent()
        {
            network.onCreateNewSession += channel => new Session(network, channel, entity);
        }

        public void Setup(NetworkProtocol protocol)
        {
            network.Setup(protocol);
        }

        public void Accept(EndPoint point)
        {
            network.Accept(point);
        }

        public Session Connect(EndPoint point)
        {
            return network.Connect(point);
        }

        public void ForceUpdate()
        {
            network.Update();
        }

        public void LateUpdate()
        {
            network.Update();
        }

        public void Send(int channelId, IRequest request)
        {
            network.Send(channelId, request);
        }

        public void Send(int channelId, IMessage message)
        {
            network.Send(channelId, message);
        }
        
        public void Send(int channelId, IResponse response)
        {
           network.Send(channelId, response);
        }

        public void CloseChannel(int channelId, bool immediate = false)
        {
            network.CloseChannel(channelId, immediate);
        }

        public void Close()
        {
            network.Close();
        }
        
        public void OnDestroy()
        {
            Close();
        }
    }
}