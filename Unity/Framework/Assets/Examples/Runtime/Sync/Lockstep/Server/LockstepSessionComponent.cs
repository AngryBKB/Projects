using Framework.Core.Game;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepSessionComponent : ComponentBase, IAwakeSystem
    {
        private ISession session;
        
        public void Awake()
        {
            session = entity as ISession;
            if (session == null)
            {
                session = (ISession) entity.GetComponent<SessionBridgeComponent>().session;
            }
            
            session.onDisconnect += OnDisconnect;
        }

        private void OnDisconnect()
        {
            var playerId = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.Quit(playerId);
            Dispose();
        }

        private void Dispose()
        {
            if (session != null)
            {
                session.onDisconnect -= OnDisconnect;
                session = null;
            }
        }
    }
}