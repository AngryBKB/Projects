using Framework.EntityComponent;

namespace Examples
{
    public class PlayerBase : Entity
    {
        public virtual int userID { get; protected set; }
        public virtual string userName { get; protected set; }
        public virtual int exp { get; protected set; }
        public virtual int level { get { return 1; } }
        public SessionComponent session { get; }
        
        public PlayerBase() : base(nameof(PlayerBase))
        {
            session = AddComponent<SessionComponent>();
            AddComponent<PingComponent>();
        }
    }
}