using Framework.Core.Game;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepSessionComponent : ComponentBase, IAwakeSystem
    {
        private ISession session;
        
        public void Awake()
        {
            session = (ISession) entity;
            session.onDispose += OnDispose;
        }

        private void OnDispose()
        {
            var playerId = entity.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.Quit(playerId);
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