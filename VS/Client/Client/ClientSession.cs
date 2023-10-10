using Framework.Core;

namespace Examples
{
    public class ClientSession : Session
    {

        public ClientSession(Service service, int channelId) : base(service, channelId)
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