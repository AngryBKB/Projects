using System.Net;
using Framework.ECS;

namespace Examples
{
    public class Player : Entity
    {
#if !Server
        public static Player current;
#endif

        public int userID { get; private set; }
        public string userName { get; private set; }
        public int exp { get; private set; }
        public SessionComponent session { get; private set; }

        public Player() : this(null)
        {
            
        }
        
        public Player(Entity p) : base(nameof(Player), p)
        {
            session = AddComponent<SessionComponent>();
            AddComponent<PingComponent>();
        }

        public void Parse(S2C_Login login)
        {
            Parse(login.player);
        }

        public void Parse(PlayerData player)
        {
            userID = player.id;
            userName = player.name;
            exp = player.exp;
        }

        public void InitLocalInfo()
        {
            var random = new System.Random();
            userName = Dns.GetHostName() + random.Next(100);
        }

        public void SetId(int newId)
        {
            userID = newId;
        }
        
#if Server
        public void OnPingTimeout()
        {
            session.Close();
        }

        public void OnKick()
        {
            session.Send(new S_Kicked());
            session.Close();
        }
#endif
    }
}