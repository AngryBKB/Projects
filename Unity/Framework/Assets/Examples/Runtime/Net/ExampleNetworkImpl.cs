using Framework.ECS;
using Framework.Network;

namespace Examples
{
    public class ExampleNetworkImpl : NetworkBase
    {
        public Entity entity;
        
        protected override Session CreateNewSession(int channelId)
        {
            return new ExampleSession(this, channelId, entity);
        }
    }
}