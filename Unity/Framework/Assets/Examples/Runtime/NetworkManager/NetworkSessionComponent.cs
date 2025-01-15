using Framework.ECS;
using Framework.Network;

namespace Examples
{
    internal class NetworkSessionComponent : ComponentBase, IAwakeSystem
    {
        private Session session;
        public NetworkManager networkManager;

        public void Awake()
        {
            session = (Session) entity;
            session.onConnect += OnConnect;
            session.onDispose += OnDisconnect;
        }
        
        private void OnConnect()
        {
            if (networkManager != null)
            {
                networkManager.connectionManager.OnSessionConnect(session);
            }
        }

        private void OnDisconnect()
        {
            if (networkManager != null)
            {
                networkManager.connectionManager.OnSessionDisconnect(session.channelId);
            }
        }

        public static void Add(Session session, NetworkManager networkManager)
        {
            var sessionComponent = session.AddComponent<NetworkSessionComponent>();
            sessionComponent.networkManager = networkManager;
        }
    }
}