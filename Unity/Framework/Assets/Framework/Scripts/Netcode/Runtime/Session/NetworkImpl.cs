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

        protected override Session OnCreateSession(int channelId)
        {
            return new NetworkSession(this, channelId);
        }

        protected override void OnDisposeSession(Session session)
        {
            if (connectionManager != null)
            {
                connectionManager.OnSessionDisconnect(session.channelId);
            }
        }
    }
}