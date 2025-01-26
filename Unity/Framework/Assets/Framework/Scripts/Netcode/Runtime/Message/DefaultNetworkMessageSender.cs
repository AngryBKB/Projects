using Framework.Network;
using Framework.Pool;
using Framework.Serialization;

namespace Framework.Netcode
{
    public class DefaultNetworkMessageSender : INetworkMessageSender
    {
        private readonly NetworkBase network;
        private readonly NetworkConnectionManager connectionManager;

        public DefaultNetworkMessageSender(NetworkConnectionManager connectionManager)
        {
            this.connectionManager = connectionManager;
            network = connectionManager.GetNetwork();
        }
        
        public void Send(uint clientId, BufferWriter buffer)
        {
            if (connectionManager.clientIdToChannelId.TryGetValue(clientId, out var channelId))
            {
                var bytes = Cache.ToArray(buffer);
                network.Send(channelId, bytes, 0, buffer.length);
            }
        }
    }
}