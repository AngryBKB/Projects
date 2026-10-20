using Framework.Core.Game;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    public class LockstepSessionComponent : ComponentBase, IAwakeSystem
    {
        private ISession session;
        private PlayerIDComponent playerIDComponent;
        
        public void Awake()
        {
            session = entity as ISession;
            if (session == null)
            {
                session = (ISession) entity.GetComponent<SessionBridgeComponent>().session;
            }

            playerIDComponent = session.GetComponent<PlayerIDComponent>();
            session.onDispose += OnDispose;
        }

        private void OnDispose()
        {
            LockstepServer.Instance.OnLeaveRoom(playerIDComponent.playerID);
            Dispose();
        }

        private void Dispose()
        {
            if (session != null)
            {
                session.onDispose -= OnDispose;
                session = null;
            }
        }
    }
}