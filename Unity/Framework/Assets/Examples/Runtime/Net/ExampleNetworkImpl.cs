using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class ExampleNetworkImpl : NetworkBase
    {
        public Entity entity;

        public ExampleNetworkImpl()
        {
            disconnectOnReadError = false;
        }
        
        protected override Session OnCreateSession(int channelId)
        {
            return new ExampleSession(this, channelId, new Entity(entity));
        }
    }
}