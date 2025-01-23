using Framework.Network;

namespace Framework.Netcode
{
    public class DefaultNetworkMessageSender : INetworkMessageSender
    {
        private readonly NetworkBase network;
        private readonly NetworkConnectionManager connectionManager;

        private readonly byte[] bytesCache = new byte[65535];

        public DefaultNetworkMessageSender(NetworkConnectionManager connectionManager)
        {
            this.connectionManager = connectionManager;
            network = connectionManager.GetNetwork();
        }
        
        public void Send(uint clientId, BufferWriter buffer)
        {
            if (connectionManager.clientIdToChannelId.TryGetValue(clientId, out var channelId))
            {
                byte[] bytes;
                if (buffer.length > bytesCache.Length)
                {
                    bytes = buffer.ToArray();
                }
                else
                {
                    buffer.CopyTo(bytesCache);
                    bytes = bytesCache;
                }

                network.Send(channelId, bytes, 0, buffer.length);
            }
            
        }
    }
}