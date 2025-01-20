using Framework.Network;

namespace Framework.Netcode
{
    public class NetworkImpl : NetworkBase
    {
        private readonly NetworkConnectionManager connectionManager;

        public NetworkImpl(NetworkConnectionManager connectionManager)
        {
            this.connectionManager = connectionManager;
        }

        protected override void OnSessionAccept(Session session)
        {
            if (connectionManager != null)
            {
                connectionManager.OnSessionAccept(session.channelId);
            }
        }

        protected override void OnSessionConnect(Session session)
        {
            if (connectionManager != null)
            {
                connectionManager.OnSessionConnect(session.channelId);
            }
        }

        protected override void OnSessionReceive(Session session, byte[] payload, int offset, int count)
        {
            if (connectionManager != null)
            {
                connectionManager.OnSessionReceive(session.channelId, payload, offset, count);
            }
        }

        protected override void OnSessionDispose(Session session)
        {
            if (connectionManager != null)
            {
                connectionManager.OnSessionDisconnect(session.channelId);
            }
        }

        protected override Session CreateNewSession(int channelId)
        {
            return new NetworkSession(this, channelId);
        }
    }
}