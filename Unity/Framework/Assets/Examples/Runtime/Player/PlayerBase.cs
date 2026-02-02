using Framework.ECS;

namespace Examples
{
    public class PlayerBase : Entity
    {
        public virtual int userID { get; protected set; }
        public virtual string userName { get; protected set; }
        public virtual int exp { get; protected set; }
        public SessionComponent session { get; protected set; }
        
        public PlayerBase() : base(nameof(PlayerBase))
        {
            session = AddComponent<SessionComponent>();
            AddComponent<PingComponent>();
        }
    }
}