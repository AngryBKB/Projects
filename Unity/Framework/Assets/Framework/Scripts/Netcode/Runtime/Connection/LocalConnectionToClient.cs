using Framework.Pool;

namespace Framework.Netcode
{
    public class LocalConnectionToClient : NetworkConnectionToClient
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
        
        public override float rttDeviation
        {
            get
            {
                return 0;
            }
        }

        internal LocalConnectionToClient(NetworkManager networkManager, int channelId) : base(networkManager, channelId)
        {
        }

        internal override void ProcessSendMessageQueue()
        {
            foreach (var item in sendQueues)
            {
                ByteCache.ToArray(item, out var bytes);
                networkManager.networkClient.OnConnectionDataReceived(channelId, bytes, 0, item.length);
                
                BufferPool.Release(item);
            }
            
            sendQueues.Clear();
        }
        
        public override void Disconnect()
        {
            isReady = false;
            networkServer.OnConnectionDisconnected(channelId);
        }
    }
}