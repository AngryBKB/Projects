using Framework.Core;
using Framework.ECS;

namespace Examples
{
    public class SceneNetworkComponent : NetworkComponent, IAwakeSystem
    {
        public void Awake()
        {
            Setup(NetworkProtocol.Tcp);
            serializer = new MessageSerializer();
            dispatcher = new MessageDispatcher();
            
            var scene = (Scene)entity;
            Accept(scene.config.ipEndPoint);
        }
    }
}