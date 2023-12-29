using Framework.ECS;

namespace Examples
{
    public class Player : Entity
    {
#if !Server
        public static Player current;
        public SessionComponent session { get; private set; }
        public NetTime time { get; private set; } = new NetTime();
#endif

        public int userID { get; private set; }
        public string userName { get; private set; }
        public int exp { get; private set; }
        
        public Player() : base(nameof(Player))
        {
            
        }

        public void Parse(S2C_Login login)
        {
#if !Server
            time.SetClientNow(login.time);
#endif

            Parse(login.player);
        }

        public void Parse(PlayerData player)
        {
            userID = player.id;
            userName = player.name;
            exp = player.exp;
        }
        
        public static Player Create()
        {
            var player = new Player();
            var session = player.AddComponent<SessionComponent>();
            player.AddComponent<PingComponent>();

#if !Server
            player.session = session;
            player.AddComponent<NetTimeComponent>();
#endif

            return player;
        }

#if Server
        public void OnKick()
        {
            var s = GetComponent<SessionComponent>();
            s.Send(new S_Kicked());
            s.Close();
        }
#endif
    }
}