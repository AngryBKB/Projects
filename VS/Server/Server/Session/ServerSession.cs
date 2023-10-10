using Framework.Core;

namespace Examples
{
    public class ServerSession : Session
    {
        private readonly Player player = new Player();
        
        public ServerSession(Service service, int channelId) : base(service, channelId)
        {
            
        }

        public override void Init()
        {
            base.Init();
            serializer = new MessageSerializer();
            dispatcher = new MessageDispatcher();
        }
    }
}