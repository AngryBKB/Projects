using Framework.Core;

namespace Examples
{
    public class ServerSession : Session
    {
        private Player player;
        
        public ServerSession(Service service, int channelId) : base(service, channelId)
        {
            
        }

        public override void Init()
        {
            base.Init();
            serializer = new MessageSerializer();
            dispatcher = new MessageDispatcher();
        }

        public void SetPlayer(Player p)
        {
            player = p;
        }
    }
}