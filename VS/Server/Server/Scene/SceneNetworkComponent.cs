using Framework.Core.Game;
using Framework.ECS;
using Framework.Network;

namespace Examples
{
    public class SceneNetworkComponent : NetworkComponent, IAwakeSystem
    {
        public override void Awake()
        {
            base.Awake();
            Setup(NetworkProtocol.Tcp);
            // serializer = new MessageSerializer();
            // dispatcher = new MessageDispatcher();
            
            var scene = (Scene)entity;
            Accept(scene.config.ipEndPoint);
        }
    }
}