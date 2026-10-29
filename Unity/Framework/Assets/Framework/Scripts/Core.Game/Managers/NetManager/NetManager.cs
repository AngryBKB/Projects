using System.Net;
using UnityEngine;
using Framework.Network;

namespace Framework.Core.Game
{
    public class NetManager : Manager
    {
        [SerializeField]
        private string defaultIP = "127.0.0.1";
        
        [SerializeField]
        private int defaultPort = 7788;

        [SerializeField]
        private NetworkProtocol protocol = NetworkProtocol.Tcp;

        private INetwork network;
        
        public void Init(INetwork newNetwork)
        {
            network = newNetwork;
        }

        private bool CheckNetworkIsInitialized()
        {
            if (network == null)
            {
                Debug.LogError("Network is not initialized!");
                return false;
            }
            
            return true;
        }
        
        public void Setup()
        {
            if (!CheckNetworkIsInitialized())
            {
                return;
            }
            
            network.Setup(protocol);
        }

        public ISession Connect()
        {
            if (!CheckNetworkIsInitialized())
            {
                return null;
            }
            
            return network.Connect(new IPEndPoint(IPAddress.Parse(defaultIP), defaultPort));
        }

        public ISession ConnectWith(string ip, int port)
        {
            if (!CheckNetworkIsInitialized())
            {
                return null;
            }
            
            return network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
        }

        private void LateUpdate()
        {
            if (network != null)
            {
                network.Update(Time.unscaledDeltaTime);
            }
        }

        public void Close()
        {
            if (network != null)
            {
                network.Close();
            }
        }

        protected internal override void OnShutdown()
        {
            Close();
        }
        
#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            if (network != null)
            {
                network.ToString(builder);
            }
        }
#endif
    }
}