using Framework.Pool;

namespace Framework.Netcode
{
    public class LocalConnectionToServer : NetworkConnectionToServer
    {
        public override bool isLocalConnection
        {
            get
            {
                return true;
            }
        }

        public override float rtt
        {
            get
            {
                return 0;
            }
        }

        internal LocalConnectionToServer(NetworkManager networkManager, int channelId) : base(networkManager, channelId)
        {
        }

        internal override void ProcessSendMessageQueue()
        {
            foreach (var item in sendQueues)
            {
                Cache.ToArray(item, out var bytes);
                networkManager.networkServer.OnConnectionDataReceived(channelId, bytes, 0, item.length);
                item.Dispose();
            }
            
            sendQueues.Clear();
        }

        public override void Disconnect()
        {
            networkManager.networkClient.OnConnectionDisconnected(channelId);
        }
    }
}