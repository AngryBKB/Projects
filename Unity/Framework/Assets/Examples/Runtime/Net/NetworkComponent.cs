using System.Net;
using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class NetworkComponent : ComponentBase, IAwakeSystem, ILateUpdateSystem, IDestroySystem
    {
        private NetworkBase network;

        public virtual void Awake()
        {
            var networkImpl = new ExampleNetworkImpl();
            networkImpl.entity = entity;
            
            network = networkImpl;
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

        public void Send(int channelId, byte[] payload)
        {
            network.Send(channelId, payload);
        }

        public void Send(int channelId, byte[] payload, int offset, int count)
        {
            network.Send(channelId, payload, offset, count);
        }

        public void CloseChannel(int channelId, bool immediate = false)
        {
            network.CloseChannel(channelId, immediate);
        }

        public void CloseAllChannel(bool immediate = false)
        {
            network.CloseAllChannel(immediate);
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