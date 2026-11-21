using System;
using Framework.Logger;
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
        
        public override float rttDeviation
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
            while (sendQueues.Count > 0)
            {
                var writer = sendQueues.Dequeue();
                try
                {
                    ByteCache.ToArray(writer, out var bytes);
                    networkManager.networkServer.OnConnectionDataReceived(channelId, bytes, 0, writer.length);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
                finally
                {
                    BufferPool.Release(writer);
                }
            }
        }

        public override void Disconnect()
        {
            networkManager.networkClient.OnConnectionDisconnected(channelId);
        }
    }
}