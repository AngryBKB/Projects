using System.Net;
using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    public class Game
    {
        public static readonly Game instance = new Game();

        public Entity net;
        
        public bool exit;

        private Game()
        {
            net = new Entity(nameof(net));
            var network = net.AddComponent<NetworkComponent>();
            network.Setup(NetworkProtocol.Kcp);
        }
        
        public Session Connect(EndPoint point)
        {
            var network = net.GetComponent<NetworkComponent>();
            var session = network.Connect(point);
            return session;
        }

        public void Tick()
        {
            Update();
            LateUpdate();
        }

        private void Update()
        {
            EntitySystem.current.Update();
        }

        private void LateUpdate()
        {
            EntitySystem.current.LateUpdate();
        }

        public void Close()
        {
            if (net != null)
            {
                ObjectBase.Destroy(net);
                net = null;
            }

            EntitySystem.current.Destroy();
            exit = true;
        }
    }
}