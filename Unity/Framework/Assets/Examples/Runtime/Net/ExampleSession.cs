using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class ExampleSession : ExampleSessionBase
    {
        public ExampleSession(NetworkBase network, int channelId, Entity entity) : base(network, channelId, entity)
        {
        }
    }
}
