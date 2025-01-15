using Framework.ECS;
using Framework.Network;

namespace Examples
{
    public class NetworkSessionHandleComponent : ComponentBase
    {
        public int clientId;
        public NetworkManager networkManager;

        public void Handle(ConnectionRequestMessage message)
        {
            networkManager.connectionManager.HandleConnectionRequest(clientId);
        }

        public void Handle(ConnectionResponseMessage message)
        {
            networkManager.connectionManager.HandleConnectionResponse(message);
        }

        public void Handle(ClientConnectedMessage message)
        {
            networkManager.connectionManager.HandleClientConnectedMessage(message);
        }

        public void Handle(ClientDisconnectedMessage message)
        {
            networkManager.connectionManager.HandleClientDisconnectedMessage(message);
        }
        
        public void Handle(TimeSyncMessage message)
        {
            var time = new NetworkTime(networkManager.networkConfig.tickRate, message.tick);
            networkManager.networkTimeSystem.SyncTime(time.time);
        }

        public void Handle(DisconnectReasonMessage message)
        {
            networkManager.connectionManager.disconnectReason = message.reason;
        }
        
        public static NetworkSessionHandleComponent Add(Session session, NetworkManager networkManager)
        {
            var sessionHandleComponent = session.AddComponent<NetworkSessionHandleComponent>();
            sessionHandleComponent.networkManager = networkManager;
            return sessionHandleComponent;
        }
    }
}