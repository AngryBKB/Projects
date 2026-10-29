using System.Net;
using UnityEngine;
using Framework.Network;

namespace Framework.Core.Game
{
    public class NetManager : Manager
    {
        [SerializeField]
        private string ip = "127.0.0.1";
        
        [SerializeField]
        private int port = 7788;

        [SerializeField]
        private NetworkProtocol protocol = NetworkProtocol.Tcp;

        private INetwork network;
        
        public void Init(INetwork newNetwork)
        {
            network = newNetwork;
        }

        public void Setup()
        {
            if (network == null)
            {
                Debug.LogError("Network is not initialized!");
                return;
            }
            
            network.Setup(protocol);
        }

        public ISession Connect()
        {
            if (network == null)
            {
                Debug.LogError("Network is not initialized!");
                return null;
            }
            
            return network.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
        }

        public ISession ConnectWith(string inIp, int inPort)
        {
            if (network == null)
            {
                Debug.LogError("Network is not initialized!");
                return null;
            }
            
            return network.Connect(new IPEndPoint(IPAddress.Parse(inIp), inPort));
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