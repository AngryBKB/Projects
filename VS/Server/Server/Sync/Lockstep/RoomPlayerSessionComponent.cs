using Framework.Network;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class RoomPlayerSessionComponent : ComponentBase, IAwakeSystem
    {
        private Session session;
        
        public void Awake()
        {
            session = (Session) entity;
            session.onDispose += OnDispose;
        }

        private void OnDispose()
        {
            var room = (Room) session.parent;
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