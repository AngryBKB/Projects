using Framework.Core;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepSessionComponent : ComponentBase, IAwakeSystem
    {
        private Session session;
        
        public void Awake()
        {
            session = (Session) entity;
            session.onDispose += OnDispose;
        }

        private void OnDispose()
        {
            var playerId = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.Quit(playerId);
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