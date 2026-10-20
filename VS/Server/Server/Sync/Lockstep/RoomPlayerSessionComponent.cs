using Framework.Network;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    public class RoomPlayerSessionComponent : ComponentBase, IAwakeSystem
    {
        private Session session;
        
        public void Awake()
        {
            var bridgeComponent = GetComponent<SessionBridgeComponent>();
            session = bridgeComponent.session;
            session.onDispose += OnDispose;
        }

        private void OnDispose()
        {
            var room = (Room) session.GetEntityParent();
            if (room != null)
            {
                var playerId = session.GetComponent<PlayerIDComponent>().playerID;
                room.world.PlayerLeaveGame(playerId);
            }
            
            Dispose();
        }

        public void Dispose()
        {
            if (session != null)
            {
                session.onDispose -= OnDispose;
                session = null;
            }
        }
    }
}